import re
import shutil
import subprocess
import sys
import tempfile
from pathlib import Path

DEFAULT_GAME_DIR = Path(r"C:\Program Files (x86)\Steam\steamapps\common\Pure Skill Demo")
ASSEMBLIES = ["Assembly-CSharp.dll", "Unity.InputSystem.dll"]
LIB_DIR = Path(__file__).resolve().parent / "lib"
VERSION_FILE = LIB_DIR / "game-version.txt"


def _aligned_string(data: bytes, pos: int) -> tuple[bytes, int]:
    n = int.from_bytes(data[pos:pos + 4], "little")
    end = pos + 4 + n
    return data[pos + 4:end], (end + 3) & ~3


def read_game_version(data_dir: Path) -> str | None:
    """Return Application.version (PlayerSettings.bundleVersion) from globalgamemanagers."""
    
    company, product = (data_dir / "app.info").read_text(encoding="utf-8").splitlines()[:2]
    data = (data_dir / "globalgamemanagers").read_bytes()

    anchor = len(company).to_bytes(4, "little") + company.encode()
    for m in re.finditer(re.escape(anchor), data):
        name, after = _aligned_string(data, m.start())
        prod, after = _aligned_string(data, after)
        if name.decode(errors="ignore") != company or prod.decode(errors="ignore") != product:
            continue

        window = data[after:after + 4096]
        versions = [
            v.group(2).decode()
            for v in re.finditer(rb"(?s)(.)\x00\x00\x00(\d+(?:\.\d+)+)", window)
            if v.group(1)[0] == len(v.group(2))
        ]
        if versions:
            return versions[-1]
    return None


def read_steam_build(game_dir: Path) -> str | None:
    """Return the Steam build id from the appmanifest that installs to game_dir."""
    steamapps = game_dir.parent.parent
    for manifest in steamapps.glob("appmanifest_*.acf"):
        text = manifest.read_text(encoding="utf-8", errors="ignore")
        if re.search(r'"installdir"\s+"' + re.escape(game_dir.name) + '"', text):
            m = re.search(r'"buildid"\s+"(\d+)"', text)
            return m.group(1) if m else None
    return None


def main() -> int:
    game_dir = Path(sys.argv[1]) if len(sys.argv) > 1 else DEFAULT_GAME_DIR
    managed = game_dir / "PureSkill_Data" / "Managed"

    tool = shutil.which("assembly-publicizer")
    if tool is None:
        print("assembly-publicizer not found. Install it with:\n"
              "  dotnet tool install -g BepInEx.AssemblyPublicizer.Cli", file=sys.stderr)
        return 1

    LIB_DIR.mkdir(exist_ok=True)

    for name in ASSEMBLIES:
        src = managed / name
        if not src.is_file():
            print(f"missing: {src}", file=sys.stderr)
            return 1
        
        with tempfile.TemporaryDirectory() as tmp:
            subprocess.run([tool, "--strip", "-o", tmp, str(src)], check=True)

            outputs = list(Path(tmp).glob("*.dll"))
            if len(outputs) != 1:
                print(f"expected one output for {name}, got {outputs}", file=sys.stderr)
                return 1

            dest = LIB_DIR / name
            shutil.move(str(outputs[0]), dest)
            print(f"{outputs[0].name} -> {dest.relative_to(LIB_DIR.parent)}")

    version = read_game_version(game_dir / "PureSkill_Data")
    build = read_steam_build(game_dir)
    if version is None:
        print("warning: could not read the game version from globalgamemanagers", file=sys.stderr)

    line = f"Built against **Pure Skill Demo {version or 'unknown version'}**"
    if build:
        line += f" (Steam build {build})"
    VERSION_FILE.write_text(line + "\n", encoding="utf-8")
    print(f"{VERSION_FILE.relative_to(LIB_DIR.parent)}: {line}")

    return 0


if __name__ == "__main__":
    sys.exit(main())

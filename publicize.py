import shutil
import subprocess
import sys
import tempfile
from pathlib import Path

DEFAULT_GAME_DIR = Path(r"C:\Program Files (x86)\Steam\steamapps\common\Pure Skill Demo")
ASSEMBLIES = ["Assembly-CSharp.dll", "Unity.InputSystem.dll"]
LIB_DIR = Path(__file__).resolve().parent / "lib"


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

    return 0


if __name__ == "__main__":
    sys.exit(main())

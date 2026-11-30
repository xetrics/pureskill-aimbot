# PureSkillDemoAimbot

A BepInEx based aimbot for the game [PureSkill](https://store.steampowered.com/app/5501560/Pure_Skill) (Demo version).

![Demo](./assets/demo.webp)

## Requirements

- [BepInEx 5](https://github.com/BepInEx/BepInEx)
- [BepInEx Configuration Manager](https://github.com/BepInEx/BepInEx.ConfigurationManager) (optional, for adjusting smoothing in-game)

## Installation

1. Install [BepInEx 5](https://github.com/BepInEx/BepInEx/releases) (x64) into the game folder and launch the game once so it creates `BepInEx/plugins`.
2. Download `PureSkillDemoAimbot.zip` from the [latest release](../../releases/latest).
3. Extract it into the game folder (`Steam/steamapps/common/Pure Skill Demo/`), so the DLL ends up at `BepInEx/plugins/dev.nayte.aimbot.dll`.

Development builds from each push are available as artifacts on the [Actions](../../actions) tab.

## Usage

- **F4** toggles aimbot UI visibility
- **F5** toggles the aimbot
- **F6** switches between snap and smooth aiming
- **F7** toggles wallbang level
- **Mouse Back Button** disabled the aimbot when held

Smoothing can also be changed in `BepInEx/config/dev.nayte.pureskillhax.cfg`.

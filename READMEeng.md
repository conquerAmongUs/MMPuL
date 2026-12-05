<div align="center">

# 🎮 MMPuL
### Multi Mode Public Lobby

**An Among Us mod with plenty of new game modes and modifiers. Only the host needs to install it.**

<img src="Screenshot-MMPuL-Menu.png" alt="Screenshot of the MMPuL menu in the game" width="720">

<br><br>

<a href="https://t.me/hostmods"><img src="https://img.shields.io/badge/hostmods-2CA5E0?logo=telegram&logoColor=white" alt="Telegram channel"></a>
<a href="https://github.com/conquerAmongUs/MMPuL/releases/latest"><img src="https://img.shields.io/github/v/release/conquerAmongUs/MMPuL" alt="Release"></a>
<a href="https://github.com/conquerAmongUs/MMPuL/releases/latest"><img src="https://img.shields.io/github/downloads/conquerAmongUs/MMPuL/latest/total" alt="Downloads"></a>
<a href="https://github.com/conquerAmongUs/MMPuL/releases/latest"><img src="https://img.shields.io/github/downloads/conquerAmongUs/MMPuL/total" alt="Total downloads"></a>

<br>

🇷🇺 [Русский](README.md) · 🇬🇧 **English**

<br>

[![Download MMPuL](https://img.shields.io/badge/Download_MMPuL-2088ff?style=for-the-badge&logo=github)](https://github.com/conquerAmongUs/MMPuL/releases/latest)

</div>

---

## 📑 Table of Contents

- [About](#-about)
- [Classic modifiers](#️-classic-modifiers)
- [Mini-games](#-mini-games)
- [Custom modes](#-custom-modes)
- [Mod options](#️-mod-options)
- [Installation](#-how-to-install)
- [Disclaimer](#️-disclaimer)

---

## ✨ About

**MMPuL** is a **host-only** mod **without Mod-Protocol**. This means:

| | |
|:--|:--|
| 👑 **Who installs it** | Only the lobby host. Other players don't need to install anything |
| 🌐 **Public list** | Lobbies running this mod are visible in the public lobby list |
| ⌨️ **Menu** | Opens with **`F3`** (the key can be changed in the config) |
| 📏 **Extended settings range** | For example, a minimum of `0.05` for kill cooldown instead of the usual `10.00` seconds |
| 🎚️ **Fine tuning** | Hold `SHIFT` or `CTRL` while changing a setting and the step becomes `0.05` (or `1` for settings without decimals) |

---

## 🛠️ Classic modifiers

| Modifier | Description |
|:--|:--|
| 🔪 **More impostors** | Choose the number of impostors from 1 to 15 |
| 🌀 **Chaos** | Every few seconds (depends on settings) a random player gets a random `speed`, `vision range` or `kill cooldown` |
| 🎭 **Morph Party** | Everyone turns into one of the players, or players swap appearances with each other (swap mode) |

---

## 🎲 Mini-games

Classic rules with an extra restriction for impostors. Mini-games are enabled with separate toggles in the menu. If an impostor breaks the rule more times than allowed, they become a ghost.

<details>
<summary><b>👥 Clone</b></summary>

<br>

- Crewmates must complete all their tasks and stay alive;
- Impostors must kill the whole crew;
- The impostor must **shapeshift into the player they are going to kill**. If they shapeshifted into Player 1 but killed Player 2, that counts as a violation;
- The maximum number of allowed mistakes is configurable: from `0` to `5`.

</details>

<details>
<summary><b>🏫 School</b></summary>

<br>

- Crewmates must complete all their tasks and stay alive;
- Impostors must kill the whole crew;
- Kills are allowed **only in hallways**. Killing inside a room counts as a violation;
- The maximum number of allowed mistakes is configurable: from `0` to `5`.

</details>

---

## 🎯 Custom modes

> 💬 The rules of any mode can be sent to the chat from the menu, and the rules text can be edited in the config.

<details open>
<summary><b>🧟 Zombie</b></summary>

<br>

- Players are split into two teams: survivors and zombies;
- A few seconds after the game starts, a random player turns into a zombie (or immediately, if the corresponding setting is enabled);
- Zombies must pass the infection on to other players by touch, turning them into zombies;
- **Zombie goal:** infect every survivor before the game time runs out;
- **Survivor goal:** avoid infection until the game time runs out.

</details>

<details open>
<summary><b>🥔 Hot Potato</b></summary>

<br>

- At the start of the game, a random player is given a hot potato;
- The potato holder must pass it to another player by touch;
- After _N_ seconds the holder dies, and the potato is given to another player;
- The potato turns black 3 seconds before it explodes;
- **The last player alive wins.**

</details>

<details open>
<summary><b>❄️ Freeze Tag</b></summary>

<br>

- Players are split into two teams: survivors and taggers;
- At the start of the game, 1 to 3 taggers are chosen at random (depends on settings);
- Taggers must freeze survivors by touch;
- Survivors die after spending _N_ seconds frozen;
- Survivors must run from taggers and unfreeze each other by touch;
- **Tagger goal:** neutralize every survivor before the game time runs out;
- **Survivor goal:** stay alive until the game time runs out, helping the team.

</details>

<details open>
<summary><b>🚦 Traffic Light</b></summary>

<br>

- At the start of the game, every player gets the green color and the same number of tasks;
- Over time, players' colors change: green to yellow, yellow to red, red to green. How often the color changes is set in the settings;
- A player dies if they move while their color is red;
- **The player(s) who stay alive and complete all their tasks win.**

</details>

<details open>
<summary><b>🔪 FFA (Free For All)</b></summary>

<br>

- Every player can kill others;
- Kill cooldown is the same for everyone and is set in the vanilla lobby settings menu;
- Players must kill each other while trying to survive;
- **The last player alive wins.**

</details>

<details open>
<summary><b>🚓 Cops and Robbers</b></summary>

<br>

- Players are split into two teams: cops and robbers;
- At the start of the game, 1 to 3 cops are chosen at random (depends on settings);
- Cops must chase down robbers and send them to a random vent by touch;
- Robbers must run from the cops, checking vents along the way and freeing each other by touch;
- **Cop goal:** catch every robber before the game time runs out;
- **Robber goal:** hold out until the game time runs out, helping the team.

</details>

<details open>
<summary><b>🏎️ Room Rush</b> <sup>🆕</sup></summary>

<br>

- After the game starts, a room is picked at random on the map (in the very first round it is never the starting room);
- Each player has a single task, **located in the target room**. That's how players know where to run;
- You have a limited time to reach that room;
- Whoever arrives last, or doesn't make it in time, dies;
- After each round a new room is picked, different from the previous one;
- **The last player alive wins.**

| Setting | Range |
|:--|:--:|
| Time to reach the room | `10` – `45` sec |

> Supported maps: The Skeld, Dleks, Mira HQ, Polus, Airship and Fungle.

</details>

<details open>
<summary><b>🎯 Hitman</b> <sup>🆕</sup></summary>

<br>

- At the start of the game every player is assigned a target, and is themselves the target of another player (targets form a closed chain);
- Your target is highlighted **in red** on your screen;
- Kill your target to **take over their target**;
- Kill the wrong player and you die (the random victim is eliminated too);
- **The last player alive wins.** If time runs out, all survivors win.

| Setting | Range |
|:--|:--:|
| Match duration | `60` – `300` sec (step `10`) |

</details>

---

## ⚙️ Mod options

| Option | Description |
|:--|:--|
| 🪟 **Menu transparency** | Adjustable with a slider |
| ▶️ **Start and end game** | "Start game" and "End game" buttons to launch or finish a match immediately |
| 🪜 **Ladder death chance** | Set the chance of dying when using a ladder (`0` to `100`%). Can be enabled so impostors can die as well |
| 🎨 **`/color` command** | Allow players to change their color with `/color`, and separately allow the "Fortegreen" color |
| 📋 **Same tasks** | Every player gets the same tasks (for supported modes) |
| 🔄 **Flip The Skeld** | A mirrored version of The Skeld map |
| 💬 **Results in chat** | Option to disable sending the winners to chat |
| 📖 **Rules in chat** | Send the selected mode's rules to the chat; the rules text can be edited in the config |
| 🐞 **Debug info** | Can be hidden |
| 💾 **Saved settings** | Mode settings are saved in the configuration |

**Chat commands:** `/help` lists commands (visible only to you), `/color {color}` changes your color in the lobby.

---

## ❓ How to install

1. Download the **BepInEx 6.0.0** mod loader:
   - For **Itch**: [Download](https://builds.bepinex.dev/projects/bepinex_be/735/BepInEx-Unity.IL2CPP-win-x86-6.0.0-be.735%2B5fef357.zip)
   - For **Steam**, **Microsoft Store** and **Epic Games**: [Download](https://builds.bepinex.dev/projects/bepinex_be/735/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.735%2B5fef357.zip)
2. Extract the downloaded archive into the game's root folder.
3. Download [MMPuL](https://github.com/conquerAmongUs/MMPuL/releases/latest) and move it into: `\BepInEx\plugins`
4. Launch the game.

> 💡 If something went wrong, ask for help in the [Telegram channel](https://t.me/hostmods).

---

## ⚠️ Disclaimer

> [!WARNING]
> Please read carefully before using the mod.

- **Unofficial mod.** MMPuL is a fan project. It is not affiliated with, endorsed by, or supported by Innersloth LLC. Among Us and related names, characters and materials are trademarks and property of Innersloth LLC;
- **Use at your own risk.** The mod is provided "as is" without warranty of any kind. The author is not responsible for any consequences of using it, including game crashes, data loss or account bans. Modifying the game may violate the rules of the services you play on;
- **Possible instability.** The mod was written with the help of AI, so the code may contain bugs and outdated comments. After Among Us updates, the mod may stop working or work incorrectly until a new version is released;
- **Host only.** The mod is installed only on the lobby host's side. Lobbies running it appear in the public list, so players in such a lobby should be made aware that the game is modified. To that end, the mod sends a chat message stating that the lobby is modified by MMPuL;
- **Download only from the official source**: the [releases page](https://github.com/conquerAmongUs/MMPuL/releases/latest). The author is not responsible for files downloaded from other sites;
- **BepInEx** is a separate third-party project distributed under its own license.

---

<div align="center">

Made with ❤️ for the Among Us community · [Telegram channel @hostmods](https://t.me/hostmods)

</div>

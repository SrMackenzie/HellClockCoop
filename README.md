<p align="center"><img src="assets/cenas/combate.gif" alt="Four players fighting the same horde in the Basement, each with their own damage color" width="100%"></p>

<p align="center">
  <a href="https://store.steampowered.com/app/1782460/Hell_Clock/"><img src="https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/1782460/logo.png" alt="Hell Clock" width="320"></a>
</p>

<p align="center">
  <img src="assets/coop.en.svg" alt="Co-op: fan mod, 2 to 4 players, same run, everyone on their own save" width="100%">
</p>

<p align="center"><b>English</b> · <a href="README.pt-BR.md">Português (Brasil)</a></p>

<p align="center">
  <img alt="Version" src="https://img.shields.io/github/v/release/SrMackenzie/HellClockCoop?label=version&color=e0763a&style=for-the-badge&labelColor=1c0f0b">
  <img alt="Status" src="https://img.shields.io/badge/status-playable%20alpha-8a2418?style=for-the-badge&labelColor=1c0f0b">
  <img alt="Hell Clock" src="https://img.shields.io/badge/Hell%20Clock-2.1.1.1-f2b04a?style=for-the-badge&labelColor=1c0f0b">
  <img alt="Players" src="https://img.shields.io/badge/players-2%20to%204-5fe08a?style=for-the-badge&labelColor=1c0f0b">
</p>

<p align="center">
  <b>Play Hell Clock with your friends.</b> Same run, same enemies, everyone's skills on screen,<br>
  and each player keeps their own progress on their own save.
</p>

<p align="center">
  <a href="https://github.com/SrMackenzie/HellClockCoop/releases/latest"><img alt="Download the latest version" src="assets/baixar.en.svg" width="260"></a><br>
  <sub>Grab <code>HellClockCoop-v&lt;version&gt;.zip</code> and follow the <a href="#-installation">installation</a> steps. After that, the mod updates itself.</sub>
</p>

<p align="center">
  <a href="#-what-it-does">What it does</a> ·
  <a href="#-installation">Installation</a> ·
  <a href="#-how-to-play">How to play</a> ·
  <a href="#%EF%B8%8F-difficulty">Difficulty</a> ·
  <a href="#-help-balance-the-game">Help out</a> ·
  <a href="#-progress">Progress</a> ·
  <a href="#%EF%B8%8F-how-it-works">How it works</a>
</p>

---

> [!IMPORTANT]
> **Free, non-profit fan mod.** Not made or endorsed by Rogue Snail. The download contains only the mod's code and the
> BepInEx loader, with no game files. Every player needs their own copy of Hell Clock on Steam.

> [!NOTE]
> **The mod's menus are in Brazilian Portuguese for now.** An English translation is planned. This page gives the
> Portuguese label next to each option you need.

## 🩸 The game

**[Hell Clock](https://store.steampowered.com/app/1782460/Hell_Clock/)** is a Brazilian roguelike ARPG by **Rogue Snail**. Pajeú descends into Purgatory during the War of
Canudos while the clock of hell keeps ticking. It was designed for one player. This mod brings up to three friends along.

<p align="center"><img src="assets/cenas/grupo.webp" alt="A party of four, each player in their own gear" width="100%"></p>

## 🔥 What it does

Features marked 🧪 are already in the mod and still need to be confirmed in game with two PCs.

<table>
<tr>
<td width="50%" valign="top">
<img src="assets/cenas/chefe.gif" alt="Three players fighting the Corta-Cabeças boss, with the party panel on the left" width="100%">

**⚔️ One fight, shared by everyone**

Same enemies, elite affixes, health and deaths for the whole party. You see your allies' skills and their damage numbers, each in their own color. 🧪 Bosses have a health bar and take damage from every player.

</td>
<td width="50%" valign="top">
<img src="assets/cenas/reanimar.gif" alt="A player stands next to a downed ally, the ring fills and the ally gets up" width="100%">

**🤝 Downed, not dead 🧪**

Stand still next to a downed ally and they get up with 30% health. Nobody came? They return on the next floor with half health. The run ends only when everyone is down.

</td>
</tr>
<tr>
<td width="50%" valign="top">
<img src="assets/cenas/teleporte.gif" alt="A player channels, vanishes in a beam of light and reappears next to an ally" width="100%">

**⚡ Teleport to an ally 🧪**

Press <kbd>T</kbd> out of combat, channel for 2 seconds and land next to your friend. It has a 60-second cooldown.

</td>
<td width="50%" valign="top">
<img src="assets/cenas/marcador.gif" alt="A player marks a chest on the ground and the others run to it" width="100%">

**📍 Ground marker 🧪**

Middle mouse button (<kbd>R3</kbd> on a controller) marks a spot that the whole party sees for 5 seconds, with your name and color.

</td>
</tr>
</table>

<sub>Scenes rendered outside the game from Hell Clock's own models, animations and levels to illustrate the mod. They are not screenshots, and the skill icons, names and numbers are examples. The menu screens below are recreated from the mod's code with the game's own interface pieces.</sub>

### 🎛️ The co-op menu

It opens inside the game with <kbd>F7</kbd> and is built from the game's own Options screen, so it looks like part of Hell Clock.

**Find a party 🧪** · The **Salas** (Rooms) tab lists public rooms with the host, where the run is, the host's level and the free slots. Pick one and press Enter to join, even with the run in progress. Rooms you cannot join are greyed out, with the reason.

<p align="center"><img src="assets/cenas/salas.gif" alt="Browsing the room list, picking a room and landing in the session with the other players" width="85%"></p>

**Your settings** · The **Ajustes** (Settings) tab controls what you see and hear from your allies: names, health bars, off-screen arrows, damage number size and opacity, and skill volume.

<p align="center"><img src="assets/cenas/ajustes.webp" alt="Settings tab open during a fight, with toggles and sliders for ally names, damage numbers and sounds" width="100%"></p>

<details>
<summary><b>The session tab, as the host sees it</b></summary>

The **Sessão** (Session) tab is where you invite friends, kick players, rename the room, make it public or private, and leave.

<p align="center"><img src="assets/cenas/sessao.webp" alt="Session tab with invite, allies, public room switch, room name, leave and echo mode" width="85%"></p>
</details>

### More details

<details>
<summary><b>👥 Joining: Steam invites and public rooms</b></summary>

- **Steam invites** through the overlay or "Join Game" on a friend's profile. If the game is closed, it opens and joins by itself.
- 🧪 **Room list**: a new co-op session is a public room, listed in the **Salas** (Rooms) tab for anyone on the same mod version, with the run's location, host level and free slots. You can join a run in progress or keep the room friends-only.
- 🧪 **Version and DLC check** on joining. With or without the Cursed War DLC, you play acts 1 to 3 and Ascension together. Act 4 requires the DLC.
- **Automatic updates**: the mod downloads new versions signed by the author, checks every file and rolls back if anything fails.
</details>

<details>
<summary><b>🗺️ The same run</b></summary>

- When the host enters a run, guests go along to the **same floor, map and spawn point**.
- **One shared Hell Clock**: time gained by anyone goes to everyone.
- 🧪 Players who join mid-run land on the host's floor.
- 🧪 **Blood barriers** close for the whole party, and anyone far away is brought to the host.
- 🧪 **Chests, vases, shrines and totems** are the same for everyone.
- During co-op, the inventory, map and menus **do not pause** the game.
</details>

<details>
<summary><b>🎛️ Party panel and co-op menu</b></summary>

- 🧪 **Party panel** on the left: health, conviction, equipped skills and up to 4 buffs and debuffs per player. The crown marks the host.
- 🧪 **Allies on screen**: name and health bar overhead, a green arrow on the minimap and an arrow at the screen edge for anyone out of view.
- 🧪 **Co-op menu** inside the game (<kbd>F7</kbd>), with the tabs **Sessão** (Session), **Salas** (Rooms), **Ajustes** (Settings) and **Novidades** (What's new).
- 🧪 **Ally skill and hit sounds**, with their own volume.
- **Echo mode** (<kbd>F8</kbd>): a ghost of you repeats everything 1 second later, so you can try the mod alone.
</details>

<details>
<summary><b>🛡️ Safe with strangers, and your progress stays yours</b></summary>

- The mod **never writes to another player's save** and backs up yours every time the game starts.
- Loot, gold, XP, relics and Blessings stay on **each player's own save**.
- 🧪 **Progress lock**: you can only follow a run to dungeons and floors that you have already reached on your own save.
- 🧪 **Block a player** from the Sessão or Salas tab: their rooms disappear from your list, and they are kicked whenever they try to join yours.
- 🧪 Limits on time gained, enemies and chests per floor, checked against the game's own data.
</details>

## 📦 Installation

1. Download `HellClockCoop-v<version>.zip` from the **[latest release](https://github.com/SrMackenzie/HellClockCoop/releases/latest)** (under *Assets*).
2. On Steam, right-click **Hell Clock → Manage → Browse local files**.
3. Extract **everything** in the zip **into that folder**, next to `Hell Clock.exe`, replacing files if asked.
4. Start the game through Steam. A **Coop** button appears in the top right corner of the save screen.

> [!TIP]
> Everyone needs the **same version**. The mod updates itself when the game starts, so restarting the game is usually enough.

<details>
<summary><b>What the zip installs</b></summary>

| Path | What it is |
|---|---|
| `winhttp.dll`, `doorstop_config.ini` | BepInEx loader (UnityDoorstop) |
| `BepInEx/core` | BepInEx 5.4.23.6 + HarmonyX |
| `BepInEx/unstripped_corlib` | Full Mono base libraries for Windows (the game ships reduced ones) |
| `BepInEx/plugins/HellClockCoop/HellClockCoop.dll` | The mod |
| `BepInEx/patchers/HellClockCoop.Atualizador.dll` | Automatic updater (runs before the mod loads) |

Third-party licenses: `BepInEx/plugins/HellClockCoop/LICENCAS.txt`.
</details>

<details>
<summary><b>How automatic updates work, and how to turn them off</b></summary>

On startup the mod checks the [releases page](https://github.com/SrMackenzie/HellClockCoop/releases) and installs a newer version without asking. It only accepts
files signed by the author, and it only replaces the mod's folder and the updater itself. With no internet, or if GitHub
takes longer than about 5 seconds, the game opens with the version you have. GitHub sees your IP address and mod version,
as with any download.

To turn it off, set `VerificarAoIniciar = false` under `[Atualizacao]` in
`BepInEx\config\br.srmackenzie.hellclockcoop.cfg`.
</details>

<details>
<summary><b>Uninstall</b></summary>

- **Disable without deleting:** rename `winhttp.dll` to `winhttp.dll.off`.
- **Remove:** delete `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version` and the `BepInEx` folder. Save backups are inside `BepInEx/HellClockCoop/`, so copy them first if you want to keep them.
- Steam's "Verify integrity of game files" does **not** remove the mod.
</details>

## 🎮 How to play

You need the Steam overlay turned on (*Steam → Settings → In Game*).

- **Host:** load a save, press <kbd>F7</kbd> and choose **Criar coop e convidar amigos** (Create co-op and invite friends).
- **Guest:** accept the Steam invite, or pick a room in the **Salas** (Rooms) tab.
- When the host enters a run, everyone goes along.

| Keyboard and mouse | Controller | Action |
|:-:|:-:|---|
| <kbd>F7</kbd> | <kbd>View</kbd> | Co-op menu |
| <kbd>T</kbd> | <kbd>D-pad ←</kbd> | Teleport to an ally. With two or more allies, press 1, 2 or 3 to choose |
| Middle mouse button | <kbd>R3</kbd> | Mark a spot on the ground |
| <kbd>F8</kbd> | | Echo mode, to try the mod alone |
| <kbd>F10</kbd> | | What's new in the latest versions |
| <kbd>F9</kbd> | | Save diagnostics |

<details>
<summary><b>Co-op rules in this version</b></summary>

- The host controls portals and starting or abandoning the run. To leave on your own, open the co-op menu, choose **Sair do coop** (Leave co-op), then use the game's menu.
- Each time someone goes down, the Hell Clock loses 10 seconds.
- Reviving takes 3 seconds, then 6 and 9 for the second and third time on the same floor. Getting hit slows it down. Moving or using a skill resets it.
- If the host is down, a guest's portal takes the whole party.
- The game keeps running while the co-op menu is open, so open it away from enemies.
</details>

## ⚖️ Difficulty

Co-op should be **a little harder than solo**: no free ride, no brick wall. The more players, the more enemies, the more
health they have and the tighter the clock.

<p align="center"><img src="assets/cenas/dificuldade.webp" alt="Enemy count, enemy health and time gained with 1, 2, 3 and 4 players" width="100%"></p>

<p align="center"><sub>Number of enemies · enemy health · time gained on the Hell Clock, with 1, 2, 3 and 4 players</sub></p>

<details>
<summary><b>All values</b></summary>

| | 2 players | 3 players | 4 players |
|---|:-:|:-:|:-:|
| Enemy health | ×1.7 | ×2.4 | ×3.1 |
| Boss health | ×1.8 | ×2.6 | ×3.4 |
| Enemy damage | ×1.1 | ×1.2 | ×1.3 |
| Number of enemies | ×1.2 | ×1.4 | ×1.6 |
| Time gained on the Hell Clock | ×0.55 | ×0.40 | ×0.32 |
| XP, gold, Soulstones and coins per drop | ×0.83 | ×0.71 | ×0.63 |
| Gear | not reduced | not reduced | not reduced |

These are starting values, to be tuned with data from real runs. With more enemies per floor, each player's XP and gold
stay close to solo (0.83 × 1.2 ≈ 1.0). Gear goes above solo on purpose: it is the reward for playing together. The values
are fixed in the mod, so no player can change them, not even the host.
</details>

## 🙏 Help balance the game

Finding the right difficulty for 2, 3 and 4 players takes runs from many people. If you play with the mod, you can help:

1. **Agree to send run summaries.** A window asks on first launch: click **Enviar resumos** (Send summaries).
2. **Play solo too.** Solo runs are the baseline for comparison.
3. **Tell us how it felt.** Open an [issue](https://github.com/SrMackenzie/HellClockCoop/issues) with the number of players, the difficulty and the floor. English is fine.

<details>
<summary><b>What is sent, and how to delete it</b></summary>

Sending is optional and can be turned off at any time (`EnviarResumoAnonimo`, under `[Metricas]` in the config file). A
summary holds only run data: time and enemies per floor, damage, deaths, downs and revives, level, difficulty, result,
versions, date and time. It also carries a random installation id. It has **no name, SteamID, files or logs**.

Summaries go to a Firestore database used only by this mod, whose [rules](docs/firebase/firestore.rules) only allow
creating them: nobody can read them over the internet. Google receives your IP address when you send, as with any
connection, but it is not stored in the summary. Summaries are kept until balancing is finished and then deleted. To have
yours deleted sooner, open an [issue](https://github.com/SrMackenzie/HellClockCoop/issues) with the contents of `BepInEx/HellClockCoop/instalacao.txt`.
</details>

## 📈 Progress

<p align="center"><img src="assets/progresso.en.svg" alt="Progress by phase" width="880"></p>

A phase only counts as done once it is confirmed running in the game on two PCs. The full plan is in the
**[ROADMAP](ROADMAP.md)** and every version is in the **[CHANGELOG](CHANGELOG.md)**, both in Portuguese.

## ⚙️ How it works

The mod runs inside each player's game through **BepInEx 5** and changes its behavior with **HarmonyX** patches.
Networking uses the Steamworks library that ships with the game: lobbies plus *SteamNetworkingMessages*, relayed by Steam.
Each PC has **a single real player**, and allies are avatars.

```mermaid
flowchart LR
    subgraph H["🖥️ Host"]
        HJ["Local player"]
        HR["Run, floor, Hell Clock<br/>enemies with AI"]
        HA["Ally avatars<br/>(enemy targets)"]
    end
    subgraph C["🖥️ Guest"]
        CJ["Local player"]
        CR["Run following the host<br/>replicas without AI"]
        CA["Host avatar"]
    end
    HR -- "floor plan · timer · enemy spawn/death/state · enemy skills" --> CR
    CJ -- "hits on replicas" --> HR
    HJ <-- "20 Hz snapshots · skill effects · damage numbers" --> CJ
    HJ -. draws .-> CA
    CJ -. draws .-> HA
```

| Who decides | What |
|---|---|
| **Host** | Floor, spawns, Hell Clock, enemies (AI, health, death), chests, end of the run |
| **Each player** | Their own character, the damage they deal and take, loot, XP and save |

<details>
<summary><b>Technical details</b></summary>

- **Managed stripping:** the game ships a reduced `mscorlib` that BepInEx cannot run on. The package includes the full Mono base libraries for Windows, and `tools/refcheck` makes sure the mod uses no API missing from the game.
- **Avatars:** a clone of the character with all logic removed. Animation is synced by layer state, weight, parameters and torso bone rotation.
- **Enemies:** the host numbers each enemy and sends its definition, type and rolled affixes. The guest creates the replica through the game's own `EnemyManager`, without AI. Guest hits are reported to the host. Deaths come from the host and trigger each player's local loot.
- **Skills:** every effect starts in `GameplayFx.CreateFx` from an Addressables prefab with the same GUID in both games. The receiver creates a visual-only copy.
- **Safety:** every patch target is checked at startup. If a game update removed one, nothing is patched.
- **Updater:** a BepInEx preloader patcher that checks the author's RSA signature and the SHA-256 of every file, and rolls back if a check fails.

Every patch, message and decision is documented in [`docs/ARQUITETURA.md`](docs/ARQUITETURA.md) (in Portuguese).
</details>

## 🛠️ For developers

C# on .NET Framework 4.x, BepInEx 5.4.23.6, HarmonyX, Unity 6000.0.60f1 (Mono). Code, comments and docs are in Brazilian Portuguese.

<details>
<summary><b>Build, test and package</b></summary>

```bash
# build the plugin and the updater (.NET SDK 10, no NuGet)
scripts/build.sh "<game>/Hell Clock_Data/Managed" "<BepInEx>/BepInEx/core"

# tests: network messages, APIs removed by stripping, updater
dotnet run --project tools/codectest -c Release -p:HellClockManaged="<game>/Hell Clock_Data/Managed" -- build/HellClockCoop.dll
dotnet run --project tools/refcheck -c Release -- "<game>/Hell Clock_Data/Managed" build/HellClockCoop.dll
dotnet run --project tools/refcheck -c Release -- "<game>/BepInEx/unstripped_corlib" build/HellClockCoop.Atualizador.dll
dotnet run --project tools/atualizadortest -c Release

# player zip + release folder (manifest signed with a private key kept outside the repository)
python3 scripts/empacotar.py --bepinex BepInEx_win_x64_5.4.23.6.zip --corlib <swyf-modding/Setup>/vendor/corlib

# progress panels, ROADMAP, CHANGELOG and site, from docs/roadmap.json and docs/changelog.json
python3 scripts/gerar-progresso.py
```
</details>

Read **[CONTRIBUTING.md](CONTRIBUTING.md)** for the project rules and **[docs/DESENVOLVIMENTO.md](docs/DESENVOLVIMENTO.md)** for the environment setup.

## 🧭 Sister project

**[Hell Clock: save reader and build maker](https://claude.ai/artifact/VUQi2ne8Ho6CN3ixZwLCUK)**, also by SrMackenzie. It
reads your save, shows presets, relics and damage per skill for each run, and puts builds together (in Portuguese).

## 🤝 Credits

- **Author:** [SrMackenzie](https://github.com/SrMackenzie) · **Testing:** friends of the project
- **Hell Clock** © Rogue Snail, published by Mad Mushroom. [Get the original on Steam](https://store.steampowered.com/app/1782460/Hell_Clock/).
- [BepInEx](https://github.com/BepInEx/BepInEx) (LGPL-2.1) · [HarmonyX](https://github.com/BepInEx/HarmonyX) (MIT) · [UnityDoorstop](https://github.com/NeighTools/UnityDoorstop) (LGPL-2.1) · Mono libraries (MIT) via [swyf-modding/Setup](https://github.com/swyf-modding/Setup) · [ILSpy](https://github.com/icsharpcode/ILSpy) (MIT), used only locally for study

## 📜 License

The mod's code is under the **[MIT license](LICENSE)** © 2026 SrMackenzie. Hell Clock and its names, art and content belong
to Rogue Snail and are **not** covered by it. That includes the scenes in [`assets/cenas`](assets/cenas), rendered from the
game's models only to present the mod. If the studio asks, they will be removed.

<p align="center"><sub>Made with ⏳ and 🔥 by SrMackenzie · co-op only: the mod does not touch leaderboards or the game's online features.</sub></p>

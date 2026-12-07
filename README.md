# Honey Mission

**[Play on itch.io](https://itsmaruma.itch.io/honey-mission)**

<p align="center">
  <img src="Screenshots/Cover.png" alt="Honey Mission" width="440"/>
</p>

> [!IMPORTANT]
> **CREATED SOLO IN 36 HOURS FOR THE [DTJ36](https://itsmaruma.itch.io/honey-mission) GAME JAM!**
>
> Built from scratch in 36 hours during a game jam, later upgraded to Unity 6 and polished for open-source release (unified hand-painted cave art, custom SFX, scene transitions, bugfixes, and cleaned-up scripts).

A 2D physics arcade-puzzle game built in Unity. Guide the Queen Bee and her swarm through mossy caverns, launch worker bees to shatter rock obstacles, avoid sticky spider webs, and bring the hive home.

## Screenshots

| Main Menu | Level 1 |
| :---: | :---: |
| <img src="Screenshots/Menu.png" width="420"/> | <img src="Screenshots/Level1.png" width="420"/> |

| Level 2 | Level 3 |
| :---: | :---: |
| <img src="Screenshots/Level2.png" width="420"/> | <img src="Screenshots/Level3.png" width="420"/> |

## Controls

- **`W A S D` / Arrow Keys** — Fly and steer the Queen Bee
- **`Hold & Release Left Mouse Button`** — Aim and launch a worker bee from your swarm
- **`R`** — Restart current level
- **`Esc`** — Return to Main Menu
- **`Mute` button** (Main Menu) — Toggle audio

## Tech Stack

- **Engine:** Unity `6000.3.29f1` (2D Built-in Render Pipeline)
- **Language:** C#
- **Systems:** 2D Physics (`Rigidbody2D` / `Collider2D`), uGUI, TextMeshPro, AudioSource + `PlayerPrefs` mute persistence

## Project Structure

- `Assets/Scripts/` — Player movement, swarm follow chain & shooter mechanics, destructible rocks, spider webs, audio manager, scene transitions, and intro splash
- `Assets/Scenes/` — `Menu`, `Level-1`, `Level-2`, `Level-3`, and `Credits`
- `Assets/Prefabs/` — Player, swarm bee, destructible rock, spider web, hive finish trigger, and HUD prefabs
- `Assets/Sprites/` — Hand-painted mossy cave sprites, bees, cave background, UI elements, and mossy cavern tileset
- `Assets/Sound/` — Background arcade loop and custom gameplay SFX

## Asset Credits

- **Mossy Tileset** (`Assets/Sprites/Mossy Tileset/`) — Mossy Cavern Tileset by Maaot
- **Background Music** (`Assets/Sound/moodmode-retro-game-arcade-236133.wav`) — Retro Game Arcade by Moodmode (Pixabay)
- **Custom Artwork & SFX** — Bees, cave backdrop, UI, props, and gameplay sound effects (`sfx_*.wav`) created for this release

## License

This project is open source under the [MIT License](LICENSE).

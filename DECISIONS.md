# DECISIONS — Gem Runner

What I asked the AI agent, what went wrong, what I changed and why.

## Week 10 — Assignment 10: three enemy types

- 2026-11-12  Asked the agent (Claude Code) for three enemy types with state machines for my 2D
  platformer. It wrote `EnemyBase` (shared sight check: distance + angle + Raycast against the
  Ground layer) and three scripts: `PatrollerEnemy` (Patrol → Chase → WindUp → Lunge → Cooldown),
  `ShooterEnemy` (Watch → Aim → Shoot → Cooldown) and `ChargerEnemy` (Idle → WindUp → Charge → Recover).
- 2026-11-12  Decision: kept my old `Enemy.cs` on every new enemy for stomp / bullet kill / contact
  damage, so the new scripts only add behaviour and `Bullet.cs` did not need changes.
- 2026-11-12  Decision: enemies move with `transform`, not Rigidbody2D, so the Patroller is limited
  by a "leash" around its waypoints and the Charger stops on a wall or a ledge (two Raycasts).
- 2026-11-12  Fairness: every attack has a wind-up (Patroller 0.5 s, Shooter 0.6 s with a red aim
  line, Charger 0.7 s with shaking) and a cooldown; no enemy attacks while it is off-screen.

- 2026-11-12  Agent mistake: the Shooter got the same sprite as my old enemies (sheet index 18),
  so I could not tell them apart in the level. Changed it to the orange block (index 11).
- 2026-11-12  Agent mistake: default vision range was too long (7–9 units), enemies reacted before
  I could read them. I noticed it while testing and asked for shorter defaults (5–6).
- 2026-11-12  Found while testing: the hero could not jump on the moving platform. Cause: the
  platform was on the Default layer and the ground check only looks at the Ground layer. Moved the
  platform to Ground; the agent also made the hero ride with the platform.
- 2026-11-12  Controls felt hard on the phone. Asked the agent to improve `PlayerController`: stick
  dead zone, coyote time 0.12 s, jump buffer 0.15 s, short press = low jump. It also fixed my old
  bug where the jump sound played even in the air.

- 2026-11-12  Playtest change: raised the player speed from 6 to 15 in the PlayerStats asset and checked it in Play mode.

## Week 11 — Assignment 11: data and saves

- 2026-11-16  Asked the agent (Claude Code) to move all balance numbers into ScriptableObjects and add
  a JSON save. It made `PlayerStats`, `EnemyStats`, `BossStats`, `ItemStats`, `LevelData` and rewrote
  `PlayerController`, `PlayerHealth`, `PlayerShooter`, `Enemy`, the three enemy scripts, `Boss` and
  `Pickup` to read from them. One `EnemyStats` asset per enemy type (Patroller, Shooter, Charger, Walker).
- 2026-11-16  Save: `SaveData` + `SaveSystem` (JsonUtility, `Application.persistentDataPath/save.json`,
  try/catch, defaults if the file is missing or broken). I told it NOT to use BinaryFormatter.
  `unlockedLevels` is a `List<int>`, because JsonUtility cannot save a Dictionary.
- 2026-11-16  Saves happen after a level (`LevelManager.Complete`), when the volume changes
  (`SaveSystem.SetVolume`) and in `OnApplicationPause(true)`.
- 2026-11-16  `LevelManager` reads a `LevelData` asset (spawns, time limit, gems needed, next level), so
  the same code runs all three levels. The boss level finishes through `Boss.TakeHit` -> `Complete`.

- 2026-11-16  Agent mistake: the editor tool that sets up my data used `FindObjectsSortMode`, which this
  Unity version marks as obsolete, so the Console was full of warnings. I asked for a fix; the agent
  removed the argument from all 9 calls.
- 2026-11-16  My mistake: I ran "Assign Stats" and "Add LevelManager" before "Create Data Assets" and got
  "Run Data 1 first" / "No LevelData for scene Level2". The assets did not exist yet. I ran the menu items
  in the right order and it worked.
- 2026-11-19  Agent mistake: the new scripts and data assets were committed without their `.meta` files.
  On a fresh clone Unity would make new GUIDs and every reference in the scenes would turn into "Missing".
  I added all the `.meta` files and the `ItemStats` on the Gem and Heart prefabs in a new commit.
- 2026-11-19  Decision: the gem and the heart share one `Pickup` script and differ only by their
  `ItemStats` asset (score 10 / heal 1), so I can change the value without touching code.

- 2026-11-19 «Agent mistake: I was told to drag “any TMP text” into Timer Label, so the timer overwrote the Resume and Back to Menu button text with numbers. The agent now creates a dedicated TimerText and ignores button texts.»

- 2026-11-19  Live balance test: changed patrolSpeed in EnemyStats_Patroller from 2 to 10 in Play mode, and the enemy moved faster with no code edits.

## Week 12 — Assignment 12: sound pass

- 2026-11-16  Asked the agent (Claude Code) for a full sound layer. It wrote `AudioConfig` (all clips and
  mixer names in one asset in `Assets/Resources`), `AudioManager` (one object, `DontDestroyOnLoad`, created
  before the first scene so music does not restart on level load) and a static `GameAudio.Play(Sfx.X)`
  that all my scripts call instead of `AudioSource.PlayClipAtPoint`.
- 2026-11-16  10 sound events: jump, hit, pickup, enemy wind-up, enemy death, UI click, win, lose, shoot,
  boss hit. The wind-up sound plays at the start of the wind-up in `EnemyBase` and in the boss loop, so an
  attack can be heard before it lands. UI click is added to every `Button` when a scene loads.
- 2026-11-16  Two music tracks (menu + win, level) with a 1 s crossfade on two AudioSources.
- 2026-11-16  Volume: Music and SFX sliders are saved in `save.json` (0..1) and sent to the mixer as
  `Log10(value) * 20` dB. Pause calls the `Paused` snapshot (quieter, lowpass).
- 2026-11-16  Variation: `PlaySfx` picks a random pitch 0.92–1.08 for each repeated sound.
- 2026-11-16  Decision: removed the old `AudioClip` fields from player, pickup, enemy and boss scripts, so
  there is one place to change sounds. Replaced the old single `volume` in the save with `musicVolume` and `sfxVolume`.

- 2026-11-26  Agent mistake: again the new audio scripts and wav files were committed without `.meta` files. I found it
  with a local check before the pull request and committed all of them (plus `MainMixer` and `AudioConfig.asset`).
- 2026-11-26  Agent mistake: it did not tell me that the old `Music` object (a plain AudioSource) was still in the
  level scenes, so two music tracks would play at once. I deleted it from Level1, Level2, Level3_Boss and MainMenu.
- 2026-11-26  My mistake: I typed the exposed parameter names (`MusicVol`, `SFXVol`) into the mixer group names, so the
  "Audio 1" menu could not find the groups `Music` and `SFX`. I renamed the groups back and renamed the parameters.
- 2026-11-26  Mix: set the Music lowpass to 22000 Hz in `Normal` and 800 Hz in `Paused`, Master -6 dB in `Paused`.

## Week 13 — Assignment 13: juice pass

- 2026-11-26  Asked the agent (Claude Code) for game feel. It wrote `JuiceConfig` (all effect numbers in
  `Assets/Resources`) and `JuiceManager` (one object, `DontDestroyOnLoad`) with a static `Juice` API, the same
  pattern as `AudioManager`. Gameplay scripts call `Juice.Burst(Fx.X, pos)` next to `GameAudio.Play`.
- 2026-11-26  Particles on 7 events: player hit, enemy death, gem pickup, heart pickup, jump/landing dust,
  boss hit, win confetti. Particle systems are built once in code and reused with `Emit`, no Instantiate per hit.
- 2026-11-26  Hit flash: my own Shader Graph `HitFlash` (`_FlashAmount` lerps the sprite to white). The agent sets
  it with a `MaterialPropertyBlock`, so no new material is created on every hit.
- 2026-11-26  Hit stop 0.05 s sets `timeScale` to 0.02, not 0, and only restores 1 if the game is not paused,
  so it never breaks the pause menu. Screen shake: small on enemy kill, strong on player hit and boss hit.
- 2026-11-26  Post-processing from a URP Volume made by code on every scene: bloom 0.6, contrast +10,
  saturation +15, vignette 0.25. Soft values so the effects never hide enemies or the on-screen controls.
- 2026-11-26  Decision: win and death now wait 0.6–0.8 s (real time) before loading the scene, otherwise the
  particles were never visible. `targetFrameRate = 60`, because iOS runs at 30 by default.
- 2026-11-26  An "FX ON/OFF" button and an FPS counter at the bottom of the screen, for the before/after video
  and the FPS screenshot on the phone.

<!-- TODO (Dias): after testing on the phone, add 1-3 lines: what the agent got wrong and what you changed, e.g.
- 2026-12-xx  Bloom made ... too bright: intensity 0.6 -> ...
- 2026-12-xx  FPS on my iPhone with all effects: ...
-->


## Week 14 — Assignment 14–15: release sprint

- 2026-12-04  Asked the agent (Claude Code) to start the release sprint with kz/ru/en and object pooling.
  It checked `PressStart2P-Regular.ttf` and found all Kazakh letters in it, so the font stays the same.
- 2026-12-04  Localization: one table in `Loc` (key = English text), the language is saved in `save.json`
  (version 3) and kept on progress reset. Labels are found automatically on every scene load, texts shrink to fit,
  and the language button in the main menu is created by code.
- 2026-12-04  Pooling: `UnityEngine.Pool.ObjectPool` per prefab for bullets and fireballs. Particles were already
  reused with `Emit`. Level enemies are placed in the scenes and never respawn, so on death they are only switched
  off instead of destroyed.
- 2026-12-04  For the Profiler before/after: a menu toggle turns pooling off in the editor, holding F fires every
  frame, and the marker `GemRunner.Fire` shows GC Alloc of one shot.
- 2026-12-06  My bug report: the bullet flew through walls. Cause: the bullet is a trigger and only knew about
  enemies. Agent fix: bullets and enemy fireballs now disappear on the `Ground` layer. It first also checked spikes
  (they have `destroyOnHit` too, and sit on the ground), so I made the check apply only to flying objects.
- 2026-12-06  I asked for better levels. First the agent wrote an editor menu that added platforms and enemies, but I
  did not like it and asked for the levels to be made directly in the Tilemap, not by a ready script. I threw that menu
  away. The agent then rebuilt the tilemaps of all 3 levels in the scene files with grass edge tiles, dirt under the
  grass, stairs, floating platforms and terraces, and placed gems in arcs over pits, hearts, spikes and enemies by hand.
  Jump limits (about 2.8 tiles up, 5 tiles across) decided every step height and gap. Level 2 has a 6-tile pit that
  is wider than one jump, so it gets a moving platform (a new `MovingPlatform` script on the Ground layer, because the old
  animated one was not on the ground layer and the player could not stand on it).
- 2026-12-06  Ads: AdMob SDK 11.7.0 from OpenUPM, only Google TEST ids (`AdIds`). Banner only in the main menu,
  interstitial only when a level ends and at most once per 180 s, rewarded button in the pause menu: the heart is
  given inside the reward callback, never on click. In the editor the ads are mocked, on Android they are real.
- 2026-12-06  Privacy policy: `docs/privacy-policy.html` (GitHub Pages), linked from the main menu. The contact is a
  GitHub issues link, not my email. Keystore files are in `.gitignore`; I type the keystore password myself.
- 2026-12-06  My bug report: the player does not fit into a gap of one block, and enemies sometimes walk through
  walls. Cause 1: the player is 1.33 tall and wide, but I built floating platforms with 1 tile of space under them.
  The agent changed them to solid 2-tile blocks and wrote a check that finds any 1-tile gap in the tile map.
  Cause 2: enemies move with `transform`, so physics never stops them and the old wall check started at the centre
  of the body, which is wider than the check. New `EnemyBase.CanStep` checks wall at chest and feet height and a
  cliff ahead, and uses the body width and the step length. Patroller, its lunge and Charger use it.

- Player collider shrunk to 0.85x1.2 (was 1.33x1.33) so the character fits through a one-tile gap; the boss now stops at walls instead of sliding through them (Boss.cs raycast).

- 2026-12-09  UI polish by code (`UIPolish`): dark backing under the volume sliders and best score, dark outline on HUD texts, buttons shrink a little when pressed, panels fade in over 0.15 s. Sliders went back to the bottom-left because they were invisible on the white clouds.
- 2026-12-09  Removed the HUD text outline again: on the phone the timer showed broken letters, because the outline makes a new material for the pixel font that does not see its second atlas. Tested the new APK on a second phone (Samsung Galaxy S24 FE): 60 FPS.
- 2026-12-09  Boss fight redesign after playtest ("boss too fast, too easy, never moves up"): the boss now flies a slow figure-8 over the arena (moveSpeed 15 -> 0.55, vertical range 2.2), so you have to climb a 3-tier arena (steps, mid platforms, top platform) to hit it with horizontal shots. HP 5 -> 12. Phase 2 below half HP: flies 1.5x faster, shoots a 3-ball spread and every third attack a ring of 8 slow fireballs. All numbers stay in BossStats.
- 2026-12-09  Boss fireballs fly through the arena platforms (they broke on the tiles because the boss now flies over them). Only the boss sets this flag, the Shooter fireballs in level 2 still break on walls.
- 2026-12-09  Pause menu: the rewarded "+1 heart" button sat at the bottom of the small pause panel and covered Restart and Menu. Now all four buttons stand in one column with the same step, and a dark backdrop sits behind them.
- 2026-12-09  Profiler, marker GemRunner.Fire: 128 B GC Alloc per shot with pooling off, 0 B with pooling on after the pool has warmed up (about 2 s of shooting, because a bullet lives 2 s).

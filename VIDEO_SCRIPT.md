# Gem Runner — release video script (2–3 min, English)

Read the lines slowly. Times are a guide. Left column: what is on screen.

## Part 1 — the game on the phone (~60 s)

| Screen | Say |
|---|---|
| Phone, main menu with the test banner at the bottom | "This is Gem Runner, a 2D platformer built in Unity 6 for Android. Here is the release build running on my phone." |
| Tap the language button: ҚАЗ → РУС → ENG | "The whole interface is in Kazakh, Russian and English. The font has all Kazakh letters, like ә, ғ, қ, ң, ө, ұ, ү, һ and і." |
| Tap Privacy Policy | "The privacy policy opens from the menu. It is hosted on GitHub Pages." |
| Level 1: run, jump, shoot, collect gems | "The player collects gems to open the exit, shoots enemies and avoids spikes." |
| Pause → Watch ad: +1 heart | "In the pause menu there is a rewarded ad. The heart is given only in the reward callback, after the ad is finished." |
| Finish Level 1 → interstitial | "Interstitial ads appear only between levels, and not more often than every three minutes. The banner is shown only in menus." |
| FPS counter, second phone | "The game runs above 30 frames per second on two phones: my [model] and my friend's [model]." |

## Part 2 — script map (~90 s, screen recording of Unity / VS Code)

| Screen | Say |
|---|---|
| `Assets/Scripts/Ads/AdManager.cs` | "Ads. AdManager is one object for the whole game. It uses only Google test IDs, stored in the AdIds class. In the editor it shows a mock ad, on Android it uses the AdMob SDK." |
| `ShowInterstitialThen`, `CooldownPassed` | "ShowInterstitialThen shows an interstitial between levels and checks the 180 second interval, then loads the next scene." |
| `Ads/RewardedHeartButton.cs` | "RewardedHeartButton adds the button to the pause menu. The heal happens inside the reward callback only." |
| `SceneLoader.cs` → `LoadNext` | "SceneLoader.LoadNext is the only place where levels change, so the interstitial rule lives in one place." |
| `SaveData.cs`, `SaveSystem.cs` | "Saves. SaveData is a JSON file with a version number. It stores unlocked levels, the best score, music and sound volume and the chosen language. SaveSystem saves on level complete and when the app is paused." |
| `Localization/Loc.cs` | "Languages. Loc has one table: the key is the English text, with Kazakh, Russian and English values. The first language comes from the phone, then from the save." |
| `LocalizationBoot.cs`, `LocalizedText.cs`, `LocalizedSprite.cs` | "LocalizationBoot runs on every scene load, finds all texts from the table and makes them translatable. LocalizedSprite swaps the Fire and Jump button pictures, because the words are drawn in the image." |
| `Pooling/Pool.cs`, `PooledObject.cs` | "Pooling. Pool keeps a Unity ObjectPool for every prefab: player bullets, enemy fireballs and the boss fireballs. Fire takes an object from the pool, Despawn returns it. Particles are reused with Emit, and dead enemies are only deactivated." |
| Profiler screenshots before / after | "In the Profiler, the marker GemRunner.Fire allocated [X] bytes per shot without the pool, and zero bytes with the pool." |
| `Assets/Editor/ReleaseAndroidMenu.cs` | "Build. This menu sets IL2CPP, ARM64, the version code and App Bundle. The keystore is outside the project and keystore files are in gitignore, so it is not in the public repository." |
| `DECISIONS.md` | "All decisions, including what I changed after the AI agent, are in DECISIONS.md. Thank you." |

Replace `[model]` and `[X]` with your real numbers before recording.

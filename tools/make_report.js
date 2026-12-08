// Builds report/Gem_Runner_Report.docx (formal report, A4).
// Screenshots come from report/screens/<name>.png|jpg; a missing file gives a grey placeholder.
// Run: node tools/make_report.js   (needs the npm package "docx")
const fs = require('fs');
const path = require('path');
const {
  Document, Packer, Paragraph, TextRun, ImageRun, Table, TableRow, TableCell, WidthType,
  AlignmentType, HeadingLevel, LevelFormat, BorderStyle, PageBreak, ShadingType,
  Header, Footer, PageNumber, TableOfContents, ExternalHyperlink, VerticalAlign,
} = require('docx');

const ROOT = path.join(__dirname, '..');
const OUT = path.join(ROOT, 'report');
const SCREENS = path.join(OUT, 'screens');

const BODY = 'Calibri';
const HEAD = 'Calibri';
const NAVY = '1F3864';
const GREY = '595959';
const RULE = '1F3864';
const PAGE_W = 11906, PAGE_H = 16838;
const M_TOP = 1134, M_BOTTOM = 1134, M_LEFT = 1418, M_RIGHT = 851;   // 2 / 2 / 2.5 / 1.5 cm
const TEXT_W = PAGE_W - M_LEFT - M_RIGHT;                             // 9637 DXA

// ---------- helpers ----------
const run = (t, o = {}) => new TextRun({ text: t, font: BODY, size: 23, ...o });
const para = (children, o = {}) => new Paragraph({
  alignment: AlignmentType.LEFT, spacing: { before: 0, after: 140, line: 300 },
  ...o, children,
});
const p = (t, o = {}) => para(Array.isArray(t) ? t : [run(t)], o);
const plain = (t, o = {}) => p(t, { indent: { firstLine: 0 }, ...o });
const h1 = (t) => new Paragraph({ heading: HeadingLevel.HEADING_1, children: [new TextRun({ text: t })] });
const h2 = (t) => new Paragraph({ heading: HeadingLevel.HEADING_2, children: [new TextRun({ text: t })] });
const code = (t) => run(t, { font: 'Consolas', size: 20 });
const it = (t) => run(t, { italics: true });
const pageBreak = () => new Paragraph({ children: [new PageBreak()] });
const link = (url) => new ExternalHyperlink({ link: url, children: [run(url, { color: '1F4E99', underline: {} })] });

const numbered = (ref) => (t) => new Paragraph({
  numbering: { reference: ref, level: 0 }, alignment: AlignmentType.LEFT,
  spacing: { after: 80, line: 300 }, children: Array.isArray(t) ? t : [run(t)],
});
const dash = (t) => new Paragraph({
  numbering: { reference: 'dash', level: 0 }, alignment: AlignmentType.JUSTIFIED,
  spacing: { after: 80, line: 300 }, children: Array.isArray(t) ? t : [run(t)],
});

// ---------- tables: three-rule style (top, under header, bottom) ----------
let tableNo = 0;
const NONE = { style: BorderStyle.NONE, size: 0, color: 'FFFFFF' };
function table(caption, widths, rows) {
  tableNo++;
  const scale = TEXT_W / widths.reduce((a, b) => a + b, 0);
  const w = widths.map((x) => Math.round(x * scale));
  w[w.length - 1] += TEXT_W - w.reduce((a, b) => a + b, 0);
  const last = rows.length - 1;
  const t = new Table({
    width: { size: TEXT_W, type: WidthType.DXA },
    columnWidths: w,
    rows: rows.map((cells, r) => new TableRow({
      tableHeader: r === 0, cantSplit: true,
      children: cells.map((c, i) => new TableCell({
        width: { size: w[i], type: WidthType.DXA },
        verticalAlign: VerticalAlign.TOP,
        borders: {
          left: NONE, right: NONE,
          top: r === 0 ? { style: BorderStyle.SINGLE, size: 12, color: RULE } : NONE,
          bottom: r === 0 ? { style: BorderStyle.SINGLE, size: 6, color: RULE }
            : r === last ? { style: BorderStyle.SINGLE, size: 12, color: RULE }
            : { style: BorderStyle.SINGLE, size: 2, color: 'D9D9D9' },
        },
        shading: r === 0 ? { fill: 'EEF1F6', type: ShadingType.CLEAR, color: 'auto' } : undefined,
        margins: { top: 60, bottom: 60, left: 100, right: 100 },
        children: [new Paragraph({ spacing: { after: 0, line: 264 },
          children: [new TextRun({ text: String(c), font: r === 0 ? HEAD : BODY, size: 20, bold: r === 0, color: r === 0 ? NAVY : undefined })] })],
      })),
    })),
  });
  const cap = new Paragraph({ keepNext: true, spacing: { before: 200, after: 80 },
    children: [new TextRun({ text: caption, font: HEAD, size: 20, bold: true, color: NAVY })] });
  return [cap, t, new Paragraph({ spacing: { after: 120 }, children: [] })];
}

// ---------- figures ----------
let figNo = 0;
function imageSize(file) {
  const b = fs.readFileSync(file);
  if (b[0] === 0x89) return { w: b.readUInt32BE(16), h: b.readUInt32BE(20), type: 'png', data: b };
  let i = 2;
  while (i < b.length) {
    const m = b[i + 1], len = b.readUInt16BE(i + 2);
    if (m >= 0xC0 && m <= 0xC3) return { h: b.readUInt16BE(i + 5), w: b.readUInt16BE(i + 7), type: 'jpg', data: b };
    i += 2 + len;
  }
  throw new Error('unknown image ' + file);
}
function figCaption(caption) {
  figNo++;
  return new Paragraph({ alignment: AlignmentType.CENTER, spacing: { before: 60, after: 240 },
    children: [new TextRun({ text: caption, font: HEAD, size: 20, italics: true, color: GREY })] });
}
function figure(name, caption, maxW = 520) {
  for (const ext of ['.png', '.jpg', '.jpeg']) {
    const f = path.join(SCREENS, name + ext);
    if (!fs.existsSync(f)) continue;
    const im = imageSize(f);
    const w = Math.min(maxW, im.w), h = Math.round(w * im.h / im.w);
    return [new Paragraph({ alignment: AlignmentType.CENTER, keepNext: true, spacing: { before: 120, after: 0 },
      children: [new ImageRun({ type: im.type, data: im.data, transformation: { width: w, height: h },
        altText: { title: caption, description: caption, name } })] }), figCaption(caption)];
  }
  return [new Paragraph({ alignment: AlignmentType.CENTER, spacing: { before: 120 },
    shading: { fill: 'E7E6E6', type: ShadingType.CLEAR, color: 'auto' },
    children: [run(`[screenshot report/screens/${name}.png]`, { color: GREY })] }), figCaption(caption)];
}

// ---------- content ----------
const REPO = 'https://github.com/zhdkss/MobilePlatformer';
const POLICY = 'https://zhdkss.github.io/MobilePlatformer/privacy-policy.html';
const c = [];

// Title page
const centre = (t, o = {}, sp = {}) => new Paragraph({ alignment: AlignmentType.CENTER, spacing: { after: 80, ...sp },
  children: [new TextRun({ text: t, font: HEAD, size: 24, ...o })] });
c.push(new Paragraph({ spacing: { before: 800 }, children: [] }));
c.push(new Paragraph({ alignment: AlignmentType.CENTER, spacing: { after: 300 }, children: [new ImageRun({ type: 'png',
  data: fs.readFileSync(path.join(ROOT, 'store', 'icon_512.png')), transformation: { width: 140, height: 140 },
  altText: { title: 'Icon', description: 'Game icon', name: 'icon' } })] }));
c.push(centre('Gem Runner', { bold: true, size: 64, color: NAVY }, { after: 120 }));
c.push(centre('2D mobile platformer for Android', { size: 28, color: GREY }, { after: 600 }));
c.push(new Paragraph({ alignment: AlignmentType.CENTER, spacing: { after: 80 },
  border: { top: { style: BorderStyle.SINGLE, size: 6, color: RULE, space: 10 } },
  children: [new TextRun({ text: 'Release Sprint report · Assignment 14–15', font: HEAD, size: 28, bold: true })] }));
c.push(centre('Game Development Fundamentals · Narxoz University', { color: GREY }));
c.push(new Paragraph({ spacing: { before: 1300 }, children: [] }));
c.push(new Paragraph({ alignment: AlignmentType.CENTER, children: [new ImageRun({ type: 'png',
  data: fs.readFileSync(path.join(ROOT, 'store', 'feature_graphic_1024x500.png')), transformation: { width: 480, height: 234 },
  altText: { title: 'Feature graphic', description: 'Store feature graphic', name: 'feature' } })] }));
c.push(new Paragraph({ spacing: { before: 500 }, children: [] }));
c.push(centre('Abris Dias · December 2026', { size: 24 }));
c.push(centre('github.com/zhdkss/MobilePlatformer', { size: 22, color: GREY }));
c.push(pageBreak());

// Summary
c.push(new Paragraph({ spacing: { after: 160 }, children: [new TextRun({ text: 'Summary', font: HEAD, size: 30, bold: true, color: NAVY })] }));
c.push(p('Gem Runner is a 2D platformer for Android made in Unity 6.6. This report describes the game and the work done in the release sprint: test ads and a privacy policy, a signed App Bundle with object pooling and performance checks, and a store page in three languages.'));
c.push(...table('Results at a glance', [45, 55], [
  ['Item', 'Result'],
  ['Content', '3 levels, 5 enemy types, two-phase flying boss'],
  ['Languages', 'Kazakh, Russian, English'],
  ['Ads', 'Banner, interstitial, rewarded (Google test IDs)'],
  ['Build', 'Signed .aab, IL2CPP, ARM64, Android 8.0+'],
  ['GC Alloc per shot', '128 B without pooling, 0 B with pooling'],
  ['Frame rate', '54–58 FPS (vivo V2237), 60 FPS (Galaxy S24 FE)'],
  ['Code', '51 C# scripts, about 3,700 lines, 58 commits'],
]));
// Contents
c.push(new Paragraph({ spacing: { before: 400, after: 160 },
  children: [new TextRun({ text: 'Contents', font: HEAD, size: 30, bold: true, color: NAVY })] }));
c.push(new TableOfContents('Contents', { hyperlink: true, headingStyleRange: '1-2' }));
c.push(pageBreak());

// 1 Introduction
c.push(h1('1 Introduction'));
c.push(p('The goal was to finish the game and get it ready for Google Play. The release sprint asked for the following:'));
const obj = numbered('obj');
c.push(obj('integrate advertising (banner, interstitial and rewarded formats) using test identifiers only and publish a privacy policy;'));
c.push(obj('build a signed Android App Bundle with the IL2CPP scripting backend for the ARM64 architecture, keeping the signing key outside the repository;'));
c.push(obj('apply object pooling to frequently created objects and confirm the effect with the Unity Profiler;'));
c.push(obj('achieve at least 30 frames per second on two physical devices;'));
c.push(obj('prepare a store page and translate the game into Kazakh, Russian and English;'));
c.push(obj('record the design decisions in DECISIONS.md and present the result in a short video.'));

// 2 Game description
c.push(h1('2 Game description'));
c.push(h2('2.1 Concept'));
c.push(p('Gem Runner is a side-scrolling platformer in pixel-art style, played in landscape orientation. The player moves through a level, collects gems and reaches the exit; the exit opens only when the required number of gems has been collected. Each level has a time limit. The third level ends with a boss fight instead of an exit.'));
c.push(...table('Main design parameters', [28, 72], [
  ['Parameter', 'Value'],
  ['Genre', 'Two-dimensional platformer, side view, pixel art'],
  ['Platform', 'Android 8.0 (API 26) and later; landscape; reference resolution 1920 × 1080'],
  ['Engine', 'Unity 6.6 (6000.6.0f1), 2D URP, Input System 1.20'],
  ['Session length', 'Three levels with time limits of 120, 150 and 180 s'],
  ['Player', '3 hit points; 1.5 s of invulnerability after damage'],
  ['Languages', 'Kazakh, Russian, English'],
  ['Monetisation', 'AdMob: banner in the main menu, interstitial between levels, optional rewarded video'],
]));
c.push(h2('2.2 Controls'));
c.push(p('The game is controlled with on-screen buttons. To compensate for the lack of physical buttons, the movement code uses a stick dead zone of 0.25, a coyote time of 0.12 s and a jump buffer of 0.15 s: a jump is still accepted shortly after the character leaves a platform or shortly before it lands.'));
c.push(...table('On-screen controls', [32, 68], [
  ['Control', 'Function'],
  ['Virtual joystick (bottom left)', 'Horizontal movement'],
  ['Jump button (bottom right)', 'Jump; a short press gives a lower jump; landing on an enemy defeats it'],
  ['Fire button (bottom right)', 'Horizontal shot, cooldown 0.35 s'],
  ['Pause button (top right)', 'Pause menu: resume, restart, return to menu, rewarded video for one heart'],
]));
c.push(...figure('menu', 'Main menu with the test banner at the bottom (Samsung Galaxy S24 FE)'));
c.push(...figure('gameplay', 'Gameplay screen with the Kazakh interface: joystick, fire and jump buttons, hearts, timer and score'));

// 3 Level design
c.push(h1('3 Level design'));
c.push(p('The levels were drawn directly in the Unity Tilemap. Platform heights and gap widths were chosen from the measured jump of the character: about 2.8 tiles vertically and 5 tiles horizontally. A script checks every level for gaps of exactly one tile, because the character collider (0.85 × 1.2 units) cannot enter them.'));
c.push(...table('Levels', [8, 18, 10, 10, 54], [
  ['No.', 'Name', 'Time', 'Gems', 'Content'],
  ['1', 'Green Hills', '120 s', '10', 'Stairs, a floating platform, a moving platform over a pit; walkers and a patroller'],
  ['2', 'Danger Zone', '150 s', '12', 'Upper and lower routes, a six-tile pit with a moving platform; charger, shooter, patroller, spikes'],
  ['3', 'Boss Arena', '180 s', '–', 'Closed arena with platforms on three heights; flying boss with two phases'],
]));
c.push(p('The boss arena was redesigned after play-testing. In the first version the boss moved only horizontally along the floor and too fast, so the fight was short and could be won from one position. In the final version the boss flies along a figure-eight path, which is a Lissajous curve with a 1 : 2 frequency ratio, so it also changes height. Because the player shoots horizontally, the player has to climb the platforms to hit it. The boss has 12 hit points. Below half of its health it enters the second phase: it flies 1.5 times faster, fires a spread of three fireballs and every third attack releases a ring of eight slower fireballs.'));
c.push(...figure('level1', 'Level 1, Green Hills'));
c.push(...figure('level2', 'Level 2, Danger Zone'));
c.push(...figure('boss', 'Level 3, boss fight: the boss turns red before an attack'));

// 4 Enemies and items
c.push(h1('4 Enemies and items'));
c.push(p('Each enemy is a finite-state machine. Every attack is preceded by a visible and audible warning (red flash and a wind-up sound) and followed by a cooldown, so the player can react. Enemies do not attack while they are outside the camera view. Detection uses distance, viewing angle and a raycast against the ground layer, so walls block line of sight.'));
c.push(...table('Enemy behaviour', [16, 50, 34], [
  ['Enemy', 'States', 'Counter-play'],
  ['Walker', 'Patrol; turns at walls and ledges', 'Jump on it or shoot it'],
  ['Patroller', 'Patrol, chase, wind-up, lunge, cooldown', 'Keep distance during the wind-up'],
  ['Shooter', 'Watch, aim (visible aim line), shoot, cooldown', 'Take cover while it aims'],
  ['Charger', 'Idle, wind-up, charge, recovery (stunned)', 'Dodge the charge and attack during recovery'],
  ['Boss', 'Figure-eight flight; phase 1: aimed shot, every third attack a spread of three; phase 2: faster flight, spread of three, every third attack a ring of eight', 'Climb the platforms and shoot when the boss is level with the player'],
]));
c.push(p('Two pick-ups are available: a gem adds 10 points and counts towards opening the exit; a heart restores one hit point.'));

// 5 Architecture
c.push(h1('5 Software architecture'));
c.push(p('The code is split by subsystem. Gameplay values such as speeds, hit points and delays are stored in ScriptableObject assets and can be changed in the Inspector without recompilation. Audio, effects and advertising are handled by single persistent objects that are not destroyed when a scene is loaded. The project contains 51 C# scripts with about 3,700 lines of code.'));
c.push(...table('Subsystems and main scripts', [16, 42, 42], [
  ['Subsystem', 'Scripts', 'Responsibility'],
  ['Player', 'PlayerController, PlayerHealth, PlayerShooter', 'Movement, jump timing, health, shooting'],
  ['Enemies', 'EnemyBase, Patroller-, Shooter-, ChargerEnemy, Enemy, Boss', 'State machines, line of sight, wall and ledge checks'],
  ['Data', 'PlayerStats, EnemyStats, BossStats, ItemStats, LevelData', 'Balance values as assets'],
  ['Levels', 'LevelManager, LevelExit, SceneLoader, MovingPlatform', 'Gem goal, timer, level completion and loading'],
  ['Saving', 'SaveData, SaveSystem', 'JSON file (format version 3): unlocked levels, best score, volume, language'],
  ['Audio', 'AudioManager, AudioConfig', 'Ten sound events, two music tracks with cross-fade, audio mixer'],
  ['Effects', 'JuiceManager, JuiceConfig', 'Particles, camera shake, hit stop, hit-flash shader'],
  ['Localisation', 'Loc, LocalizationBoot, LocalizedText, LocalizedSprite', 'String table for kk, ru, en; language-specific button images'],
  ['Pooling', 'Pool, PooledObject', 'Reuse of bullets and fireballs'],
  ['Advertising', 'AdManager, RewardedHeartButton', 'Banner, interstitial and rewarded ads'],
  ['Editor tools', 'ReleaseAndroidMenu, ReleaseSetupMenu and others', 'Android settings; pooling switch for profiling'],
]));
c.push(p([run('Progress is saved with '), code('JsonUtility'), run(' to '), code('Application.persistentDataPath/save.json'),
  run(' after each completed level, after a change of settings and when the application is paused.')]));

// 6 Release sprint
c.push(h1('6 Release sprint'));
c.push(h2('6.1 Advertising and privacy policy (Part A)'));
c.push(p('Advertising uses the Google Mobile Ads Unity plugin, version 11.7.0. Only the test application identifier and test ad unit identifiers published by Google are used, so no real advertising traffic is generated.'));
c.push(...table('Advertising formats', [18, 40, 42], [
  ['Format', 'Placement', 'Rule'],
  ['Banner', 'Bottom of the main menu', 'The menu layout leaves the bottom strip free'],
  ['Interstitial', 'After a completed level, before the next scene', 'At most once every 180 s'],
  ['Rewarded', 'Pause menu, button "Watch ad: +1 heart"', 'The heart is given only in the reward callback'],
]));
c.push(p('The test banner is shown at the bottom of the main menu (see the menu screenshot in section 2). A privacy policy in English, Russian and Kazakh is published on GitHub Pages and is opened from the main menu:'));
c.push(plain([link(POLICY)], { alignment: AlignmentType.LEFT, indent: { left: 567 } }));

c.push(h2('6.2 Build configuration (Part B)'));
c.push(p('The release configuration is applied by an editor menu command so that it can be repeated.'));
c.push(...table('Android build settings', [34, 66], [
  ['Setting', 'Value'],
  ['Package name', 'com.diasabris.gemrunner'],
  ['Version', '1.0.0'],
  ['Scripting backend', 'IL2CPP'],
  ['Target architecture', 'ARM64'],
  ['Minimum API level', '26 (Android 8.0)'],
  ['Output', 'Signed Android App Bundle (.aab) for the store; APK for device testing'],
  ['Signing key', 'Stored outside the project; *.keystore and *.jks are excluded by .gitignore'],
]));

c.push(h2('6.3 Object pooling and performance (Part B)'));
c.push(p([run('Bullets, enemy fireballs and boss fireballs are created through '), code('UnityEngine.Pool.ObjectPool'),
  run('. Instead of being destroyed, an object is deactivated and returned to its pool; the next shot reuses it. Particle effects are emitted from one persistent system per effect, and defeated enemies are deactivated rather than destroyed.')]));
c.push(p([run('The method that fires a projectile is wrapped in the Profiler marker '), code('GemRunner.Fire'),
  run('. For measurement, pooling can be switched off with an editor menu command. Both measurements were taken in the editor while the fire key was held, using the CPU Usage module in Hierarchy view. The pooled result was read after about two seconds of continuous fire, when the pool already contained enough bullets (a bullet lives for 2 s).')]));
c.push(...table('Managed allocation per shot', [40, 30, 30], [
  ['Measurement', 'Pooling off', 'Pooling on'],
  ['GC Alloc in GemRunner.Fire', '128 B', '0 B'],
]));
c.push(p('Frame rate was measured with the in-game counter on the release build. Both devices stayed above the required 30 frames per second.'));
c.push(...table('Frame rate on devices', [30, 44, 26], [
  ['Device', 'Model', 'Average FPS'],
  ['Phone 1', 'vivo V2237, Android 15', '54–58'],
  ['Phone 2', 'Samsung Galaxy S24 FE (SM-S721B), Android 17', '60'],
]));
c.push(...figure('profiler_before', 'Profiler, pooling off: GemRunner.Fire allocates 128 B per shot'));
c.push(...figure('profiler_after', 'Profiler, pooling on: GemRunner.Fire allocates 0 B'));

c.push(h2('6.4 Store listing and localisation (Part C)'));
c.push(p('The store listing follows the Google Play limits. The full description exists in all three languages.'));
c.push(...table('Store listing', [34, 66], [
  ['Item', 'Value'],
  ['Title (10 of 30 characters)', 'Gem Runner'],
  ['Short description (75 of 80)', 'Run, jump and shoot through 3 pixel levels. Collect gems and beat the boss!'],
  ['Full description', 'English, Russian, Kazakh (store/listing_en.txt, listing_ru.txt, listing_kk.txt)'],
  ['Icon', '512 × 512 px, PNG'],
  ['Feature graphic', '1024 × 500 px, PNG'],
  ['Screenshots', 'Six phone screenshots (store/store_page_draft.pdf)'],
]));
c.push(p('All interface text is translated: menus, pause menu, messages, the confirmation dialog and the advertising button. The labels on the jump and fire buttons are part of the images, so a separate image is used for each language. The Press Start 2P font contains all Kazakh letters (ә, ғ, қ, ң, ө, ұ, ү, һ, і). On first launch the language is taken from the phone settings; after that the player’s choice is stored in the save file.'));
c.push(...figure('languages', 'Main menu in Kazakh, Russian and English'));

// 7 Testing
c.push(h1('7 Testing and bug fixes'));
c.push(p('The game was tested in the editor and on two phones connected over USB. The bugs found and how they were fixed:'));
c.push(...table('Bugs found during testing', [30, 34, 36], [
  ['Bug', 'Cause', 'Fix'],
  ['Bullets passed through walls', 'Trigger colliders checked only enemies', 'Projectiles are removed on contact with the ground layer'],
  ['Character did not fit into one-tile openings', 'Collider 1.33 × 1.33 on a one-unit grid', 'Collider reduced to 0.85 × 1.2; level check for one-tile gaps'],
  ['Enemies walked through walls', 'Movement by transform and by a fixed animation', 'Wall and ledge raycasts before every step'],
  ['Long pause before the next level', '0.8 s delay and a 2 s editor advertising placeholder', 'Delay 0.3 s, placeholder 1 s'],
  ['Application closed on start', 'AdMob application identifier missing in the manifest', 'Test identifier stored in the plugin settings'],
  ['Buttons did not respond on Android', 'Legacy input module with the new Input System', 'InputSystemUIInputModule in all scenes'],
  ['Banner covered a menu button', 'Buttons placed in the bottom strip', 'Menu moved up; secondary buttons moved to a side column'],
  ['Timer shown with broken characters', 'Text outline created a material without the second font atlas', 'Outline removed'],
  ['Boss too fast and easy', 'High oscillation speed, 5 HP, movement only along the floor', 'Figure-eight flight, 12 HP, second phase, three-level arena'],
  ['Boss fireballs disappeared at once', 'Fireballs collided with platforms near the flying boss', 'Boss fireballs ignore the arena tiles'],
  ['Rewarded button covered pause menu buttons', 'Button anchored to the bottom of a small panel', 'Buttons arranged in one column with a dark backdrop'],
]));

// 8 AI
c.push(h1('8 Use of AI tools'));
c.push(p('An AI coding assistant (Claude Code) was used to write most of the scripts according to my instructions. I defined the tasks, tested every change in the editor and on the phones, and reported defects with screenshots. All requests, the assistant’s mistakes and my own changes are recorded in DECISIONS.md in the repository.'));
c.push(p('Decisions that were mine include the following: levels are drawn in the Tilemap by hand instead of being generated by an editor script; only test advertising identifiers are used; the signing key is kept outside the repository and its password is entered only by me; enemy view range, sprites and player speed were changed after play-testing; the boss fight was redesigned after I found it too fast and too easy.'));

// 9 Conclusion
c.push(h1('9 Conclusion'));
c.push(p('All tasks of the release sprint were completed. The game contains three levels, five enemy types and a two-phase boss, and it is fully translated into three languages. Advertising works with test identifiers and a privacy policy is published. A signed App Bundle was built with IL2CPP for ARM64. Object pooling removed the per-shot allocation (128 B to 0 B), and the game runs at 54–60 frames per second on two phones. The repository contains 58 commits made between 29 October and 9 December 2026.'));
c.push(p('Further work includes upload of the App Bundle to the internal testing track of Google Play, replacement of the test advertising identifiers after the developer account is approved, and additional levels and enemy types.'));

// References
c.push(h1('Sources'));
const ref = numbered('refs');
c.push(ref([run('Unity Technologies. ObjectPool<T0>. Unity Scripting API. '), link('https://docs.unity3d.com/ScriptReference/Pool.ObjectPool_1.html')]));
c.push(ref([run('Unity Technologies. Profiler window. Unity Manual. '), link('https://docs.unity3d.com/Manual/Profiler.html')]));
c.push(ref([run('Google. Enable test ads. Google Mobile Ads Unity plugin. '), link('https://developers.google.com/admob/unity/test-ads')]));
c.push(ref([run('Google. Add preview assets to showcase your app. Play Console Help. '), link('https://support.google.com/googleplay/android-developer/answer/9866151')]));
c.push(ref([run('Kenney. Pixel Platformer asset pack (CC0). '), link('https://kenney.nl/assets/pixel-platformer')]));
c.push(ref([run('CodeMan38. Press Start 2P (SIL Open Font License 1.1). '), link('https://fonts.google.com/specimen/Press+Start+2P')]));

// Appendix
c.push(pageBreak());
c.push(h1('Appendix A. Assets and licences'));
c.push(...table('Third-party and own assets', [40, 36, 24], [
  ['Asset', 'Source', 'Licence'],
  ['Tiles, characters, items, backgrounds', 'Kenney, Pixel Platformer', 'CC0 1.0'],
  ['Font Press Start 2P', 'CodeMan38, Google Fonts', 'SIL OFL 1.1'],
  ['Google Mobile Ads Unity plugin', 'Google', 'Apache 2.0'],
  ['Sound effects and music', 'Made for this project', 'Own work'],
  ['Joystick and button images', 'Made for this project', 'Own work'],
]));
c.push(plain([run('Repository: ', { bold: true }), link(REPO)], { alignment: AlignmentType.LEFT }));
c.push(plain([run('Privacy policy: ', { bold: true }), link(POLICY)], { alignment: AlignmentType.LEFT }));

// ---------- document ----------
const doc = new Document({
  creator: 'Abris Dias',
  title: 'Gem Runner: Release Sprint Report',
  styles: {
    default: { document: { run: { font: BODY, size: 23 } } },
    paragraphStyles: [
      { id: 'Heading1', name: 'Heading 1', basedOn: 'Normal', next: 'Normal', quickFormat: true,
        run: { font: HEAD, size: 30, bold: true, color: NAVY },
        paragraph: { spacing: { before: 360, after: 180 }, keepNext: true, outlineLevel: 0,
          border: { bottom: { style: BorderStyle.SINGLE, size: 6, color: RULE, space: 4 } } } },
      { id: 'Heading2', name: 'Heading 2', basedOn: 'Normal', next: 'Normal', quickFormat: true,
        run: { font: HEAD, size: 25, bold: true, color: NAVY },
        paragraph: { spacing: { before: 260, after: 120 }, keepNext: true, outlineLevel: 1 } },
      { id: 'TOC1', name: 'toc 1', basedOn: 'Normal', next: 'Normal',
        run: { font: HEAD, size: 23, bold: true }, paragraph: { spacing: { before: 120, after: 40 } } },
      { id: 'TOC2', name: 'toc 2', basedOn: 'Normal', next: 'Normal',
        run: { font: HEAD, size: 22 }, paragraph: { spacing: { after: 30 }, indent: { left: 400 } } },
    ],
  },
  numbering: { config: [
    ...['obj', 'refs'].map((ref) => ({ reference: ref, levels: [{ level: 0, format: LevelFormat.DECIMAL,
      text: ref === 'refs' ? '%1.' : '%1.', alignment: AlignmentType.LEFT,
      style: { paragraph: { indent: { left: 567, hanging: 425 } } } }] })),
    { reference: 'dash', levels: [{ level: 0, format: LevelFormat.BULLET, text: '–', alignment: AlignmentType.LEFT,
      style: { paragraph: { indent: { left: 567, hanging: 283 } } } }] },
  ] },
  features: { updateFields: true },
  sections: [{
    properties: {
      titlePage: true,
      page: { size: { width: PAGE_W, height: PAGE_H }, margin: { top: M_TOP, bottom: M_BOTTOM, left: M_LEFT, right: M_RIGHT } },
    },
    headers: {
      first: new Header({ children: [new Paragraph({ children: [] })] }),
      default: new Header({ children: [new Paragraph({ alignment: AlignmentType.RIGHT,
        border: { bottom: { style: BorderStyle.SINGLE, size: 4, color: 'BFBFBF', space: 4 } },
        children: [new TextRun({ text: 'Gem Runner · Release Sprint Report', font: HEAD, size: 17, color: GREY })] })] }),
    },
    footers: {
      first: new Footer({ children: [new Paragraph({ children: [] })] }),
      default: new Footer({ children: [new Paragraph({ alignment: AlignmentType.CENTER,
        children: [new TextRun({ font: HEAD, size: 18, color: GREY, children: [PageNumber.CURRENT] })] })] }),
    },
    children: c,
  }],
});

Packer.toBuffer(doc).then((buf) => {
  const f = path.join(OUT, 'Gem_Runner_Report.docx');
  fs.writeFileSync(f, buf);
  console.log('written', f);
});

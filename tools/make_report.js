// Builds report/Gem_Runner_Report.docx.
// Screenshots: put PNG/JPG files into report/screens/ with the names from SHOTS below
// (menu.png, level1.png ...) and run again; missing ones show a grey placeholder.
// Run: node tools/make_report.js   (needs the npm package "docx")
const fs = require('fs');
const path = require('path');
const {
  Document, Packer, Paragraph, TextRun, ImageRun, Table, TableRow, TableCell, WidthType,
  ShadingType, AlignmentType, HeadingLevel, LevelFormat, BorderStyle, PageBreak,
  Header, Footer, PageNumber, TableOfContents, ExternalHyperlink,
} = require('docx');

const ROOT = path.join(__dirname, '..');
const OUT = path.join(ROOT, 'report');
const SCREENS = path.join(OUT, 'screens');
fs.mkdirSync(SCREENS, { recursive: true });

const FONT = 'Arial';
const ORANGE = 'E8590C';
const DARK = '1F2A37';
const GREY = '6B7280';
const PAGE_W = 11906, MARGIN = 1134;            // A4, 2 cm margins
const TEXT_W = PAGE_W - 2 * MARGIN;             // 9638 DXA

// ---------- small helpers ----------
const run = (t, o = {}) => new TextRun({ text: t, font: FONT, ...o });
const p = (t, o = {}) => new Paragraph({ spacing: { before: 120, after: 120, line: 300 }, ...o,
  children: Array.isArray(t) ? t : [run(t)] });
const h1 = (t) => new Paragraph({ heading: HeadingLevel.HEADING_1, children: [run(t)] });
const h2 = (t) => new Paragraph({ heading: HeadingLevel.HEADING_2, children: [run(t)] });
const bullet = (t) => new Paragraph({ numbering: { reference: 'bullets', level: 0 }, spacing: { after: 60, line: 280 },
  children: Array.isArray(t) ? t : [run(t)] });
const code = (t) => run(t, { font: 'Consolas', size: 20, color: DARK });
const bold = (t) => run(t, { bold: true });

const border = { style: BorderStyle.SINGLE, size: 4, color: 'D1D5DB' };
const borders = { top: border, bottom: border, left: border, right: border };

function table(widths, rows, headerFill = DARK) {
  const total = widths.reduce((a, b) => a + b, 0);
  return new Table({
    width: { size: total, type: WidthType.DXA },
    columnWidths: widths,
    rows: rows.map((cells, r) => new TableRow({
      tableHeader: r === 0,
      children: cells.map((c, i) => new TableCell({
        width: { size: widths[i], type: WidthType.DXA },
        borders,
        shading: r === 0 ? { fill: headerFill, type: ShadingType.CLEAR, color: 'auto' }
          : (r % 2 === 0 ? { fill: 'F3F4F6', type: ShadingType.CLEAR, color: 'auto' } : undefined),
        margins: { top: 70, bottom: 70, left: 110, right: 110 },
        children: [new Paragraph({ spacing: { after: 0, line: 260 },
          children: [run(String(c), r === 0 ? { bold: true, color: 'FFFFFF', size: 20 } : { size: 20 })] })],
      })),
    })),
  });
}

function imageSize(file) {
  const b = fs.readFileSync(file);
  if (b[0] === 0x89) return { w: b.readUInt32BE(16), h: b.readUInt32BE(20), type: 'png', data: b };
  let i = 2;                                       // JPEG: find SOF marker
  while (i < b.length) {
    const m = b[i + 1], len = b.readUInt16BE(i + 2);
    if (m >= 0xC0 && m <= 0xC3) return { h: b.readUInt16BE(i + 5), w: b.readUInt16BE(i + 7), type: 'jpg', data: b };
    i += 2 + len;
  }
  throw new Error('unknown image ' + file);
}

function picture(file, maxW, caption) {
  const im = imageSize(file);
  const w = Math.min(maxW, im.w), h = Math.round(w * im.h / im.w);
  const out = [new Paragraph({ alignment: AlignmentType.CENTER, spacing: { before: 120, after: 60 },
    children: [new ImageRun({ type: im.type, data: im.data, transformation: { width: w, height: h },
      altText: { title: caption, description: caption, name: caption } })] })];
  if (caption) out.push(new Paragraph({ alignment: AlignmentType.CENTER, spacing: { after: 200 },
    children: [run(caption, { italics: true, size: 18, color: GREY })] }));
  return out;
}

// screenshot from report/screens or a grey placeholder box
function shot(name, caption, maxW = 560) {
  for (const ext of ['.png', '.jpg', '.jpeg']) {
    const f = path.join(SCREENS, name + ext);
    if (fs.existsSync(f)) return picture(f, maxW, caption);
  }
  const ph = new Table({
    width: { size: 7200, type: WidthType.DXA }, columnWidths: [7200], alignment: AlignmentType.CENTER,
    rows: [new TableRow({ height: { value: 2600, rule: 'atLeast' }, children: [new TableCell({
      width: { size: 7200, type: WidthType.DXA }, borders, verticalAlign: 'center',
      shading: { fill: 'E5E7EB', type: ShadingType.CLEAR, color: 'auto' },
      children: [new Paragraph({ alignment: AlignmentType.CENTER, children: [
        run('Screenshot: ' + caption, { color: GREY, size: 20 })] }),
        new Paragraph({ alignment: AlignmentType.CENTER, children: [
        run('(file report/screens/' + name + '.png)', { color: GREY, size: 16 })] })],
    })] })],
  });
  return [new Paragraph({ spacing: { before: 120 }, children: [] }), ph,
    new Paragraph({ alignment: AlignmentType.CENTER, spacing: { before: 60, after: 200 },
      children: [run(caption, { italics: true, size: 18, color: GREY })] })];
}

const link = (url) => new ExternalHyperlink({ link: url, children: [run(url, { color: '1D4ED8', underline: {} })] });

// ---------- content ----------
const REPO = 'https://github.com/zhdkss/MobilePlatformer';
const POLICY = 'https://zhdkss.github.io/MobilePlatformer/privacy-policy.html';

const children = [];

// Title page
children.push(...picture(path.join(ROOT, 'store', 'icon_512.png'), 150, ''));
children.push(new Paragraph({ alignment: AlignmentType.CENTER, spacing: { before: 200, after: 120 },
  children: [run('GEM RUNNER', { bold: true, size: 64, color: ORANGE })] }));
children.push(new Paragraph({ alignment: AlignmentType.CENTER, spacing: { after: 480 },
  children: [run('A pixel-art mobile platformer for Android', { size: 28, color: DARK })] }));
children.push(new Paragraph({ alignment: AlignmentType.CENTER, spacing: { after: 80 },
  children: [run('Project report · Assignment 14–15: Release Sprint', { bold: true, size: 26 })] }));
for (const line of ['Game Development Fundamentals', 'Narxoz University', 'Author: Abris Dias', 'December 2026']) {
  children.push(new Paragraph({ alignment: AlignmentType.CENTER, spacing: { after: 60 }, children: [run(line, { size: 24, color: GREY })] }));
}
children.push(...picture(path.join(ROOT, 'store', 'feature_graphic_1024x500.png'), 520, ''));
children.push(new Paragraph({ alignment: AlignmentType.CENTER, children: [run('Repository: ', { size: 20 }), link(REPO)] }));
children.push(new Paragraph({ children: [new PageBreak()] }));

// Contents
children.push(new Paragraph({ spacing: { after: 200 }, children: [run('Contents', { bold: true, size: 32, color: DARK })] }));
children.push(new TableOfContents('Contents', { hyperlink: true, headingStyleRange: '1-2' }));
children.push(p([run('If the list is empty, right-click it in Word and choose "Update Field".', { italics: true, size: 18, color: GREY })]));
children.push(new Paragraph({ children: [new PageBreak()] }));

// 1. Overview
children.push(h1('1. Game overview'));
children.push(p('Gem Runner is a 2D side-scrolling platformer for phones. The player runs, jumps and shoots through three hand-made levels, collects gems to open each exit and finishes the game by defeating a fire-throwing boss. The game is played in landscape with on-screen controls and is fully translated into Kazakh, Russian and English.'));
children.push(table([2600, 7038], [
  ['Item', 'Value'],
  ['Genre', '2D platformer (side-scrolling, pixel art)'],
  ['Platform', 'Android (App Bundle and APK), landscape, 1920 × 1080 reference resolution'],
  ['Engine', 'Unity 6.6 (6000.6.0f1), 2D URP, Input System 1.20, IL2CPP, ARM64'],
  ['Core loop', 'Run → jump → collect gems → avoid or shoot enemies → reach the exit'],
  ['Session', '3 levels of 2–3 minutes each (time limits 120 s, 150 s, 180 s)'],
  ['Languages', 'Kazakh, Russian, English (switch in the main menu, saved on the phone)'],
  ['Monetisation', 'AdMob test ads: menu banner, interstitial between levels, optional rewarded heart'],
]));
children.push(h2('1.1 Controls'));
children.push(table([3200, 6438], [
  ['Control', 'Action'],
  ['Joystick (bottom-left)', 'Move left / right'],
  ['JUMP button (bottom-right)', 'Jump; a short press gives a low jump; landing on an enemy stomps it'],
  ['FIRE button (bottom-right)', 'Shoot a bullet (0.35 s cooldown)'],
  ['Pause button (top-right)', 'Pause menu: Resume, Restart, Menu, Watch ad: +1 heart'],
]));
children.push(p('Movement uses a stick dead zone (0.25), coyote time (0.12 s) and a jump buffer (0.15 s), so jumps on a touch screen feel forgiving.'));
children.push(...shot('menu', 'Main menu on the phone: play, levels, quit; language, privacy policy and reset on the right'));
children.push(...shot('gameplay', 'Gameplay: joystick, FIRE (ОТ) and JUMP (СЕКІР) buttons, hearts, timer and score'));

// 2. Levels
children.push(h1('2. Levels'));
children.push(p('All three levels were built directly in the Unity Tilemap with grass-edge tiles, dirt under the grass, stairs, floating platforms and terraces. Step heights and gaps follow the jump limits of the hero (about 2.8 tiles up and 5 tiles across). A level check makes sure there is no gap of one tile that the hero cannot enter.'));
children.push(table([1700, 1900, 1300, 1300, 3438], [
  ['Level', 'Theme', 'Time', 'Gems to exit', 'Highlights'],
  ['1', 'Green Hills', '120 s', '10', 'Stairs, a floating platform, a moving platform over a pit, walkers and a patroller'],
  ['2', 'Danger Zone', '150 s', '12', 'High and low routes, a 6-tile pit with a moving platform, charger, shooter, patroller, spikes'],
  ['3', 'Boss Arena', '180 s', '—', '3-tier arena; flying boss (figure-8 path) with 12 HP; phase 2: faster, spread and ring attacks'],
]));
children.push(...shot('level1', 'Level 1 — Green Hills: gem arc over a pit, a floating platform and a patroller'));
children.push(...shot('stairs', 'Level 1 — stairs to a terrace with a walker'));
children.push(...shot('level2', 'Level 2 — Danger Zone'));
children.push(...shot('boss', 'Level 3 — boss fight'));

// 3. Enemies
children.push(h1('3. Enemies and items'));
children.push(p('Every enemy shows its attack before it lands: a wind-up with a red flash and a warning sound, then a cooldown. No enemy attacks while it is off-screen. Enemies see the player with distance, angle and a raycast against the ground layer, so walls block their view.'));
children.push(table([1900, 4138, 3600], [
  ['Enemy', 'Behaviour (states)', 'How to beat it'],
  ['Walker', 'Walks back and forth and turns at walls and ledges', 'Jump on it or shoot it'],
  ['Patroller', 'Patrol → Chase → Wind-up → Lunge → Cooldown', 'Keep distance during the wind-up'],
  ['Shooter', 'Watch → Aim (red aim line) → Shoot → Cooldown', 'Hide behind a block while it aims'],
  ['Charger', 'Idle → Wind-up (shakes) → Charge → Recover (stunned)', 'Dodge the charge, hit it while stunned'],
  ['Boss', 'Moves in the arena, red flash, fireball at the player; below 50 % HP shoots twice as often', 'Use the cover blocks, shoot between fireballs'],
]));
children.push(p('Items: gems (+10 score, needed to open the exit) and hearts (+1 HP). The hero has 3 HP and blinks for 1.5 s after a hit.'));

// 4. Architecture
children.push(h1('4. Technical architecture'));
children.push(p('The code is split by system. Balance numbers live in ScriptableObject assets, so the game can be tuned in the Inspector without touching code. Global systems (audio, effects, ads) are single objects that survive scene loads.'));
children.push(table([2500, 3700, 3438], [
  ['System', 'Main scripts', 'What it does'],
  ['Player', 'PlayerController, PlayerHealth, PlayerShooter', 'Movement, jump feel, health, shooting with cooldown'],
  ['Enemies', 'EnemyBase, Patroller/Shooter/ChargerEnemy, Enemy, Boss', 'State machines, sight checks, wall and cliff checks'],
  ['Data', 'PlayerStats, EnemyStats, BossStats, ItemStats, LevelData', 'All balance numbers as assets'],
  ['Levels', 'LevelManager, LevelExit, SceneLoader, MovingPlatform', 'Gem goal, timer, win, next level'],
  ['Saves', 'SaveData, SaveSystem', 'JSON save (version 3): levels, best score, volume, language'],
  ['Audio', 'AudioManager, AudioConfig', '10 sound events, 2 music tracks with crossfade, mixer'],
  ['Juice', 'JuiceManager, JuiceConfig', 'Particles, screen shake, hit stop, hit-flash shader'],
  ['Languages', 'Loc, LocalizationBoot, LocalizedText, LocalizedSprite', 'kk / ru / en table, auto-translated labels and button images'],
  ['Pooling', 'Pool, PooledObject', 'Reuses bullets and fireballs (no allocations per shot)'],
  ['Ads', 'AdManager, RewardedHeartButton', 'Banner, interstitial and rewarded ads with test IDs'],
  ['Release tools', 'ReleaseAndroidMenu, ReleaseSetupMenu', 'Android settings, pooling toggle for the Profiler'],
]));
children.push(p([run('The project has 46 C# scripts (about 3,400 lines). Saves are written as JSON with '), code('JsonUtility'),
  run(' to '), code('Application.persistentDataPath/save.json'), run(' after a level, when settings change and when the app is paused.')]));

// 5. Release sprint
children.push(h1('5. Release sprint (Assignment 14–15)'));
children.push(h2('5.1 Part A — Ads and privacy'));
children.push(bullet([bold('Google AdMob SDK 11.7.0 '), run('with Google TEST ad unit IDs only. No real ad IDs are in the project.')]));
children.push(bullet([bold('Banner: '), run('shown only in the main menu, at the bottom; the menu layout keeps that strip free.')]));
children.push(bullet([bold('Interstitial: '), run('only when a level ends, at most once every 180 seconds.')]));
children.push(bullet([bold('Rewarded: '), run('"Watch ad: +1 heart" in the pause menu. The heart is given only in the reward callback, after the video is finished.')]));
children.push(bullet([bold('Privacy policy: '), run('a public page in English, Russian and Kazakh, opened from the main menu: '), link(POLICY)]));
children.push(...shot('ads', 'Google test banner at the bottom of the main menu, on the phone'));

children.push(h2('5.2 Part B — Build and performance'));
children.push(bullet([bold('Build: '), run('signed Android App Bundle (.aab) and APK; IL2CPP, ARM64, minimum Android 8.0 (API 26), package com.diasabris.gemrunner, version 1.0.0.')]));
children.push(bullet([bold('Keystore: '), run('stored outside the project folder; *.keystore, *.jks and signing files are in .gitignore, so it never reaches the public repository.')]));
children.push(bullet([bold('Object pooling: '), run('UnityEngine.Pool.ObjectPool for player bullets, enemy fireballs and boss fireballs. Particles are reused with Emit, and dead enemies are only deactivated.')]));
children.push(bullet([bold('Profiler: '), run('the marker GemRunner.Fire measures one shot. Pooling can be turned off from a menu to capture the "before" result.')]));
children.push(table([3200, 3219, 3219], [
  ['Measurement', 'Without pooling', 'With pooling'],
  ['GC Alloc per shot (GemRunner.Fire)', '______ B', '0 B'],
]));
children.push(new Paragraph({ spacing: { after: 120 }, children: [] }));
children.push(table([3200, 3219, 3219], [
  ['Phone', 'Model', 'Average FPS'],
  ['Phone 1 (mine)', 'vivo V2237 (Android 15)', '54–58 (in-game FPS counter)'],
  ['Phone 2', 'Samsung Galaxy S24 FE, SM-S721B (Android 17)', '60 (in-game FPS counter)'],
]));
children.push(...shot('profiler_before', 'Profiler before pooling: GC Alloc on every shot'));
children.push(...shot('profiler_after', 'Profiler after pooling: 0 B per shot'));

children.push(h2('5.3 Part C — Store page and three languages'));
children.push(table([2600, 7038], [
  ['Store item', 'Value'],
  ['Name (10 / 30)', 'Gem Runner'],
  ['Short description (75 / 80)', 'Run, jump and shoot through 3 pixel levels. Collect gems and beat the boss!'],
  ['Full description', 'In English, Russian and Kazakh (store/listing_*.txt)'],
  ['Icon', '512 × 512 PNG'],
  ['Feature graphic', '1024 × 500 PNG'],
  ['Screenshots', '4+ phone screenshots in the store page draft (store/store_page_draft.pdf)'],
]));
children.push(p('The whole interface is translated: menus, pause menu, HUD messages, the confirm dialog, the rewarded button and even the JUMP and FIRE buttons, whose words are drawn in the images (separate images per language). The Press Start 2P font contains every Kazakh letter (ә ғ қ ң ө ұ ү һ і). The first language comes from the phone settings, then the player’s choice is saved.'));
children.push(...shot('languages', 'The main menu in Kazakh, Russian and English (phone screenshots)'));

// 6. Testing
children.push(h1('6. Testing and bug fixes'));
children.push(p('The game was tested in the Unity editor and on a real phone over USB. Problems found during testing and how they were fixed:'));
children.push(table([2900, 3400, 3338], [
  ['Problem', 'Cause', 'Fix'],
  ['Bullets flew through walls', 'Bullets are triggers and only checked enemies', 'Bullets and fireballs disappear on the Ground layer'],
  ['Hero did not fit into one-tile gaps', 'Collider 1.33 × 1.33 on a 1-unit grid', 'Collider 0.85 × 1.2; tile check for one-tile gaps'],
  ['Enemies walked through walls', 'Movement by transform; walkers moved by a fixed animation', 'Wall and cliff raycasts (CanStep) for every walking enemy'],
  ['Long wait before the next level', '0.8 s delay plus a 2 s editor ad mock', 'Delay 0.3 s, mock 1 s'],
  ['APK closed at start on Android', 'AdMob app ID was empty in the manifest', 'Test app ID saved in the AdMob settings asset'],
  ['Buttons did not react on Android', 'Old StandaloneInputModule with the new Input System only', 'InputSystemUIInputModule in all 5 scenes'],
  ['Banner covered the LEVELS button', 'Menu buttons were in the bottom strip', 'Menu moved up, language and policy buttons in a side column'],
]));

// 7. AI
children.push(h1('7. Use of AI and decisions'));
children.push(p('An AI coding agent (Claude Code) wrote most of the scripts on request. Every request, every mistake of the agent and every change I made myself is written in DECISIONS.md in the repository. Examples of my decisions:'));
children.push(bullet('I rejected an editor script that generated level content and asked for levels built directly in the Tilemap.'));
children.push(bullet('I found the bullet, wall, gap, input and banner bugs while playing and reported them with screenshots.'));
children.push(bullet('I kept test ad IDs only, kept the keystore outside the repository and typed the keystore password myself.'));
children.push(bullet('Earlier weeks: I changed enemy vision range, the shooter sprite and player speed after playtests, and added missing .meta files.'));

// 8. Results
children.push(h1('8. Results and what is next'));
children.push(p('The release build was installed and tested on an Android phone over USB, all three parts of the release sprint are implemented, and the repository has 46+ commits over six weeks. Next steps after the course:'));
children.push(bullet('Replace the test ad IDs with real ones only after the store account is approved.'));
children.push(bullet('Add more levels and new enemy types.'));
children.push(bullet('Upload the App Bundle to Google Play internal testing.'));

// 9. Credits
children.push(h1('9. Credits and licenses'));
children.push(table([3600, 3438, 2600], [
  ['Asset', 'Author / source', 'License'],
  ['Tiles, characters, items, backgrounds', 'Kenney "Pixel Platformer"', 'CC0 1.0'],
  ['Font Press Start 2P', 'CodeMan38 (Google Fonts)', 'SIL OFL 1.1'],
  ['Sound effects and music', 'Generated for this project', 'Own work'],
  ['Joystick and button images', 'Drawn for this project', 'Own work'],
  ['Google Mobile Ads Unity plugin', 'Google', 'Apache 2.0'],
]));
children.push(new Paragraph({ spacing: { before: 200 }, children: [run('Repository: '), link(REPO)] }));
children.push(new Paragraph({ children: [run('Privacy policy: '), link(POLICY)] }));

// ---------- document ----------
const doc = new Document({
  creator: 'Abris Dias',
  title: 'Gem Runner — Project Report',
  styles: {
    default: { document: { run: { font: FONT, size: 22 } } },
    paragraphStyles: [
      { id: 'Heading1', name: 'Heading 1', basedOn: 'Normal', next: 'Normal', quickFormat: true,
        run: { font: FONT, size: 32, bold: true, color: ORANGE },
        paragraph: { spacing: { before: 360, after: 160 }, keepNext: true, outlineLevel: 0 } },
      { id: 'Heading2', name: 'Heading 2', basedOn: 'Normal', next: 'Normal', quickFormat: true,
        run: { font: FONT, size: 26, bold: true, color: DARK },
        paragraph: { spacing: { before: 240, after: 120 }, keepNext: true, outlineLevel: 1 } },
    ],
  },
  numbering: { config: [{ reference: 'bullets', levels: [{ level: 0, format: LevelFormat.BULLET, text: '•',
    alignment: AlignmentType.LEFT, style: { paragraph: { indent: { left: 540, hanging: 270 } } } }] }] },
  features: { updateFields: true },
  sections: [{
    properties: { page: { size: { width: PAGE_W, height: 16838 }, margin: { top: MARGIN, bottom: MARGIN, left: MARGIN, right: MARGIN } } },
    headers: { default: new Header({ children: [new Paragraph({ alignment: AlignmentType.RIGHT,
      children: [run('Gem Runner · Release report', { size: 16, color: GREY })] })] }) },
    footers: { default: new Footer({ children: [new Paragraph({ alignment: AlignmentType.CENTER,
      children: [new TextRun({ font: FONT, size: 16, color: GREY, children: [PageNumber.CURRENT] })] })] }) },
    children,
  }],
});

Packer.toBuffer(doc).then((buf) => {
  const f = path.join(OUT, 'Gem_Runner_Report.docx');
  fs.writeFileSync(f, buf);
  console.log('written', f);
});

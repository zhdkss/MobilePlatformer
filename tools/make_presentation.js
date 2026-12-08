// Builds report/Gem_Runner_Presentation.pptx (16:9, English).
// Uses phone screenshots from report/screens and sprites from report/art.
// Missing screenshots become grey placeholders. Run: node tools/make_presentation.js
// Needs npm packages "pptxgenjs" and the pptx skill's apply_theme.js (path in APPLY_THEME env, optional).
const fs = require('fs');
const path = require('path');
const pptxgen = require('pptxgenjs');

const ROOT = path.join(__dirname, '..');
const OUT = path.join(ROOT, 'report');
const S = (n) => path.join(OUT, 'screens', n);
const ART = (n) => path.join(OUT, 'art', n + '.png');

const THEME = {
  name: 'Gem Runner', headFontFace: 'Arial', bodyFontFace: 'Arial',
  colors: { dk1: '1F2A37', lt1: 'FFFFFF', dk2: '14202E', lt2: 'EEF6FB',
    accent1: 'E8590C', accent2: '2F9E44', accent3: '1C7ED6', accent4: 'F59F00', accent5: 'C92A2A', accent6: '868E96',
    hlink: '1C7ED6', folHlink: '7048E8' },
};

const pres = new pptxgen();
pres.layout = 'LAYOUT_16x9';                        // 10 x 5.625 in
pres.author = 'Abris Dias';
pres.title = 'Gem Runner';
pres.theme = { headFontFace: THEME.headFontFace, bodyFontFace: THEME.bodyFontFace };
const C = pres.SchemeColor;

// ---------- layouts ----------
pres.defineSlideMaster({
  title: 'DARK', background: { color: C.text2 },
  objects: [],
});
pres.defineSlideMaster({
  title: 'CONTENT', background: { color: C.background1 },
  objects: [
    { placeholder: { options: { name: 'title', type: 'title', x: 0.5, y: 0.3, w: 9, h: 0.7, fontSize: 30, bold: true,
      color: C.text1, valign: 'middle', margin: 0 }, text: '' } },
  ],
  slideNumber: { x: 9.2, y: 5.2, w: 0.5, h: 0.3, fontSize: 10, color: C.accent6, align: 'right' },
});

// ---------- helpers ----------
function exists(name) {
  for (const ext of ['.jpg', '.png', '.jpeg']) if (fs.existsSync(S(name + ext))) return S(name + ext);
  return null;
}
// screenshot (1280x576 phone shots keep their ratio) or a placeholder box
function shot(slide, name, x, y, w, h, label) {
  const f = exists(name);
  if (f) {
    slide.addImage({ path: f, x, y, w, h, objectName: 'shot_' + name, altText: label,
      rounding: false });
    slide.addShape(pres.shapes.RECTANGLE, { x, y, w, h, fill: { type: 'none' }, line: { color: C.text1, width: 1.5 },
      objectName: 'frame_' + name });
  } else {
    slide.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y, w, h, rectRadius: 0.08, fill: { color: C.background2 },
      line: { color: C.accent6, width: 1, dashType: 'dash' }, objectName: 'ph_' + name });
    slide.addText('Screenshot: ' + label, { x, y, w, h, isTextBox: true, align: 'center', valign: 'middle', fontSize: 12,
      color: C.accent6, objectName: 'phtext_' + name });
  }
}
function sprite(slide, name, x, y, size) {
  slide.addImage({ path: ART(name), x, y, w: size, h: size, objectName: 'sprite_' + name, altText: name });
}
function card(slide, x, y, w, h, fill = C.background2) {
  slide.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y, w, h, rectRadius: 0.1, fill: { color: fill }, line: { type: 'none' } });
}
function text(slide, t, o) { slide.addText(t, { isTextBox: true, margin: 0, color: C.text1, fontSize: 14, ...o }); }
function content(title, section) {
  const s = pres.addSlide({ masterName: 'CONTENT', sectionTitle: section });
  s.addText(title, { placeholder: 'title' });
  return s;
}

// ---------- 1. Title ----------
pres.addSection({ title: 'Intro' });
let s = pres.addSlide({ masterName: 'DARK', sectionTitle: 'Intro' });
s.addImage({ path: path.join(ROOT, 'store', 'feature_graphic_1024x500.png'), x: 4.9, y: 0.9, w: 4.6, h: 4.6 * 500 / 1024,
  objectName: 'feature', altText: 'Gem Runner feature graphic' });
text(s, 'GEM RUNNER', { x: 0.5, y: 1.2, w: 4.3, h: 0.9, fontSize: 40, bold: true, color: C.accent1 });
text(s, 'A pixel-art mobile platformer for Android', { x: 0.5, y: 2.1, w: 4.3, h: 0.6, fontSize: 18, color: C.background1 });
text(s, 'Assignment 14–15: Release Sprint', { x: 0.5, y: 3.1, w: 4.3, h: 0.4, fontSize: 14, bold: true, color: C.accent4 });
text(s, 'Abris Dias · Game Development Fundamentals · Narxoz University · December 2026',
  { x: 0.5, y: 3.5, w: 4.3, h: 0.7, fontSize: 12, color: C.background2 });
sprite(s, 'hero', 0.5, 4.4, 0.75); sprite(s, 'gem', 1.35, 4.55, 0.5); sprite(s, 'heart', 1.95, 4.55, 0.5);
s.addNotes('Hello. My project is Gem Runner, a 2D pixel-art platformer for Android made in Unity 6. Today I show the game and the release sprint: ads, build and performance, store page and three languages.');

// ---------- 2. The game in numbers ----------
pres.addSection({ title: 'The game' });
s = content('Collect gems, beat the boss', 'The game');
const stats = [['3', 'hand-made levels'], ['5', 'enemy types incl. boss'], ['3', 'languages: kk · ru · en'], ['51', 'C# scripts']];
stats.forEach(([n, l], i) => {
  const x = 0.5 + i * 2.3;
  card(s, x, 1.3, 2.05, 1.6);
  text(s, n, { x, y: 1.4, w: 2.05, h: 0.9, fontSize: 48, bold: true, color: C.accent1, align: 'center' });
  text(s, l, { x: x + 0.1, y: 2.3, w: 1.85, h: 0.5, fontSize: 13, align: 'center', color: C.text1 });
});
text(s, [
  { text: 'Core loop: ', options: { bold: true } },
  { text: 'run → jump → collect gems → avoid or shoot enemies → reach the exit. Each level needs a number of gems to open the exit; the last level is a boss fight.' },
], { x: 0.5, y: 3.3, w: 9, h: 0.8, fontSize: 15 });
text(s, [
  { text: 'Tech: ', options: { bold: true } },
  { text: 'Unity 6.6, 2D URP, Input System, ScriptableObjects, JSON saves, AdMob, IL2CPP · ARM64.' },
], { x: 0.5, y: 4.15, w: 9, h: 0.5, fontSize: 15 });
s.addNotes('In numbers: three levels, four normal enemy types plus a boss, three languages and fifty-one scripts. The core loop is simple: run, jump, collect gems, deal with enemies and reach the exit.');

// ---------- 3. Gameplay ----------
s = content('Touch controls made for a phone', 'The game');
shot(s, 'gameplay', 0.5, 1.2, 5.6, 5.6 * 576 / 1280, 'gameplay on the phone');
const ctrl = [['Joystick', 'move left and right, with a dead zone'], ['JUMP', 'short press = low jump; stomp enemies'],
  ['FIRE', 'shoot, 0.35 s cooldown'], ['Pause', 'resume, restart, menu, +1 heart for an ad']];
ctrl.forEach(([k, v], i) => {
  const y = 1.2 + i * 0.82;
  s.addShape(pres.shapes.OVAL, { x: 6.45, y: y + 0.05, w: 0.42, h: 0.42, fill: { color: C.accent1 }, line: { type: 'none' } });
  text(s, String(i + 1), { x: 6.45, y: y + 0.05, w: 0.42, h: 0.42, fontSize: 13, bold: true, color: C.background1, align: 'center', valign: 'middle' });
  text(s, k, { x: 7.0, y, w: 2.6, h: 0.3, fontSize: 15, bold: true });
  text(s, v, { x: 7.0, y: y + 0.3, w: 2.6, h: 0.45, fontSize: 12, color: C.accent6 });
});
text(s, 'Coyote time 0.12 s and a jump buffer 0.15 s make jumps forgiving on glass.', { x: 0.5, y: 4.0, w: 5.6, h: 0.6, fontSize: 13, italic: true, color: C.accent6 });
s.addNotes('The game uses on-screen controls: a joystick on the left, fire and jump on the right. Coyote time and a jump buffer make jumping feel fair on a touch screen.');

// ---------- 4. Levels ----------
s = content('Three levels built in the Tilemap', 'The game');
const lv = [['level1', '1 · Green Hills', '10 gems · 120 s', 'Gem arcs over pits, stairs, moving platform, walkers and a patroller'],
  ['level2', '2 · Danger Zone', '12 gems · 150 s', 'High and low routes, 6-tile pit with a moving platform, charger, shooter'],
  ['boss', '3 · Boss Arena', 'Boss · 180 s', '3-tier arena; flying boss, 12 HP; phase 2 adds spread and ring attacks']];
lv.forEach(([img, t, m, d], i) => {
  const x = 0.5 + i * 3.08;
  shot(s, img, x, 1.2, 2.85, 2.85 * 576 / 1280, 'level ' + (i + 1));
  text(s, t, { x, y: 2.6, w: 2.85, h: 0.35, fontSize: 15, bold: true });
  text(s, m, { x, y: 2.95, w: 2.85, h: 0.3, fontSize: 12, bold: true, color: C.accent1 });
  text(s, d, { x, y: 3.3, w: 2.85, h: 0.9, fontSize: 12, color: C.text1 });
});
text(s, 'Step heights and gaps follow the hero’s jump: about 2.8 tiles up and 5 tiles across. A tile check finds any one-tile gap.',
  { x: 0.5, y: 4.4, w: 9, h: 0.5, fontSize: 12, italic: true, color: C.accent6 });
s.addNotes('All levels were built directly in the Tilemap. I used the jump limits of the hero to place every step and every gap.');

// ---------- 5. Enemies ----------
s = content('Every attack is telegraphed', 'The game');
const en = [['walker', 'Walker', 'Walks and turns at walls and ledges'], ['patroller', 'Patroller', 'Patrol → Chase → Wind-up → Lunge'],
  ['shooter', 'Shooter', 'Aims with a red line, then shoots'], ['charger', 'Charger', 'Shakes, charges, then is stunned'],
  ['boss', 'Boss', 'Fireballs; faster second phase']];
en.forEach(([img, n, d], i) => {
  const x = 0.5 + i * 1.84;
  card(s, x, 1.25, 1.66, 2.85);
  sprite(s, img, x + 0.38, 1.4, 0.9);
  text(s, n, { x: x + 0.1, y: 2.45, w: 1.46, h: 0.35, fontSize: 15, bold: true, align: 'center' });
  text(s, d, { x: x + 0.12, y: 2.85, w: 1.42, h: 1.1, fontSize: 12, align: 'center', color: C.text1 });
});
text(s, 'Wind-up with a red flash and a sound before each attack, a cooldown after it, and no attacks from off-screen.',
  { x: 0.5, y: 4.35, w: 9, h: 0.5, fontSize: 13, color: C.text1 });
s.addNotes('There are four enemy types and a boss. Each one shows its attack before it happens, so the player can react.');

// ---------- 6. Architecture ----------
s = content('One system, one place in the code', 'The game');
const sys = [['Player', 'Controller, Health, Shooter'], ['Enemies', 'EnemyBase + state machines'], ['Data', 'ScriptableObject stats'],
  ['Saves', 'JSON, version 3'], ['Audio', '10 sounds, 2 music tracks'], ['Juice', 'particles, shake, hit flash'],
  ['Languages', 'Loc table kk · ru · en'], ['Ads + Pool', 'AdManager, ObjectPool']];
sys.forEach(([n, d], i) => {
  const x = 0.5 + (i % 4) * 2.3, y = 1.25 + Math.floor(i / 4) * 1.55;
  card(s, x, y, 2.1, 1.35);
  text(s, n, { x: x + 0.18, y: y + 0.2, w: 1.8, h: 0.4, fontSize: 16, bold: true, color: C.accent1 });
  text(s, d, { x: x + 0.18, y: y + 0.65, w: 1.8, h: 0.55, fontSize: 12 });
});
text(s, 'Balance numbers live in assets, so the game is tuned in the Inspector. Audio, effects and ads are single objects that survive scene loads.',
  { x: 0.5, y: 4.4, w: 9, h: 0.5, fontSize: 12, italic: true, color: C.accent6 });
s.addNotes('The code is split by system. Numbers are in ScriptableObjects, and global systems like audio, effects and ads are single objects.');

// ---------- 7. Part A ----------
pres.addSection({ title: 'Release sprint' });
s = content('Part A — ads that respect the player', 'Release sprint');
shot(s, 'ads', 0.5, 1.2, 5.2, 5.2 * 576 / 1280, 'test banner in the menu');
const ads = [['Banner', 'main menu only; the menu keeps the bottom strip free'], ['Interstitial', 'only between levels, max once per 3 minutes'],
  ['Rewarded', '+1 heart, given only in the reward callback']];
ads.forEach(([k, v], i) => {
  const y = 1.2 + i * 0.85;
  text(s, k, { x: 6.0, y, w: 3.5, h: 0.32, fontSize: 15, bold: true, color: C.accent1 });
  text(s, v, { x: 6.0, y: y + 0.32, w: 3.5, h: 0.5, fontSize: 12 });
});
text(s, [{ text: 'Google TEST ad IDs only. ', options: { bold: true } },
  { text: 'Privacy policy in en / ru / kk on GitHub Pages, opened from the menu.' }], { x: 6.0, y: 3.85, w: 3.5, h: 0.8, fontSize: 12 });
text(s, 'zhdkss.github.io/MobilePlatformer/privacy-policy.html', { x: 0.5, y: 3.65, w: 5.2, h: 0.3, fontSize: 11, color: C.accent3,
  hyperlink: { url: 'https://zhdkss.github.io/MobilePlatformer/privacy-policy.html' } });
s.addNotes('Ads use only Google test IDs. The banner is only in the menu, interstitials only between levels and not more than every three minutes, and the rewarded heart is given in the reward callback.');

// ---------- 8. Part B ----------
s = content('Part B — a signed build that runs smoothly', 'Release sprint');
const perf = [['54–60', 'FPS on vivo V2237 and Galaxy S24 FE'], ['0 B', 'GC Alloc per shot with pooling'], ['ARM64', 'IL2CPP · Android 8.0+']];
perf.forEach(([n, l], i) => {
  const x = 0.5 + i * 3.08;
  card(s, x, 1.25, 2.85, 1.5);
  text(s, n, { x, y: 1.35, w: 2.85, h: 0.85, fontSize: 40, bold: true, color: C.accent2, align: 'center' });
  text(s, l, { x, y: 2.2, w: 2.85, h: 0.4, fontSize: 13, align: 'center' });
});
const bl = [
  'Signed App Bundle (.aab) and APK, package com.diasabris.gemrunner, version 1.0.0',
  'Keystore kept outside the project; *.keystore and *.jks are in .gitignore',
  'ObjectPool for bullets and fireballs; particles reused with Emit; dead enemies only deactivated',
  'Profiler marker GemRunner.Fire: 128 B per shot with pooling off, 0 B with pooling on',
];
s.addText(bl.map((t, i) => ({ text: t, options: { bullet: true, breakLine: i < bl.length - 1 } })),
  { x: 0.5, y: 3.05, w: 9, h: 1.7, fontSize: 14, color: C.text1, paraSpaceAfter: 6, isTextBox: true, margin: 0 });
s.addNotes('The build is a signed App Bundle with IL2CPP and ARM64. The keystore is not in the repository. Pooling removes allocations when shooting, and the game runs at about 55 FPS on my phone.');

// ---------- 9. Part C ----------
s = content('Part C — store page and three languages', 'Release sprint');
shot(s, 'languages', 0.5, 1.2, 9, 9 * 288 / 1960, 'menu in kk, ru, en');
s.addImage({ path: path.join(ROOT, 'store', 'icon_512.png'), x: 0.5, y: 2.75, w: 1.3, h: 1.3, objectName: 'icon', altText: 'Game icon' });
text(s, [{ text: 'Gem Runner', options: { bold: true, fontSize: 16 } },
  { text: '  ·  10 / 30 characters', options: { color: C.accent6, fontSize: 12 } }], { x: 2.0, y: 2.75, w: 7.5, h: 0.35 });
text(s, 'Run, jump and shoot through 3 pixel levels. Collect gems and beat the boss!', { x: 2.0, y: 3.1, w: 7.5, h: 0.35, fontSize: 13 });
text(s, 'Icon 512×512 · feature graphic 1024×500 · 6 phone screenshots · full description in en / ru / kk',
  { x: 2.0, y: 3.45, w: 7.5, h: 0.35, fontSize: 12, color: C.accent6 });
text(s, 'Every label is translated, even JUMP and FIRE, whose words are drawn in the button images. The pixel font has all Kazakh letters: ә ғ қ ң ө ұ ү һ і.',
  { x: 0.5, y: 4.25, w: 9, h: 0.6, fontSize: 13 });
s.addNotes('The whole interface is in Kazakh, Russian and English, including the jump and fire buttons. The store page draft has the name, descriptions, icon, feature graphic and phone screenshots.');

// ---------- 10. Testing ----------
pres.addSection({ title: 'Testing' });
s = content('Found on the phone, fixed in the code', 'Testing');
const rows = [
  ['Problem', 'Fix'],
  ['APK closed at start', 'AdMob test app ID saved in the settings asset'],
  ['Buttons did not react on Android', 'New InputSystemUIInputModule in all 5 scenes'],
  ['Banner covered the LEVELS button', 'Menu moved up; language and policy in a side column'],
  ['Enemies walked through walls', 'Wall and cliff raycasts for every walking enemy'],
  ['Hero did not fit one-tile gaps', 'Smaller collider and a tile gap check'],
  ['Bullets flew through walls', 'Bullets disappear on the Ground layer'],
];
s.addTable(rows.map((r, i) => r.map((c) => ({ text: c, options: i === 0
  ? { bold: true, color: C.background1, fill: { color: C.text1 } }
  : { color: C.text1, fill: { color: i % 2 ? C.background1 : C.background2 } } }))),
  { x: 0.5, y: 1.2, w: 9, colW: [3.6, 5.4], fontSize: 13, rowH: 0.42, border: { type: 'solid', pt: 0.5, color: 'D1D5DB' },
    margin: [0.04, 0.1, 0.04, 0.1], objectName: 'bugs' });
s.addNotes('I tested on a real Android phone over USB. These are the problems I found and how they were fixed. The logs from the phone showed the exact cause of the crash and of the dead buttons.');

// ---------- 11. AI ----------
s = content('AI as a tool, decisions by me', 'Testing');
sprite(s, 'hero', 0.6, 1.4, 1.4);
const ai = [
  'Claude Code wrote most scripts on request; every request and fix is logged in DECISIONS.md',
  'I rejected a generated level script and asked for levels built directly in the Tilemap',
  'I found the wall, gap, input and banner bugs by playing, and reported them with screenshots',
  'Test ad IDs only, keystore outside the repo, password typed by me',
];
s.addText(ai.map((t, i) => ({ text: t, options: { bullet: true, breakLine: i < ai.length - 1 } })),
  { x: 2.4, y: 1.3, w: 7.1, h: 2.8, fontSize: 15, color: C.text1, paraSpaceAfter: 10, isTextBox: true, margin: 0 });
s.addNotes('I used an AI agent as a tool. The decisions, the testing and the security steps were mine, and everything is written down in DECISIONS.md.');

// ---------- 12. Thanks ----------
s = pres.addSlide({ masterName: 'DARK', sectionTitle: 'Testing' });
sprite(s, 'hero', 4.4, 0.8, 1.2);
text(s, 'Thank you!', { x: 0.5, y: 2.2, w: 9, h: 0.8, fontSize: 40, bold: true, color: C.accent1, align: 'center' });
text(s, 'Questions?', { x: 0.5, y: 3.0, w: 9, h: 0.5, fontSize: 20, color: C.background1, align: 'center' });
text(s, 'github.com/zhdkss/MobilePlatformer', { x: 0.5, y: 3.9, w: 9, h: 0.4, fontSize: 14, color: C.accent4, align: 'center',
  hyperlink: { url: 'https://github.com/zhdkss/MobilePlatformer' } });
s.addNotes('Thank you for watching. The code, the build settings and the decisions log are in the repository.');

// ---------- write ----------
(async () => {
  const f = path.join(OUT, 'Gem_Runner_Presentation.pptx');
  await pres.writeFile({ fileName: f });
  if (process.env.APPLY_THEME) {
    const { applyTheme } = require(process.env.APPLY_THEME);
    await applyTheme(f, THEME);
  }
  console.log('written', f);
})();

# Draws docs/script_map.png (1920x1080): the scripts of Gem Runner grouped by system,
# with arrows for the main calls between systems. Run: python tools/make_script_map.py  (needs Pillow)
import math
import os
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.join(os.path.dirname(__file__), '..')
OUT = os.path.join(ROOT, 'docs', 'script_map.png')
K = 2                                   # draw at 2x, then scale down for smooth edges
W, H = 1920, 1080
FONTS = 'C:/Windows/Fonts/'

def font(name, size): return ImageFont.truetype(FONTS + name, size * K)
F_TITLE = font('segoeuib.ttf', 40)
F_SUB = font('segoeui.ttf', 20)
F_HEAD = font('segoeuib.ttf', 24)
F_DESC = font('segoeui.ttf', 16)
F_CODE = font('consola.ttf', 19)
F_LABEL = font('segoeuib.ttf', 15)
F_FOOT = font('segoeui.ttf', 17)

BG = (24, 28, 40)
CARD = (35, 41, 58)
TEXT = (232, 236, 244)
MUTED = (150, 160, 182)
ARROW = (205, 212, 228)
COL = {   # accent colour per kind of system
    'game': (244, 128, 52), 'data': (84, 160, 255), 'flow': (122, 206, 104),
    'ui': (190, 132, 255), 'service': (64, 200, 200),
}

# name: (x, y, w, h, kind, description, scripts, columns)
CARDS = {
    'Data':    (60, 140, 330, 280, 'data', 'ScriptableObject assets with all numbers',
                ['PlayerStats', 'EnemyStats', 'BossStats', 'ItemStats', 'LevelData'], 1),
    'Player':  (450, 140, 330, 280, 'game', 'movement, health, shooting',
                ['PlayerController', 'PlayerHealth', 'PlayerShooter'], 1),
    'Combat':  (840, 140, 300, 280, 'game', 'projectiles and damage',
                ['Bullet', 'Hazard'], 1),
    'Enemies': (1200, 140, 660, 280, 'game', 'state machines: wind-up → attack → cooldown',
                ['EnemyBase', 'PatrollerEnemy', 'ShooterEnemy', 'ChargerEnemy', 'Enemy', 'Boss'], 2),
    'Level flow': (60, 480, 420, 240, 'flow', 'gems, timer, exit, next scene',
                ['LevelManager', 'LevelExit', 'SceneLoader', 'Pickup', 'CoinCounter', 'MovingPlatform'], 2),
    'Save':    (540, 480, 300, 240, 'flow', 'save.json: levels, score, settings',
                ['SaveSystem', 'SaveData'], 1),
    'Pooling': (900, 480, 300, 240, 'flow', 'reuses bullets and fireballs',
                ['Pool', 'PooledObject'], 1),
    'UI':      (1260, 480, 600, 240, 'ui', 'menus, pause, safe area, polish',
                ['MainMenuController', 'PauseMenu', 'SafeArea', 'AppLinks', 'UIPolish',
                 'UIPolishRunner', 'ButtonPress', 'PanelFade', 'FitBehindText'], 2),
    'Audio':   (60, 780, 330, 210, 'service', 'GameAudio.Play(Sfx.X) from any script',
                ['AudioManager', 'AudioConfig'], 1),
    'Juice':   (450, 780, 330, 210, 'service', 'Juice.Burst / Shake / HitStop / Flash',
                ['JuiceManager', 'JuiceConfig'], 1),
    'Ads':     (840, 780, 360, 210, 'service', 'AdMob test ads: banner, interstitial, rewarded',
                ['AdManager', 'RewardedHeartButton'], 1),
    'Localization': (1260, 780, 600, 210, 'ui', 'kk / ru / en table, labels and button images',
                ['Loc', 'LocalizationBoot', 'LocalizedText', 'LocalizedSprite'], 2),
}

img = Image.new('RGB', (W * K, H * K), BG)
d = ImageDraw.Draw(img)
s = lambda v: int(v * K)

def card(name, x, y, w, h, kind, desc, scripts, cols):
    acc = COL[kind]
    d.rounded_rectangle([s(x), s(y), s(x + w), s(y + h)], radius=s(14), fill=CARD, outline=(52, 60, 82), width=s(2))
    d.rounded_rectangle([s(x), s(y), s(x + 8), s(y + h)], radius=s(4), fill=acc)
    d.text((s(x + 24), s(y + 14)), name, font=F_HEAD, fill=acc)
    d.text((s(x + 24), s(y + 48)), desc, font=F_DESC, fill=MUTED)
    rows = math.ceil(len(scripts) / cols)
    colw = (w - 40) / cols
    for i, sc in enumerate(scripts):
        cx = x + 24 + (i // rows) * colw
        cy = y + 82 + (i % rows) * 32
        d.ellipse([s(cx), s(cy + 8), s(cx + 7), s(cy + 15)], fill=acc)
        d.text((s(cx + 16), s(cy)), sc, font=F_CODE, fill=TEXT)

def edge(name, side, t=0.5):
    x, y, w, h = CARDS[name][:4]
    return {'l': (x, y + h * t), 'r': (x + w, y + h * t), 't': (x + w * t, y), 'b': (x + w * t, y + h)}[side]

def head(p, q):
    ang = math.atan2(q[1] - p[1], q[0] - p[0])
    L, A = 14, 0.45
    pts = [q, (q[0] - L * math.cos(ang - A), q[1] - L * math.sin(ang - A)),
           (q[0] - L * math.cos(ang + A), q[1] - L * math.sin(ang + A))]
    d.polygon([(s(a), s(b)) for a, b in pts], fill=ARROW)

def arrow(p, q, label, both=False, lt=0.5):
    gap = 6
    ang = math.atan2(q[1] - p[1], q[0] - p[0])
    p = (p[0] + gap * math.cos(ang), p[1] + gap * math.sin(ang))
    q = (q[0] - gap * math.cos(ang), q[1] - gap * math.sin(ang))
    d.line([s(p[0]), s(p[1]), s(q[0]), s(q[1])], fill=ARROW, width=s(3))
    head(p, q)
    if both: head(q, p)
    mx, my = p[0] + (q[0] - p[0]) * lt, p[1] + (q[1] - p[1]) * lt
    bb = d.textbbox((0, 0), label, font=F_LABEL)
    tw, th = (bb[2] - bb[0]) / K, (bb[3] - bb[1]) / K
    d.rounded_rectangle([s(mx - tw / 2 - 8), s(my - th / 2 - 6), s(mx + tw / 2 + 8), s(my + th / 2 + 8)],
                        radius=s(8), fill=(58, 66, 92))
    d.text((s(mx - tw / 2), s(my - th / 2 - 2)), label, font=F_LABEL, fill=TEXT)

# title
d.text((s(60), s(30)), 'Gem Runner — script map', font=F_TITLE, fill=TEXT)
d.text((s(62), s(88)), '51 C# scripts grouped by system · arrows show the main calls between systems',
       font=F_SUB, fill=MUTED)
lx = 1180
for kind, label in (('game', 'gameplay'), ('data', 'data'), ('flow', 'flow & memory'), ('ui', 'UI'), ('service', 'services')):
    d.rounded_rectangle([s(lx), s(48), s(lx + 16), s(64)], radius=s(4), fill=COL[kind])
    d.text((s(lx + 24), s(43)), label, font=F_DESC, fill=MUTED)
    lx += 24 + d.textbbox((0, 0), label, font=F_DESC)[2] / K + 26

for name, c in CARDS.items(): card(name, *c)

arrow(edge('Data', 'r', .78), edge('Player', 'l', .78), 'stats')
arrow(edge('Player', 'r', .78), edge('Combat', 'l', .78), 'shoot · damage', both=True)
arrow(edge('Combat', 'r', .78), edge('Enemies', 'l', .78), 'hit · fireballs', both=True)
arrow(edge('Combat', 'b', .5), edge('Pooling', 't', .3), 'Pool.Fire / Despawn')
arrow(edge('Data', 'b', .5), edge('Level flow', 't', .3), 'LevelData')
arrow(edge('Level flow', 'r', .5), edge('Save', 'l', .5), 'unlock')
arrow(edge('Level flow', 'b', .85), edge('Ads', 't', .2), 'interstitial between levels', lt=.55)
arrow(edge('UI', 'b', .1), edge('Ads', 't', .85), '+1 heart', lt=.5)
arrow(edge('Localization', 't', .6), edge('UI', 'b', .6), 'translates')

d.text((s(60), s(1022)), 'Editor tools: AudioSetupMenu · DataSetupMenu · EnemySpawnerMenu · JuiceSetupMenu · '
       'ReleaseAndroidMenu · ReleaseSetupMenu (pooling switch for the Profiler)', font=F_FOOT, fill=MUTED)

os.makedirs(os.path.dirname(OUT), exist_ok=True)
img.resize((W, H), Image.LANCZOS).save(OUT)
print('written', OUT)

"""Builds the Google Play store draft: icon 512x512, feature graphic 1024x500 and a PDF with the
listing in English, Russian and Kazakh. Needs Pillow:  pip install pillow
Put 4+ real screenshots (PNG/JPG) into store/screenshots/ before the final run."""
import glob, os, sys
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
A = lambda *p: os.path.join(ROOT, *p)
OUT = A('store')
PIXEL = A('Assets', 'PressStart2P-Regular.ttf')
TEXT = A('Assets', 'TextMesh Pro', 'Fonts', 'LiberationSans.ttf')

tiles = Image.open(A('Assets', 'tilemap_packed.png')).convert('RGBA')
chars = Image.open(A('Assets', 'tilemap-characters_packed.png')).convert('RGBA')
bgs = Image.open(A('Assets', 'tilemap-backgrounds_packed.png')).convert('RGBA')

def cell(sheet, cols, i, k, size=18):
    c = sheet.crop(((i % cols) * size, (i // cols) * size, (i % cols) * size + size, (i // cols) * size + size))
    return c.resize((size * k, size * k), Image.NEAREST)

def sky(w, h, panel=0):
    p = bgs.crop((panel * 48, 0, panel * 48 + 48, 72))
    k = max(w // 48 + 1, h // 72 + 1)
    p = p.resize((48 * k, 72 * k), Image.NEAREST)
    base = Image.new('RGBA', (w, h))
    for x in range(0, w, p.width):
        base.paste(p, (x, 0))
    return base

def paste(img, spr, x, y):
    img.alpha_composite(spr, (x, y))

def ground(img, k, y):
    for x in range(0, img.width, 18 * k):
        paste(img, cell(tiles, 20, 1, k), x, y)

# ---------- icon 512x512 ----------
icon = sky(512, 512, 0)
k = 6
ground(icon, k, 512 - 18 * k)
paste(icon, cell(chars, 9, 2, 7, 24), 170, 512 - 18 * k - 24 * 7 + 6)
paste(icon, cell(tiles, 20, 67, 5), 52, 250)
paste(icon, cell(tiles, 20, 67, 5), 380, 200)
icon.convert('RGB').save(A('store', 'icon_512.png'))

# ---------- feature graphic 1024x500 ----------
fg = sky(1024, 500, 3)
k = 5
ground(fg, k, 500 - 18 * k)
paste(fg, cell(chars, 9, 2, 7, 24), 720, 500 - 18 * k - 24 * 7 + 6)
paste(fg, cell(chars, 9, 15, 5, 24), 470, 500 - 18 * k - 24 * 5 + 6)
for gx, gy in ((560, 250), (610, 215), (660, 250), (860, 190)):
    paste(fg, cell(tiles, 20, 67, 3), gx, gy)
d = ImageDraw.Draw(fg)
f = ImageFont.truetype(PIXEL, 60)
for dx in (-4, 0, 4):
    for dy in (-4, 0, 4):
        d.text((50 + dx, 80 + dy), 'GEM RUNNER', font=f, fill=(43, 43, 58))
d.text((50, 80), 'GEM RUNNER', font=f, fill=(255, 255, 255))
f2 = ImageFont.truetype(PIXEL, 20)
d.text((54, 170), 'RUN. JUMP. SHOOT.', font=f2, fill=(43, 43, 58))
fg.convert('RGB').save(A('store', 'feature_graphic_1024x500.png'))

# ---------- listing texts ----------
LIST = {
 'English': dict(
  name='Gem Runner',
  short='Run, jump and shoot through 3 pixel levels. Collect gems and beat the boss!',
  full='Gem Runner is a fast pixel platformer made for your phone.\n\n'
       'Run and jump across floating platforms, ride moving platforms, dodge spikes and shoot enemies. '
       'Every level has its own gem goal: collect enough gems to open the exit. At the end of the last level a fire-throwing boss is waiting.\n\n'
       'FEATURES\n- 3 handmade levels: green hills, a danger zone and a boss fight\n- 4 enemy types: walkers, patrollers, shooters and chargers\n'
       '- Comfortable touch controls: joystick, jump and fire buttons\n- Juicy effects: particles, screen shake and hit flash\n'
       '- Progress and best score are saved on your phone\n- Fully translated: English, Russian and Kazakh\n\n'
       'The game contains ads. A rewarded video is always optional and gives you an extra heart.'),
 'Русский': dict(
  name='Gem Runner',
  short='Беги, прыгай и стреляй на 3 уровнях. Собирай камни и победи босса!',
  full='Gem Runner - быстрая пиксельная игра-платформер для телефона.\n\n'
       'Бегай и прыгай по платформам, катайся на движущихся платформах, обходи шипы и стреляй во врагов. '
       'На каждом уровне нужно собрать достаточно камней, чтобы открыть выход. В конце тебя ждёт босс, который бросает огонь.\n\n'
       'ОСОБЕННОСТИ\n- 3 уровня: зелёные холмы, опасная зона и бой с боссом\n- 4 типа врагов: ходоки, патрульные, стрелки и тараны\n'
       '- Удобное управление: джойстик, кнопки прыжка и огня\n- Эффекты: частицы, тряска экрана и вспышка при ударе\n'
       '- Прогресс и рекорд сохраняются на телефоне\n- Полный перевод: русский, казахский и английский\n\n'
       'В игре есть реклама. Видео за награду всегда по желанию и даёт дополнительное сердце.'),
 'Қазақша': dict(
  name='Gem Runner',
  short='3 деңгейде жүгір, секір, ат. Тастарды жина, бастықты жең!',
  full='Gem Runner - телефонға арналған жылдам пиксельді платформер ойыны.\n\n'
       'Платформалармен жүгіріп, секіріп, қозғалатын платформаларға мініп, тікенектерден аулақ болып, жауларды атыңыз. '
       'Әр деңгейде шығуды ашу үшін жеткілікті тас жинау керек. Соңында от шашатын бастық күтіп тұр.\n\n'
       'ЕРЕКШЕЛІКТЕР\n- 3 деңгей: жасыл төбелер, қауіпті аймақ және бастықпен ұрыс\n- 4 түрлі жау: жүргіштер, күзетшілер, атқыштар және соқтығысқыштар\n'
       '- Ыңғайлы басқару: джойстик, секіру және ату түймелері\n- Әсерлер: бөлшектер, экран дірілі және соққы жарқылы\n'
       '- Прогресс пен рекорд телефонда сақталады\n- Толық аударма: қазақша, орысша және ағылшынша\n\n'
       'Ойында жарнама бар. Сыйақылы бейне әрдайым ерікті және қосымша жүрек береді.'),
}
for lang, t in LIST.items():
    assert len(t['name']) <= 30 and len(t['short']) <= 80, (lang, len(t['name']), len(t['short']))
    code = {'English': 'en', 'Русский': 'ru', 'Қазақша': 'kk'}[lang]
    open(A('store', f'listing_{code}.txt'), 'w', encoding='utf-8').write(
        f"Name ({len(t['name'])}/30): {t['name']}\nShort ({len(t['short'])}/80): {t['short']}\n\n{t['full']}\n")

# ---------- PDF ----------
W, H = 1240, 1754
def wrap(draw, text, font, width):
    lines = []
    for para in text.split('\n'):
        words, cur = para.split(' '), ''
        for w in words:
            if draw.textlength(cur + ' ' + w, font=font) > width and cur:
                lines.append(cur); cur = w
            else:
                cur = (cur + ' ' + w).strip()
        lines.append(cur)
    return lines

pages = []
body, small = ImageFont.truetype(TEXT, 30), ImageFont.truetype(TEXT, 24)
for lang, t in LIST.items():
    pg = Image.new('RGB', (W, H), 'white'); d = ImageDraw.Draw(pg)
    d.text((70, 60), 'Google Play listing draft - ' + lang, font=ImageFont.truetype(TEXT, 34), fill=(90, 90, 90))
    pg.paste(icon.convert('RGB').resize((200, 200), Image.NEAREST), (70, 130))
    d.text((300, 150), t['name'], font=ImageFont.truetype(PIXEL, 36), fill=(30, 30, 30))
    y = 220
    for line in wrap(d, t['short'], body, W - 400):
        d.text((300, y), line, font=body, fill=(70, 70, 70)); y += 40
    y = 360
    fgr = fg.convert('RGB').resize((W - 140, int((W - 140) * 500 / 1024)))
    pg.paste(fgr, (70, y)); y += fgr.height + 40
    for line in wrap(d, t['full'], small, W - 140):
        d.text((70, y), line, font=small, fill=(20, 20, 20)); y += 34
    pages.append(pg)

shots = sorted(glob.glob(A('store', 'screenshots', '*.png')) + glob.glob(A('store', 'screenshots', '*.jpg')))
pg = Image.new('RGB', (W, H), 'white'); d = ImageDraw.Draw(pg)
d.text((70, 60), f'Screenshots ({len(shots)})', font=ImageFont.truetype(TEXT, 34), fill=(90, 90, 90))
if not shots:
    d.text((70, 140), 'Add 4+ phone screenshots to store/screenshots and run tools/make_store.py again.', font=body, fill=(200, 0, 0))
for i, path in enumerate(shots[:8]):
    im = Image.open(path).convert('RGB'); im.thumbnail((550, 360))
    pg.paste(im, (70 + (i % 2) * 600, 140 + (i // 2) * 400))
pages.append(pg)
pages[0].save(A('store', 'store_page_draft.pdf'), save_all=True, append_images=pages[1:], resolution=150)
print('screenshots:', len(shots)); print('done')

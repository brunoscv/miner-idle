"""Ícones provisórios do M9o (o raro e os anúncios do v8.4), até o Apellon desenhar os de verdade.

Gera em Assets/_Project/Art/UI/:
  - icon_hourglass_0.png … icon_hourglass_6.png: a ampulheta do contador do raro (D-400) em pixel art 12×16 (×2), com a
    areia de cima = o que falta (0 = vazia em cima, 6 = cheia);
  - icon_card_bomb.png: a carta "Bomba mais rápida" (a bomba com o relógio da Velocidade, D-357);
  - icon_card_crystals.png: a carta "Cristais ×2" (dois cristais);
  - icon_theme_rest.png: o tema Descanso (a lua da tela do descanso, sem o céu).

Os recortes saem da arte do jogo (icon_bomb, icon_speed, icon_crystal, rest_screen), sem mudar escala de pixel: cada peça
entra no tamanho dela (ou ×2/×3 inteiro). Precisa do Pillow. Uso, da raiz do projeto:
    python tools/art/m9o_icons.py
"""
import os
import sys

from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
UI = os.path.join(ROOT, "Assets", "_Project", "Art", "UI")
CRYSTALS = os.path.join(ROOT, "Assets", "_Project", "Art", "Crystals")
FRAMES = 7


def load(path):
    return Image.open(path).convert("RGBA")


def hourglass(fill):
    """A ampulheta 12×16, com a areia de cima = fill (0 a 1) e a de baixo = o resto."""
    w, h = 12, 16
    im = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    px = im.load()
    wood, wood_d = (176, 104, 40, 255), (84, 44, 20, 255)
    glass, glass_d, sand = (200, 230, 240, 255), (120, 160, 180, 255), (242, 193, 78, 255)
    for x in range(w):
        px[x, 0] = px[x, 15] = wood_d
        px[x, 1] = px[x, 14] = wood
    for x in (0, w - 1):
        px[x, 1] = px[x, 14] = wood_d
    half = [5, 5, 4, 4, 3, 2, 1, 1, 1, 2, 3, 4, 4, 5]
    rows = list(range(2, 14))
    top_rows = [r for r in rows if r <= 7]
    bot_rows = [r for r in rows if r >= 8]
    top_sand = round(len(top_rows) * fill)
    bot_sand = round(len(bot_rows) * (1 - fill))
    for r in rows:
        half_width = half[r - 1]
        for x in range(6 - half_width, 6 + half_width):
            edge = x == 6 - half_width or x == 6 + half_width - 1
            c = glass_d if edge else glass
            if r in top_rows and top_rows.index(r) >= len(top_rows) - top_sand and not edge:
                c = sand
            if r in bot_rows and bot_rows.index(r) >= len(bot_rows) - bot_sand and not edge:
                c = sand
            px[x, r] = c
    if 0 < fill < 1:
        px[5, 9] = px[6, 9] = sand  # o fio de areia caindo
    return im.resize((w * 2, h * 2), Image.NEAREST)


def bomb_card():
    bomb = load(os.path.join(UI, "icon_bomb.png"))      # 96×96
    clock = load(os.path.join(UI, "icon_speed.png"))    # 64×64
    im = Image.new("RGBA", (128, 128), (0, 0, 0, 0))
    im.alpha_composite(bomb, (0, 32))
    im.alpha_composite(clock, (64, 64))
    return im


def crystals_card():
    crystal = load(os.path.join(CRYSTALS, "icon_crystal.png"))  # 64×64
    im = Image.new("RGBA", (96, 96), (0, 0, 0, 0))
    im.alpha_composite(crystal, (32, 0))
    im.alpha_composite(crystal, (0, 32))
    return im


def moon():
    art = load(os.path.join(UI, "rest_screen.png")).crop((5, 9, 23, 28))
    px = art.load()
    for y in range(art.height):
        for x in range(art.width):
            r, g, b, a = px[x, y]
            if r + g + b < 120:
                px[x, y] = (0, 0, 0, 0)
    return art.resize((art.width * 3, art.height * 3), Image.NEAREST)


def save(im, name):
    path = os.path.join(UI, name)
    im.save(path)
    print("ok", os.path.relpath(path, ROOT), im.size)


def main():
    for i in range(FRAMES):
        save(hourglass(i / (FRAMES - 1)), f"icon_hourglass_{i}.png")
    save(bomb_card(), "icon_card_bomb.png")
    save(crystals_card(), "icon_card_crystals.png")
    save(moon(), "icon_theme_rest.png")
    return 0


if __name__ == "__main__":
    sys.exit(main())

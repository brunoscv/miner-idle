"""Gera o tier 3 provisório (M9p, D-411) a partir da folha do tier 2 do Apellon.

Entrada: crystal_tier2_colors.png (48x240: azul, amarelo, verde, anil, vermelho; um quadro por linha).
Saída:   crystal_tier3_colors.png (48x240), o mesmo desenho com o cristal mais escuro, puxado para o roxo,
         e um brilho roxo leve (#B86BFF, meio transparente) em volta do contorno. A terra não muda.

A terra é achada na linha azul (a única em que o cristal não tem tom marrom) e vale para as 5 linhas,
porque elas são a mesma figura com a rampa trocada (D-386).

Uso: python tools/art/m9p_tier3.py <crystal_tier2_colors.png> <saida.png> [--force]
Só biblioteca padrão + Pillow (já usado pelos mockups).
"""
import colorsys
import os
import sys

from PIL import Image

FRAME = 48
GLOW = (0xB8, 0x6B, 0xFF)
DARKEN = 0.62      # valor (V) do cristal multiplicado por isto
PURPLE_PULL = 0.18  # quanto o matiz anda em direção ao roxo


def is_ground(rgb):
    r, g, b = rgb
    h, s, v = colorsys.rgb_to_hsv(r / 255, g / 255, b / 255)
    return r > b and 0.02 <= h <= 0.14 and s > 0.15


def is_outline(rgb):
    return max(rgb) < 40


def tint(rgb):
    h, s, v = colorsys.rgb_to_hsv(*(c / 255 for c in rgb))
    if v > 0.85 and s < 0.25:  # os riscos de brilho do Apellon ficam claros
        return tuple(int(round(c * 0.9)) for c in rgb)
    target = 0.76  # roxo
    dh = ((target - h + 0.5) % 1.0) - 0.5
    h = (h + dh * PURPLE_PULL) % 1.0
    v *= DARKEN
    s = min(1.0, s * 1.1)
    return tuple(int(round(c * 255)) for c in colorsys.hsv_to_rgb(h, s, v))


def main(argv):
    if len(argv) < 2:
        print(__doc__)
        return 2
    src, dst = argv[0], argv[1]
    if os.path.exists(dst) and "--force" not in argv:
        print(f"{dst} já existe (use --force).")
        return 1
    im = Image.open(src).convert("RGBA")
    w, h = im.size
    if w != FRAME or h % FRAME:
        print(f"Tamanho inesperado {im.size}: esperava {FRAME}x(n*{FRAME}).")
        return 1
    px = im.load()
    ground = set()
    for y in range(FRAME):
        for x in range(FRAME):
            r, g, b, a = px[x, y]
            if a and is_ground((r, g, b)):
                ground.add((x, y))
    out = Image.new("RGBA", im.size, (0, 0, 0, 0))
    po = out.load()
    for row in range(h // FRAME):
        oy = row * FRAME
        for y in range(FRAME):
            for x in range(FRAME):
                r, g, b, a = px[x, oy + y]
                if not a:
                    continue
                if (x, y) in ground or is_outline((r, g, b)):
                    po[x, oy + y] = (r, g, b, a)
                else:
                    po[x, oy + y] = (*tint((r, g, b)), a)
        # brilho: pixels vazios vizinhos do cristal (não da terra)
        for y in range(FRAME):
            for x in range(FRAME):
                if px[x, oy + y][3]:
                    continue
                for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                    nx, ny = x + dx, y + dy
                    if 0 <= nx < FRAME and 0 <= ny < FRAME and px[nx, oy + ny][3] and (nx, ny) not in ground \
                            and ny < FRAME - 10:
                        po[x, oy + y] = (*GLOW, 140)
                        break
    out.save(dst)
    print(f"[m9p] {dst} {out.size}")
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))

"""Separa a logo do estúdio em 3 camadas do mesmo tamanho (D-446): o nome, a lamparina e os tracinhos de luz.

A logo (branca, fundo transparente) tem a lamparina em cima e o nome embaixo, separados por linhas vazias. Na parte de
cima, a lamparina é a maior peça ligada (com o que está dentro da caixa dela: a chama, os detalhes); o resto são os
tracinhos. Cada camada sai do tamanho da logo, então elas se sobrepõem certinho na abertura.

    python tools/art/split_studio_logo.py Assets/_Project/Art/Opening/studio_logo.png

Grava studio_logo_name.png, studio_logo_lamp.png e studio_logo_rays.png ao lado. Precisa do Pillow.
"""
import sys
from collections import deque
from pathlib import Path

from PIL import Image

SOLID = 8  # alfa acima disto conta como desenho; o resto (borda suave) vai com a peça vizinha


def bands(px, w, h):
    rows = [any(px[x, y][3] > SOLID for x in range(w)) for y in range(h)]
    out, start = [], None
    for y, filled in enumerate(rows + [False]):
        if filled and start is None:
            start = y
        elif not filled and start is not None:
            out.append((start, y - 1))
            start = None
    return out


def components(px, w, top, bottom):
    label, comps = {}, []
    for y in range(top, bottom + 1):
        for x in range(w):
            if px[x, y][3] > SOLID and (x, y) not in label:
                index = len(comps)
                queue, points = deque([(x, y)]), []
                label[(x, y)] = index
                while queue:
                    cx, cy = queue.popleft()
                    points.append((cx, cy))
                    for dx in (-1, 0, 1):
                        for dy in (-1, 0, 1):
                            nx, ny = cx + dx, cy + dy
                            if top <= ny <= bottom and 0 <= nx < w and (nx, ny) not in label and px[nx, ny][3] > SOLID:
                                label[(nx, ny)] = index
                                queue.append((nx, ny))
                comps.append(points)
    return comps


def main():
    source = Path(sys.argv[1])
    image = Image.open(source).convert("RGBA")
    w, h = image.size
    px = image.load()
    top_band = bands(px, w, h)[0]
    comps = components(px, w, *top_band)
    comps.sort(key=len, reverse=True)
    xs = [p[0] for p in comps[0]]
    ys = [p[1] for p in comps[0]]
    box = (min(xs), min(ys), max(xs), max(ys))

    owner = {}  # 0 = lamparina, 1 = tracinho
    for c in comps:
        cx = [p[0] for p in c]
        cy = [p[1] for p in c]
        inside = min(cx) >= box[0] and max(cx) <= box[2] and min(cy) >= box[1] and max(cy) <= box[3]
        for p in c:
            owner[p] = 0 if inside else 1

    layers = [Image.new("RGBA", (w, h), (0, 0, 0, 0)) for _ in range(3)]  # nome, lamparina, tracinhos
    out = [layer.load() for layer in layers]
    for y in range(h):
        for x in range(w):
            pixel = px[x, y]
            if pixel[3] == 0:
                continue
            if y > top_band[1] + 4:
                out[0][x, y] = pixel
                continue
            kind = owner.get((x, y))
            if kind is None:  # borda suave: a peça mais perto
                kind = 0
                for r in (1, 2, 3):
                    near = [owner[(x + dx, y + dy)] for dx in range(-r, r + 1) for dy in range(-r, r + 1)
                            if (x + dx, y + dy) in owner]
                    if near:
                        kind = max(set(near), key=near.count)
                        break
            out[1 + kind][x, y] = pixel
    for name, layer in zip(("name", "lamp", "rays"), layers):
        target = source.with_name(f"{source.stem}_{name}.png")
        layer.save(target)
        print(target)
    print(f"lamparina: caixa {box}; tracinhos: {sum(1 for c in comps if owner[c[0]] == 1)}")


if __name__ == "__main__":
    main()

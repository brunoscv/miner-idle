"""SVG de pixel art → PNG sem perda (os SVGs que o Apellon exporta do editor de pixel art).

Esses SVGs são uma lista de retângulos inteiros com cor sólida (`<rect x y width height fill="#RRGGBB" [opacity]>`,
`shape-rendering="crispEdges"`): cada unidade do SVG é um pixel. O script pinta cada retângulo numa imagem RGBA do
tamanho do `<svg>` e grava o PNG. Em 1× (o padrão) o resultado é pixel a pixel o desenho: sem suavização, sem reamostrar,
fundo transparente, a opacidade vira o alfa (0,666667 → 170). Só usa a biblioteca padrão do Python (sem Pillow).

Se o SVG tiver qualquer coisa fora disso (path, círculo, transform, stroke, coordenada quebrada, cor que não é #RRGGBB),
ele NÃO é convertido: a conversão deixaria de ser exata. O script avisa e segue para o próximo, saindo com código 1.

Uso (de qualquer pasta):
    python -I tools/art/svg_to_png.py <arquivo.svg | pasta> [...] --out <pasta de destino>
        [--scale N]     amplia N× por vizinho mais próximo (prévias; para o jogo, sempre 1×)
        [--force]       sobrescreve um PNG que já existe no destino (sem isso, ele é mantido e o script avisa)
        [--dry-run]     só lista o que faria

Exemplo (assets do Apellon para o jogo):
    python -I tools/art/svg_to_png.py "C:/Users/<você>/Downloads/svg" --out Assets/_Project/Art/UI/Bomb
O PNG sai com o nome do SVG. As configurações de importação (Point, sem compressão, PPU 16) ficam com o Setup do
Editor que usa a arte, como as outras artes do projeto.
"""
import argparse
import os
import re
import struct
import sys
import zlib

SVG_TAG = re.compile(r"<svg\b([^>]*)>", re.S)
TAG = re.compile(r"<\s*([A-Za-z_][\w:.-]*)\b([^>]*?)/?>", re.S)
ATTR = re.compile(r'([\w:-]+)\s*=\s*"([^"]*)"')
RECT_ATTRS = {"x", "y", "width", "height", "fill", "opacity", "fill-opacity"}
SVG_ATTRS = {"version", "width", "height", "xmlns", "shape-rendering", "viewBox", "xmlns:xlink"}


class NotPixelArt(Exception):
    pass


def _int(value, what):
    try:
        number = float(value)
    except ValueError:
        raise NotPixelArt(f"{what} não é número: {value!r}")
    if number != int(number) or number < 0:
        raise NotPixelArt(f"{what} não é inteiro positivo: {value!r}")
    return int(number)


def _alpha(attrs):
    alpha = 1.0
    for key in ("opacity", "fill-opacity"):
        if key in attrs:
            value = float(attrs[key])
            if not 0 <= value <= 1:
                raise NotPixelArt(f"{key} fora de 0..1: {value}")
            alpha *= value
    return alpha


def rasterize(text):
    """Devolve (largura, altura, pixels RGBA em bytearray) ou levanta NotPixelArt."""
    head = SVG_TAG.search(text)
    if not head:
        raise NotPixelArt("sem <svg>")
    svg = dict(ATTR.findall(head.group(1)))
    extra = set(svg) - SVG_ATTRS
    if extra:
        raise NotPixelArt(f"atributos no <svg> que o script não sabe tratar: {sorted(extra)}")
    width, height = _int(svg.get("width", ""), "width do svg"), _int(svg.get("height", ""), "height do svg")
    if "viewBox" in svg and svg["viewBox"].split() != ["0", "0", str(width), str(height)]:
        raise NotPixelArt(f"viewBox {svg['viewBox']!r} diferente do tamanho {width}×{height}")

    pixels = bytearray(width * height * 4)  # transparente
    rects = 0
    for match in TAG.finditer(text):
        name, raw = match.group(1), match.group(2)
        if name in ("svg", "?xml") or name.startswith("!"):
            continue
        if name != "rect":
            raise NotPixelArt(f"elemento <{name}> (só <rect> é exato)")
        attrs = dict(ATTR.findall(raw))
        extra = set(attrs) - RECT_ATTRS
        if extra:
            raise NotPixelArt(f"<rect> com {sorted(extra)}")
        x, y = _int(attrs.get("x", "0"), "x"), _int(attrs.get("y", "0"), "y")
        w, h = _int(attrs.get("width", ""), "width"), _int(attrs.get("height", ""), "height")
        fill = attrs.get("fill", "")
        if not re.fullmatch(r"#[0-9A-Fa-f]{6}", fill):
            raise NotPixelArt(f"cor {fill!r} (só #RRGGBB)")
        if x + w > width or y + h > height:
            raise NotPixelArt(f"retângulo fora da imagem em ({x}, {y})")
        r, g, b = (int(fill[i:i + 2], 16) for i in (1, 3, 5))
        a = round(_alpha(attrs) * 255)
        for yy in range(y, y + h):
            for xx in range(x, x + w):
                i = (yy * width + xx) * 4
                da = pixels[i + 3]
                if da == 0 or a == 255:
                    pixels[i:i + 4] = bytes((r, g, b, a))
                elif a:  # "over" sobre um pixel já pintado (não acontece nos exports, mas fica exato se acontecer)
                    out_a = a + da * (255 - a) / 255
                    mix = lambda s, d: round((s * a + d * da * (255 - a) / 255) / out_a)
                    pixels[i:i + 4] = bytes((mix(r, pixels[i]), mix(g, pixels[i + 1]), mix(b, pixels[i + 2]),
                                             round(out_a)))
        rects += 1
    if rects == 0:
        raise NotPixelArt("nenhum <rect>")
    return width, height, pixels


def scale_up(width, height, pixels, factor):
    if factor == 1:
        return width, height, pixels
    out = bytearray()
    for y in range(height):
        row = bytearray()
        for x in range(width):
            row += pixels[(y * width + x) * 4:(y * width + x) * 4 + 4] * factor
        out += row * factor
    return width * factor, height * factor, out


def write_png(path, width, height, pixels):
    stride = width * 4
    raw = b"".join(b"\0" + bytes(pixels[y * stride:(y + 1) * stride]) for y in range(height))

    def chunk(tag, data):
        return struct.pack(">I", len(data)) + tag + data + struct.pack(">I", zlib.crc32(tag + data) & 0xFFFFFFFF)

    with open(path, "wb") as f:
        f.write(b"\x89PNG\r\n\x1a\n")
        f.write(chunk(b"IHDR", struct.pack(">IIBBBBB", width, height, 8, 6, 0, 0, 0)))
        f.write(chunk(b"IDAT", zlib.compress(raw, 9)))
        f.write(chunk(b"IEND", b""))


def svg_files(paths):
    for path in paths:
        if os.path.isdir(path):
            for name in sorted(os.listdir(path)):
                if name.lower().endswith(".svg"):
                    yield os.path.join(path, name)
        elif path.lower().endswith(".svg") and os.path.isfile(path):
            yield path
        else:
            print(f"! ignorado (não é .svg nem pasta): {path}")


def main(argv=None):
    parser = argparse.ArgumentParser(description="SVG de pixel art → PNG sem perda.")
    parser.add_argument("inputs", nargs="+", help="arquivos .svg ou pastas com .svg")
    parser.add_argument("--out", required=True, help="pasta de destino dos PNGs")
    parser.add_argument("--scale", type=int, default=1, help="ampliação inteira (padrão 1 = pixel a pixel)")
    parser.add_argument("--force", action="store_true", help="sobrescreve PNG que já existe")
    parser.add_argument("--dry-run", action="store_true", help="só lista o que faria")
    args = parser.parse_args(argv)
    try:  # console do Windows em cp1252: acento não derruba o script
        sys.stdout.reconfigure(errors="replace")
    except (AttributeError, ValueError):
        pass
    if args.scale < 1:
        parser.error("--scale precisa ser 1 ou mais")

    if not args.dry_run:
        os.makedirs(args.out, exist_ok=True)
    failed = written = kept = 0
    for svg in svg_files(args.inputs):
        target = os.path.join(args.out, os.path.splitext(os.path.basename(svg))[0] + ".png")
        try:
            with open(svg, encoding="utf-8") as f:
                width, height, pixels = rasterize(f.read())
        except (NotPixelArt, ValueError, UnicodeDecodeError) as error:
            print(f"! {os.path.basename(svg)}: não convertido, {error}")
            failed += 1
            continue
        if os.path.exists(target) and not args.force:
            print(f"= {os.path.basename(target)}: já existe no destino, mantido (use --force para trocar)")
            kept += 1
            continue
        w, h, out = scale_up(width, height, pixels, args.scale)
        if not args.dry_run:
            write_png(target, w, h, out)
        print(f"{'~' if args.dry_run else '+'} {os.path.basename(target)}: {w}x{h}")
        written += 1
    print(f"[svg_to_png] {written} gravado(s), {kept} mantido(s), {failed} com problema -> {args.out}")
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())

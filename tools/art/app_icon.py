"""O ícone do app para o Android (D-444): a arte quadrada do Bruno com "zoom out".

O launcher do Android mostra só o miolo da camada do ícone adaptativo (72 dp de 108, uns 67%) e ainda corta com a
máscara (círculo, quadrado arredondado). Com a arte inteira na camada, só sobrava a cara do anão. Aqui a arte vai
reduzida para --arte dp (de 108) no centro, e a borda que sobra é a própria arte ampliada, borrada e escurecida (só
aparece no balanço da animação do launcher).

    python tools/art/app_icon.py ArtSource/logo/icone2.jpeg --arte 80 --out Assets/_Project/Art/AppIcon/app_icon_2_android.png

--arte 108 = como era (a arte inteira na camada); 80 = o padrão; 72 = a arte inteira no quadrado visível.
Precisa do Pillow (pip install pillow).
"""
import argparse
import sys

from PIL import Image, ImageFilter

SIZE = 1024
LAYER_DP = 108.0


def build(source, art_dp):
    art = Image.open(source).convert("RGB")
    if art_dp >= LAYER_DP:
        return art.resize((SIZE, SIZE), Image.LANCZOS)
    back = art.resize((SIZE, SIZE), Image.LANCZOS).filter(ImageFilter.GaussianBlur(28))
    back = Image.blend(back, Image.new("RGB", (SIZE, SIZE), (0, 0, 0)), 0.35)
    side = int(round(SIZE * art_dp / LAYER_DP))
    back.paste(art.resize((side, side), Image.LANCZOS), ((SIZE - side) // 2, (SIZE - side) // 2))
    return back


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("source")
    parser.add_argument("--arte", type=float, default=80.0, help="tamanho da arte em dp, de 108 (72 a 108)")
    parser.add_argument("--out", required=True)
    args = parser.parse_args()
    if not 60.0 <= args.arte <= LAYER_DP:
        sys.exit("--arte fica entre 60 e 108")
    build(args.source, args.arte).save(args.out)
    print(f"{args.out}: arte em {args.arte:g} dp de {LAYER_DP:g}")


if __name__ == "__main__":
    main()

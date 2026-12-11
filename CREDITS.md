# Créditos e licenças

Todo asset de terceiros usado no jogo, com autor, origem e licença. Os packs cuja licença **proíbe redistribuir** ficam em `Assets/_Vendor/AssetStore/`, fora do git (D-65): o repositório é público. Os originais ficam no backup do Bruno.

## Interface

| Asset | Autor | Origem | Licença | No projeto |
|---|---|---|---|---|
| Pixel UI Kit — amostra grátis, tema madeira | REEBOO Labs | https://reebo0.itch.io/pixel-ui-kit-free-sample | Uso comercial livre; proíbe redistribuir; crédito opcional | `Assets/_Vendor/AssetStore/PixelUIKit` (fora do git) |
| Fantasy UI Kit Lite | Willosuna | https://willosuna.itch.io/fantasy-ui-kit | Uso comercial livre; proíbe redistribuir; crédito opcional | `Assets/_Vendor/AssetStore/FantasyUIKitLite` (fora do git) |
| Anvil's RPG icons (botas, livro, capacete, saco) | Ponk | https://ponkpixels.itch.io/anvil-icons | CC BY 4.0 segundo a página; uso comercial livre; proíbe redistribuir; crédito apreciado | `Assets/_Vendor/AssetStore/AnvilRpgIcons` (fora do git) |
| Tilecraft (texturas 32×32; candidatas para os biomas, não usadas na caverna 1) | Kelano Studio | https://kelano-studio.itch.io/tilecraft | Uso comercial livre; proíbe redistribuir; crédito opcional | `Assets/_Vendor/AssetStore/Tilecraft` (fora do git) |

## Fontes

| Fonte | Autor | Origem | Licença | No projeto |
|---|---|---|---|---|
| Press Start 2P (Regular) — números do HUD e da loja (D-104) | CodeMan38 (The Press Start 2P Project Authors) | https://github.com/google/fonts/tree/main/ofl/pressstart2p · Google Fonts | SIL Open Font License 1.1 (`OFL.txt` junto) | `Assets/_Vendor/Fonts/PressStart2P`; o font asset é gerado a partir dela (`Assets/_Project/Art/Fonts/PressStart2P Bitmap.asset`) |
| Pixelify Sans (Regular) | The Pixelify Sans Project Authors (Stefie Justprince) | https://github.com/eifetx/Pixelify-Sans · Google Fonts | SIL Open Font License 1.1 (`OFL.txt` junto) | `Assets/_Vendor/Fonts/PixelifySans`; o font asset do jogo é gerado a partir dela (`Assets/_Project/Art/Fonts/PixelifySans Bitmap.asset`) |

## Corredor

| Asset | Autor | Origem | Licença | No projeto |
|---|---|---|---|---|
| Nasha's Dark Dungeons: Caves & Mines — free sample (`cave_rock_floor`, `cave_rock_wall`, `tall_pink_crystal_pillar`, `pyrite_cube`, `rough_amethyst`, `rough_ruby`) | Nasha | itch.io (LICENSE.txt no zip) | **Uso comercial OK**; pode editar; proíbe redistribuir os arquivos e treinar IA; crédito opcional | `Assets/_Vendor/AssetStore/CaveMix` (fora do git); **não usado no jogo** (as gemas saíram, D-81) |
| Afterwork Dungeon Pixel Assets — free sampler (`mine/`, `structures/`, `gear/`) | bbig0104 | https://bbig0104.itch.io/afterwork-dungeon-pixel-assets | **Só NÃO comercial** (LICENSE_FREE.txt). Full library US$ 4,99 libera uso comercial. Arte gerada com IA | **tirado do projeto** em 2026-10-23 (D-82); nunca foi usado no jogo |
| Pixel Fantasy Caves (rocha, calçamento, portal de esteio) | Szadi art. | https://szadiart.itch.io/pixel-fantasy-caves | Uso pessoal e comercial; crédito opcional; a página não fala de redistribuição (mantido fora do git) | `Assets/_Vendor/AssetStore/PixelFantasyCaves` (fora do git); em uso: rocha do corredor (D-74); os portais de esteio saíram (D-91); o calçamento saiu do chão (D-90) e fica só na comparação do DBG até o fim da E9 do M1b |
| Nature Pixel Art Environment (terra com pedras) | CraftPix | https://craftpix.net/freebies/nature-pixel-art-environment-free-assets-pack/ | Brinde CraftPix: uso comercial, sem crédito; proíbe redistribuir | só nas prévias (não está no projeto) |
| Super Grotto Escape | Luis Zuno (ansimuz) | https://ansimuz.itch.io/ | Uso comercial; pode redistribuir; crédito opcional | avaliado (pouco uso no corredor) |
| MineAssets (pedra `rock_t1` da beira do caminho) | — | baixado pelo Bruno (LISCENCE.txt no zip) | Uso comercial OK, pode modificar; proíbe redistribuir e deixar os arquivos extraíveis fora do jogo | `Assets/_Vendor/AssetStore/Misc` (fora do git) |
| Free Gold Rush Asset Pack (`free_walls&doors_TileSheet`) | — | itch.io | **Só NÃO comercial** (CC BY-NC) | **tirado do projeto** em 2026-10-23 (D-82); nunca foi usado no jogo |

## Arte do jogo

| Asset | Autor | No projeto |
|---|---|---|
| Ícones do HUD (cristal, picareta, caverna, cronômetro) | Bruno Carvalho; cristal e caverna redesenhados por Apellon (D-91) | `Assets/_Project/Art/UI`, `Assets/_Project/Art/Crystals` |
| Arte de abertura (splash) | Bruno Carvalho | `Assets/_Project/Art/Splash/Splash.jpg` |
| Anão e animações (corrida, mineração; PixelLab) e as variações de cor | Bruno Carvalho | `Assets/_Project/Art/Character` |
| Cristais da fila (glass, sapphire, yellow; glass_rare guardado) | Bruno Carvalho | `Assets/_Project/Art/Crystals` |
| Botões LOJA e AJUSTES (ícone e nome; fora de uso desde o M9i, D-334) | Bruno Carvalho | `Assets/_Project/Art/UI` (fontes SVG em `ArtSource/`) |
| Tiles da coluna da direita (`tile_shop`, `tile_boost`, `tile_settings`, M9i E1, D-334) | Apellon | `Assets/_Project/Art/UI` |
| Cadeado do Descansar trancado (`icon_lock`, M9i E1) | gerado no projeto | `Assets/_Project/Art/UI` |
| Janela com a faixa do título de 20 px (`window_title`, M9i E3, D-336) | derivada da `window` do Pixel UI Kit (tema wood) | `Assets/_Project/Art/UI` |
| Barra do andar (`floor_meter`), a seta (`floor_arrow`) e a escada (`icon_stair`), M9i E2, D-335 | Apellon | `Assets/_Project/Art/UI` |
| Placa da transição (`plate_wood`, a madeira do tile do Apellon sem o desenho), a corda e o prego (`rope`, `nail`), M9i E2 | derivada do Apellon; corda e prego gerados no projeto | `Assets/_Project/Art/UI` |
| Chão da caverna 1 (tiles `tileset_ground_01`…`04` e a transição `01_02`; desenhados à mão, D-90) | Bruno Carvalho | `Assets/_Project/Art/Tile` (fontes SVG em `ArtSource/tiles/`) |
| Arte de 23/11 do M9m (D-379): o anão (`miner_sheet`, 18 quadros de 36×48), as 8 bombas (`icon_bomb_1…8`), os ícones das lascas (`icon_crystal_2`, `icon_crystal_red_2`), os cristais com o chãozinho (`crystals_v8_ground`), o tier 2 (`crystal_tier2`), a parede da descida (`crystal_wall`), o chão e a parede dos andares 1–10 (`ground_01_set`) e a noite do descanso (`rest_screen`) | Apellon (SVGs em `ArtSource/`, convertidos pelo `tools/art/svg_to_png.py`) | `Assets/_Project/Art/Character`, `Art/UI`, `Art/UI/Bomb`, `Art/Crystals`, `Art/Tile/Ground` |
| Folhas geradas da arte do Apellon no M9m: `bombs.png` (com a sombra do `icon_bomb` antigo) e `bombs_flight.png`, o raro dourado com terra (`crystal_v8_ground_rare`), o tier 2 e a parede nas 5 cores (`crystal_tier2_colors`, `crystal_wall_colors`) | derivadas do Apellon por troca de paleta no projeto (D-380, D-381, D-386, D-388) | `Assets/_Project/Art/UI`, `Assets/_Project/Art/Crystals` |
| Esteio de madeira (`mine_wood`, D-91; `mine_wood_lamp` nos esteios com lampião, D-102), tiles de pedra, buraco e transição, e os chãos das 10 cavernas derivados deles por troca de paleta (`Art/Tile/Biomes`, D-102) | Apellon | `Assets/_Project/Art/Corridor`, `Assets/_Project/Art/Tile` |
| Ícone do app (M10b, D-441, D-444): `app_icon_1`…`3` e as versões `_android` com "zoom out" (o 2 de fábrica) | Bruno Carvalho (originais em `ArtSource/logo/iconeN.jpeg`; desde 2026-12-11 as versões `iconeN-novo-anao.jpeg`, com as cores novas do anão do Apellon) | `Assets/_Project/Art/AppIcon` |
| Abertura (M10b): a logo do Allumia Studio (`studio_logo`) e as 3 telas de início (`title_1`…`title_3`; desde 2026-12-11 as versões com as cores novas do anão do Apellon, `inicio1…3-novo-anao`) | Bruno Carvalho (originais em `ArtSource/logo/`) | `Assets/_Project/Art/Opening` |

## Áudio

Todos CC0 (D-429): uso comercial livre, sem crédito obrigatório (créditos apreciados). Só os arquivos que o jogo usa ficam em `Assets/_Vendor/Audio`, com a licença do pacote ao lado; os pacotes inteiros ficam em `ArtSource/audio/`. Baixados pelo Bruno em 2026-12-11.

| Asset | Autor | Origem | Licença | No projeto |
|---|---|---|---|---|
| Impact Sounds 1.0 (golpe, quebra, crítico, tier 2/3, parede) | Kenney | https://kenney.nl/assets/impact-sounds | CC0 (`License.txt` junto) | `Assets/_Vendor/Audio/KenneyImpact` |
| Interface Sounds (botões, janelas, carta, bomba pronta, sem saldo) | Kenney | https://kenney.nl/assets/interface-sounds | CC0 (`License.txt` junto) | `Assets/_Vendor/Audio/KenneyInterface` |
| RPG Audio (moedas, COLETAR, porta do descanso, lançar) | Kenney | https://kenney.nl/assets/rpg-audio | CC0 (`License.txt` junto) | `Assets/_Vendor/Audio/KenneyRpg` |
| The Essential Retro Video Game Sound Effects Collection [512 sounds] (moedas, fanfarras, quedas, explosões, menus) | Juhani Junkala (no OpenGameArt pelo SubspaceAudio) | https://opengameart.org/content/512-sound-effects-8-bit-style | CC0 (`INFO.txt` junto) | `Assets/_Vendor/Audio/Juhani512` |
| Chiptune Medieval: Minstrel Dance (música da mina, biomas 1–3) | RandomMind | https://opengameart.org/content/chiptune-medieval-minstrel-dance | CC0 | `Assets/_Vendor/Audio/Music/minstrel_dance.mp3` (`License.txt` junto) |
| Fireplace Sound loop (a fogueira da logo do estúdio, D-445; 8 s cortados e com o volume aumentado) | PagDev | https://opengameart.org/node/123636 | CC0 | `Assets/_Vendor/Audio/Fire/fogueira_logo.wav` (`License.txt` junto) |
| Chiptune Medieval: The Old Tower Inn (música do descanso) | RandomMind | https://opengameart.org/content/chiptune-medieval-the-old-tower-inn | CC0 | `Assets/_Vendor/Audio/Music/old_tower_inn.mp3` |
| [Chiptune] Medieval: The Bard's Tale (música dos biomas 4–6) | RandomMind | https://opengameart.org/content/chiptune-medieval-the-bards-tale | CC0 | `Assets/_Vendor/Audio/Music/bards_tale.mp3` |
| 8-bit - Perilous Dungeon (música dos biomas 7–8) | HydroGene | https://opengameart.org/content/8-bit-perilous-dungeon | CC0 | `Assets/_Vendor/Audio/Music/perilous_dungeon.mp3` |
| Lava Dungeon Battle (música dos biomas 9–10) | Sorth | https://opengameart.org/content/lava-dungeon-battle | CC0 | `Assets/_Vendor/Audio/Music/lava_dungeon.mp3` |
| Digital Bananas (música da abertura, M10b) | Locomule | https://opengameart.org/content/digital-bananas | GPL 3.0 **ou** CC0, à escolha: usamos o CC0 | `ArtSource/audio/` (ainda fora do jogo) |

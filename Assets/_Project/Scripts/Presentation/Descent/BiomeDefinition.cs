using UnityEngine;

namespace MinersIdle.Presentation
{
    /// <summary>
    /// A cara de uma caverna na descida (M1b E8; D-72, D-102): chão, tinta da rocha, neblina, lampiões e o cristal da fila
    /// (D-116). Só visual: a regra
    /// da caverna (vida, lascas) fica no núcleo. O setup cria as 10 a partir dos tiles do Apellon; a troca jogando é do M8.
    /// </summary>
    [CreateAssetMenu(menuName = "Miners Idle/Bioma", fileName = "Bioma")]
    public sealed class BiomeDefinition : ScriptableObject
    {
        [Tooltip("Nome da caverna (coluna \"Sensação\" do GDD v5 §6), mostrado no DBG.")]
        [SerializeField] string displayName;
        [Tooltip("M10a E3 (D-426): a música deste bioma (a mesma faixa no grupo inteiro; vazio = a do bioma anterior).")]
        [SerializeField] AudioClip music;
        [Tooltip("Chão da caverna (textura que repete; o setup gera com a paleta e a decoração da caverna).")]
        [SerializeField] Texture2D floorTexture;
        [Tooltip("Chão em faixa (D-145): 5 tiles de parede a parede — beira esquerda, transição, miolo (repete o que " +
                 "precisar), transição, beira direita. Com os 5, vale no lugar da textura do chão.")]
        [SerializeField] Texture2D[] floorTiles = new Texture2D[0];
        [Tooltip("Pedras (e cascalho) na beira do caminho, junto das paredes. Desligado no bioma 1 para ver a faixa de " +
                 "tiles limpa (D-145).")]
        [SerializeField] bool edgeRocks = true;
        [Tooltip("O chão sobe em montinho de areia junto das paredes (D-146); a altura é a do DescentStage (DBG → Monte).")]
        [SerializeField] bool edgeMound;
        [Tooltip("Tinta da parede e do teto (acima de 1 clareia).")]
        [SerializeField] Color wallTint = Color.white;
        [Tooltip("Cor da neblina do fundo do corredor.")]
        [SerializeField] Color fogColor = new Color32(0x14, 0x0D, 0x09, 0xFF);
        [Tooltip("Um esteio com lampião a cada N (0 = nenhum).")]
        [SerializeField, Min(0)] int lampEvery;
        [Tooltip("O cristal da fila nesta caverna, uma cor só (D-116). Vazio = os cristais do DescentStage em revezamento.")]
        [SerializeField] Texture2D crystalTexture;
        [Tooltip("A cor dos estilhaços desse cristal.")]
        [SerializeField] Color crystalShardColor = Color.white;
        [Tooltip("M9f (D-299): a folha dos cristais do v8 (colunas = estágios da rachadura, linhas = cores). Vazio = o " +
                 "crystalTexture acima, sem rachar.")]
        [SerializeField] Texture2D crystalSheet;
        [Tooltip("A linha (cor) desta caverna na folha, de cima para baixo, a partir de 0.")]
        [SerializeField, Min(0)] int crystalRow;

        [Header("Chão e parede do Apellon (M9m E4, D-382)")]
        [Tooltip("O ground_01_set: 10 tiles de parede a parede (parede, parede, beira, transição, miolo, miolo, transição, " +
                 "beira, parede, parede) em linhas de tom, da clara à escura. Legível. Com ele, o chão e a parede saem daqui " +
                 "no lugar da faixa e da rocha tingida.")]
        [SerializeField] Texture2D groundSet;
        [Tooltip("O andar do bioma (1 = o primeiro) em que cada linha do groundSet começa: 1, 4, 8 = a clara nos andares " +
                 "1–3, a do meio nos 4–7 e a escura nos 8–10.")]
        [SerializeField] int[] groundSetRowFrom = { 1, 4, 8 };
        [Tooltip("M9m A1 (D-390): a linha do groundSet no bioma inteiro (0 = a clara). −1 = pela lista acima.")]
        [SerializeField] int groundSetRow = -1;
        [Tooltip("Com o groundSet: quanto de luz o chão, a parede e a névoa perdem a cada andar do bioma (0,03 = −3%).")]
        [SerializeField, Range(0f, 0.1f)] float lightStepPerLevel = 0.03f;
        [Tooltip("Sem o groundSet: a luz do bioma inteiro no chão, na parede e na névoa (1 = como desenhado).")]
        [SerializeField, Range(0f, 2f)] float light = 1f;

        public string DisplayName => displayName;

        public AudioClip Music => music;
        public Texture2D FloorTexture => floorTexture;
        public Texture2D[] FloorTiles => floorTiles;
        public bool EdgeRocks => edgeRocks;
        public bool EdgeMound => edgeMound;

        /// <summary>Os 5 tiles da faixa estão todos preenchidos (D-145).</summary>
        public bool HasFloorTiles
        {
            get
            {
                if (floorTiles == null || floorTiles.Length != DescentArt.FloorStripTiles) return false;
                foreach (var tile in floorTiles)
                    if (tile == null) return false;
                return true;
            }
        }
        public Color WallTint => wallTint;
        public Color FogColor => fogColor;
        public int LampEvery => lampEvery;
        public Texture2D CrystalTexture => crystalTexture;
        public Color CrystalShardColor => crystalShardColor;
        public Texture2D CrystalSheet => crystalSheet;
        public int CrystalRow => crystalRow;

        public Texture2D GroundSet => groundSet;

        /// <summary>O groundSet está no formato (10 tiles quadrados por linha) e legível (D-382).</summary>
        public bool HasGroundSet =>
            groundSet != null && groundSet.isReadable && groundSet.width % DescentArt.GroundSetColumns == 0
            && GroundSetTilePixels > 0 && groundSet.height % GroundSetTilePixels == 0;

        /// <summary>O lado de um tile do groundSet, em pixels.</summary>
        public int GroundSetTilePixels => groundSet != null ? groundSet.width / DescentArt.GroundSetColumns : 0;

        /// <summary>A linha (o tom) do groundSet no andar <paramref name="level"/> do bioma (1 = o primeiro).</summary>
        public int GroundRowOf(int level)
        {
            int rows = HasGroundSet ? groundSet.height / GroundSetTilePixels : 1, row = 0;
            if (groundSetRow >= 0) return Mathf.Min(groundSetRow, rows - 1); // um tom por bioma (D-390)
            if (groundSetRowFrom != null)
                for (int i = 0; i < groundSetRowFrom.Length; i++)
                    if (level >= groundSetRowFrom[i]) row = i;
            return Mathf.Clamp(row, 0, rows - 1);
        }

        /// <summary>A luz do chão, da parede e da névoa no andar <paramref name="level"/> do bioma (D-382).</summary>
        public float LightOf(int level) =>
            HasGroundSet ? Mathf.Clamp01(1f - lightStepPerLevel * (Mathf.Max(1, level) - 1)) : light;

        /// <summary>A folha existe e tem a linha desta caverna (D-299).</summary>
        public bool HasCrystalSheet =>
            crystalSheet != null && crystalRow < crystalSheet.height * CrackStage.Count / Mathf.Max(1, crystalSheet.width);
    }
}

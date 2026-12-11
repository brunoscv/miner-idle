using System.Collections.Generic;
using UnityEngine;

namespace MinersIdle.Game
{
    /// <summary>
    /// Os textos da tela de início (M10b E2, D-436, D-437), em pt-BR e em dados: o passo de agora em cima da barra, as dicas
    /// (uma por abertura, sorteada) e a versão no canto. Asset do jogo: <c>Data/OpeningTexts</c>.
    /// </summary>
    [CreateAssetMenu(menuName = "Miners Idle/Textos da abertura", fileName = "OpeningTexts")]
    public sealed class OpeningTexts : ScriptableObject
    {
        [Tooltip("Os passos do carregamento, na ordem do OpeningScreens.Step: abrir a cena, ler o save, contar o offline, " +
                 "preparar a mina.")]
        [SerializeField] string[] steps = new string[0];
        [Tooltip("As dicas: uma, sorteada, a cada abertura.")]
        [SerializeField] string[] tips = new string[0];
        [Tooltip("{0} = a versão do app.")]
        [SerializeField] string versionFormat = "v{0}";

        public IReadOnlyList<string> Steps => steps;
        public IReadOnlyList<string> Tips => tips;
        public string VersionFormat => versionFormat;

        public string Step(int index) => index >= 0 && index < steps.Length ? steps[index] : "";

#if UNITY_EDITOR
        public void SetFromSetup(string[] stepTexts, string[] tipTexts, string version)
        {
            steps = stepTexts;
            tips = tipTexts;
            versionFormat = version;
        }
#endif
    }
}

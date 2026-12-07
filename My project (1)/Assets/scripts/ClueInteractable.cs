using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Collider))]
public class ClueInteractable : MonoBehaviour
{
    [Header("Identificação da Pista")]
    [SerializeField] private string idPista = "sofa_01";
    [SerializeField] private string tituloAnotacao = "Sofá rasgado";
    [TextArea(2, 5)]
    [SerializeField] private string anotacaoLivro = "Há marcas de arranhões recentes na lateral do sofá.";

    [Header("Opcional: Minigame obrigatório para obter a pista")]
    [SerializeField] private GameObject painelMinigame;

    [Header("Opcional: iniciar diálogo ao clicar")]
    [SerializeField] private Dialog sistemaDialogo;
    [SerializeField] private TextAsset dialogoJson;

    private void OnMouseDown()
    {
        // Evita clicar em pistas através de menus abertos ou durante diálogos
        if (Dialog.EmDialogo) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        // Se tiver um painel de minigame ligado, abre o minigame e deixa a pista pendente
        if (painelMinigame != null)
        {
            if (LivroAnotacoesManager.Instance != null)
            {
                LivroAnotacoesManager.Instance.PrepararPistaMinigame(idPista, tituloAnotacao, anotacaoLivro);
            }

            painelMinigame.SetActive(true);
            return;
        }

        // Se NÃO tiver minigame, dá a pista imediatamente
        RegistrarPista();

        /*if (sistemaDialogo != null && dialogoJson != null)
        {
            sistemaDialogo.IniciarDialogo(dialogoJson);
        }   --> demasiado rápido, mais rápido que o Clue.cs */
    }

    public void RegistrarPista()
    {
        if (LivroAnotacoesManager.Instance != null)
        {
            LivroAnotacoesManager.Instance.AdicionarAnotacao(idPista, tituloAnotacao, anotacaoLivro);
        }
    }
}
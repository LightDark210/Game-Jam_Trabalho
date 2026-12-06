using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Collider))]
public class AbrirMinigameAoClicar : MonoBehaviour
{
    public enum TipoMinigame { Connect, Sort }

    [Header("Qual minigame abre aqui")]
    [SerializeField] private TipoMinigame tipoMinigame = TipoMinigame.Connect;
    [SerializeField] private GameObject connectPanel;
    [SerializeField] private GameObject sortPanel;

    [Header("Comportamento ao concluir")]
    [SerializeField] private bool fecharPainelAoConcluir = false;

    [Header("Pista anotada APENAS ao concluir")]
    [SerializeField] private string idPista = "pista_minigame";
    [SerializeField] private string tituloAnotacao = "Enigma resolvido";
    [TextArea(2, 4)]
    [SerializeField] private string textoAnotacao = "Resolvi o puzzle e obtive a pista.";

    private ConnectMazeMinigame connectScript;
    private SortByNameMinigame sortScript;
    private bool pistaJaObtida;

    private void Awake()
    {
        if (connectPanel != null)
            connectScript = connectPanel.GetComponent<ConnectMazeMinigame>();

        if (sortPanel != null)
            sortScript = sortPanel.GetComponent<SortByNameMinigame>();
    }

    private void OnEnable()
    {
        if (connectScript != null) connectScript.AoCompletar += OnMinigameConcluido;
        if (sortScript != null) sortScript.AoCompletar += OnMinigameConcluido;
    }

    private void OnDisable()
    {
        if (connectScript != null) connectScript.AoCompletar -= OnMinigameConcluido;
        if (sortScript != null) sortScript.AoCompletar -= OnMinigameConcluido;
    }

    private void OnMouseDown()
    {
        if (Dialog.EmDialogo) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        // Apenas abre o minigame — NÃO anota a pista aqui
        if (tipoMinigame == TipoMinigame.Connect)
        {
            if (sortPanel != null) sortPanel.SetActive(false);
            if (connectPanel != null) connectPanel.SetActive(true);
        }
        else
        {
            if (connectPanel != null) connectPanel.SetActive(false);
            if (sortPanel != null) sortPanel.SetActive(true);
        }
    }

    private void OnMinigameConcluido()
    {
        if (pistaJaObtida) return;
        pistaJaObtida = true;

        if (LivroAnotacoesManager.Instance != null)
        {
            LivroAnotacoesManager.Instance.AdicionarAnotacao(idPista, tituloAnotacao, textoAnotacao);
        }

        if (fecharPainelAoConcluir)
        {
            if (tipoMinigame == TipoMinigame.Connect && connectPanel != null)
                connectPanel.SetActive(false);
            else if (tipoMinigame == TipoMinigame.Sort && sortPanel != null)
                sortPanel.SetActive(false);
        }
    }
}
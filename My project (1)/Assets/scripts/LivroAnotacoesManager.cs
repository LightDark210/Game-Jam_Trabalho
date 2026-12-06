using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

public class LivroAnotacoesManager : MonoBehaviour
{
    public static LivroAnotacoesManager Instance { get; private set; }

    [Header("UI do Livro")]
    [SerializeField] private GameObject livroPanel;
    [SerializeField] private TMP_Text textoAnotacoes;
    [SerializeField] private GameObject botaoLivro;

    [Header("Painéis de Minigames (esconder botão e bloquear livro enquanto ativos)")]
    [SerializeField] private GameObject connectPanel;
    [SerializeField] private GameObject sortPanel;

    private readonly HashSet<string> idsDescobertos = new HashSet<string>();
    private readonly List<string> entradas = new List<string>();

    private string pendenteId;
    private string pendenteTitulo;
    private string pendenteTexto;
    private bool temPistaPendente;

    public void PrepararPistaMinigame(string id, string titulo, string texto)
    {
        pendenteId = id;
        pendenteTitulo = titulo;
        pendenteTexto = texto;
        temPistaPendente = true;
    }

    public void ConfirmarPistaMinigame()
    {
        if (!temPistaPendente) return;

        temPistaPendente = false;
        AdicionarAnotacao(pendenteId, pendenteTitulo, pendenteTexto);
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (livroPanel != null)
            livroPanel.SetActive(false);

        AtualizarUI();
        AtualizarEstadoBotaoLivro();
    }

    private void Update()
    {
        AtualizarEstadoBotaoLivro();

        // Opcional: abrir/fechar o livro com a tecla J
        if (Input.GetKeyDown(KeyCode.J))
        {
            AlternarLivro();
        }
    }

    private bool EmMinigameAberto()
    {
        bool connectAtivo = connectPanel != null && connectPanel.activeInHierarchy;
        bool sortAtivo = sortPanel != null && sortPanel.activeInHierarchy;
        return connectAtivo || sortAtivo;
    }

    private void AtualizarEstadoBotaoLivro()
    {
        if (botaoLivro != null)
        {
            botaoLivro.SetActive(!EmMinigameAberto());
        }
    }

    public void AlternarLivro()
    {
        if (livroPanel == null) return;

        bool novoEstado = !livroPanel.activeSelf;
        if (novoEstado && EmMinigameAberto()) return;

        livroPanel.SetActive(novoEstado);
        if (novoEstado) AtualizarUI();
    }

    public void AbrirLivro()
    {
        if (livroPanel == null || EmMinigameAberto()) return;

        livroPanel.SetActive(true);
        AtualizarUI();
    }

    public void FecharLivro()
    {
        if (livroPanel != null)
            livroPanel.SetActive(false);
    }

    public void AdicionarAnotacao(string idPista, string titulo, string descricao)
    {
        if (string.IsNullOrWhiteSpace(idPista) || idsDescobertos.Contains(idPista))
            return;

        idsDescobertos.Add(idPista);

        string linha = string.IsNullOrWhiteSpace(titulo)
            ? $"• {descricao}"
            : $"<b>• {titulo}:</b> {descricao}";

        entradas.Add(linha);
        AtualizarUI();
    }

    private void AtualizarUI()
    {
        if (textoAnotacoes == null) return;

        if (entradas.Count == 0)
        {
            textoAnotacoes.text = "Ainda não encontraste nenhuma pista.";
            return;
        }

        StringBuilder sb = new StringBuilder();
        foreach (string entrada in entradas)
        {
            sb.AppendLine(entrada);
            sb.AppendLine();
        }

        textoAnotacoes.text = sb.ToString();
    }
}
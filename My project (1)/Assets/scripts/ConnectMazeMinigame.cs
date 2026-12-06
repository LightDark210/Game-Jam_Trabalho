using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConnectMazeMinigame : MonoBehaviour
{
    public event Action AoCompletar;

    [Header("Grelha do Labirinto")]
    [SerializeField] private GridLayoutGroup gridContainer;
    [SerializeField] private Button cellPrefab;
    [SerializeField] private TMP_Text statusText;

    [Header("Texto nas Células")]
    [SerializeField] private bool mostrarLetrasInicioFim = true;

    [Header("Cores das Células")]
    [SerializeField] private Color corParede = new Color(0.14f, 0.15f, 0.18f);
    [SerializeField] private Color corCaminho = new Color(0.86f, 0.83f, 0.76f);
    [SerializeField] private Color corInicio = new Color(0.22f, 0.62f, 0.88f);
    [SerializeField] private Color corFim = new Color(0.22f, 0.76f, 0.45f);
    [SerializeField] private Color corTrilha = new Color(0.95f, 0.74f, 0.18f);

    // '#' = parede, '.' = livre, 'S' = início, 'E' = fim (5x5 exato)
    private readonly string[] mapaInicial =
    {
        "S...#",
        "###.#",
        "#...#",
        "#.###",
        "#...E"
    };

    private int linhas;
    private int colunas;
    private int atualLinha;
    private int atualColuna;
    private readonly List<Button> botoes = new List<Button>();
    private readonly HashSet<(int r, int c)> visitados = new HashSet<(int r, int c)>();

    private void OnEnable()
    {
        ReiniciarLabirinto();
    }

    public void ReiniciarLabirinto()
    {
        foreach (Button b in botoes)
        {
            if (b != null) Destroy(b.gameObject);
        }
        botoes.Clear();
        visitados.Clear();

        linhas = mapaInicial.Length;
        colunas = mapaInicial[0].Length;
        gridContainer.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        gridContainer.constraintCount = colunas;

        for (int r = 0; r < linhas; r++)
        {
            for (int c = 0; c < colunas; c++)
            {
                char tipo = mapaInicial[r][c];
                if (tipo == 'S')
                {
                    atualLinha = r;
                    atualColuna = c;
                }

                Button btn = Instantiate(cellPrefab, gridContainer.transform);
                btn.gameObject.SetActive(true);

                // Remove o texto "Button" e coloca apenas S/E se estiver ativo
                TMP_Text tmp = btn.GetComponentInChildren<TMP_Text>(true);
                if (tmp != null)
                {
                    if (mostrarLetrasInicioFim && (tipo == 'S' || tipo == 'E'))
                    {
                        tmp.text = tipo.ToString();
                        tmp.gameObject.SetActive(true);
                    }
                    else
                    {
                        tmp.text = "";
                        tmp.gameObject.SetActive(false);
                    }
                }

                Text legado = btn.GetComponentInChildren<Text>(true);
                if (legado != null)
                {
                    legado.text = "";
                    legado.gameObject.SetActive(false);
                }

                int linhaCapturada = r;
                int colunaCapturada = c;
                btn.onClick.AddListener(() => TentarMoverPara(linhaCapturada, colunaCapturada));

                botoes.Add(btn);
            }
        }

        visitados.Add((atualLinha, atualColuna));
        AtualizarVisuais();

        if (statusText != null)
            statusText.text = "Liga o início ao fim avançando por casas vizinhas.";
    }

    private void TentarMoverPara(int r, int c)
    {
        char destino = mapaInicial[r][c];
        if (destino == '#')
        {
            if (statusText != null)
                statusText.text = "Isso é uma parede! Escolhe um caminho livre.";
            return;
        }

        int distancia = Mathf.Abs(r - atualLinha) + Mathf.Abs(c - atualColuna);
        if (distancia != 1)
        {
            if (statusText != null)
                statusText.text = "Só podes avançar uma casa de cada vez.";
            return;
        }

        atualLinha = r;
        atualColuna = c;
        visitados.Add((atualLinha, atualColuna));
        AtualizarVisuais();

        if (destino == 'E')
        {
            if (statusText != null)
                statusText.text = "Ligação concluída!";

            if (LivroAnotacoesManager.Instance != null)
                LivroAnotacoesManager.Instance.ConfirmarPistaMinigame();

            AoCompletar?.Invoke();
        }
    }

    private void AtualizarVisuais()
    {
        for (int r = 0; r < linhas; r++)
        {
            for (int c = 0; c < colunas; c++)
            {
                int idx = r * colunas + c;
                Image img = botoes[idx].GetComponent<Image>();
                if (img == null) continue;

                char tipo = mapaInicial[r][c];

                if (r == atualLinha && c == atualColuna)
                    img.color = corTrilha;
                else if (tipo == '#')
                    img.color = corParede;
                else if (tipo == 'S')
                    img.color = corInicio;
                else if (tipo == 'E')
                    img.color = corFim;
                else if (visitados.Contains((r, c)))
                    img.color = corTrilha;
                else
                    img.color = corCaminho;
            }
        }
    }
}
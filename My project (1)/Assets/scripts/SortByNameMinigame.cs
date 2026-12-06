using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SortByNameMinigame : MonoBehaviour
{
    public event Action AoCompletar;

    [Header("Itens a Ordenar")]
    [SerializeField] private List<string> nomesOriginais = new List<string>
    {
        "Beta - Relatório",
        "Alfa - Convite",
        "Gama - Chave",
        "Delta - Mapa"
    };

    [Header("UI")]
    [SerializeField] private Transform containerItens;
    [SerializeField] private Button itemButtonPrefab;
    [SerializeField] private TMP_Text feedbackText;

    private readonly List<string> ordemAtual = new List<string>();
    private readonly List<Button> botoesInstanciados = new List<Button>();
    private int indiceSelecionado = -1;

    private void OnEnable()
    {
        BaralharItens();
    }

    public void BaralharItens()
    {
        ordemAtual.Clear();
        ordemAtual.AddRange(nomesOriginais);

        // Garante que não começa já ordenado se houver 2 ou mais itens
        if (ordemAtual.Count > 1)
        {
            do
            {
                for (int i = ordemAtual.Count - 1; i > 0; i--)
                {
                    int j = UnityEngine.Random.Range(0, i + 1);
                    (ordemAtual[i], ordemAtual[j]) = (ordemAtual[j], ordemAtual[i]);
                }
            } while (EstaOrdenadoCorretamente());
        }

        indiceSelecionado = -1;
        ReconstruirUI();

        if (feedbackText != null)
            feedbackText.text = "Ordena os itens por ordem alfabética (A → Z).";
    }

    private void ReconstruirUI()
    {
        foreach (Button b in botoesInstanciados)
        {
            if (b != null) Destroy(b.gameObject);
        }
        botoesInstanciados.Clear();

        for (int i = 0; i < ordemAtual.Count; i++)
        {
            int index = i;
            Button btn = Instantiate(itemButtonPrefab, containerItens);
            btn.gameObject.SetActive(true);

            TMP_Text label = btn.GetComponentInChildren<TMP_Text>();
            if (label != null)
                label.text = ordemAtual[index];

            Image img = btn.GetComponent<Image>();
            if (img != null)
                img.color = (index == indiceSelecionado) ? new Color(0.95f, 0.82f, 0.35f) : Color.white;

            btn.onClick.AddListener(() => AoClicarItem(index));
            botoesInstanciados.Add(btn);
        }
    }

    private void AoClicarItem(int index)
    {
        if (indiceSelecionado == -1)
        {
            indiceSelecionado = index;
            ReconstruirUI();
            return;
        }

        if (indiceSelecionado != index)
        {
            (ordemAtual[indiceSelecionado], ordemAtual[index]) = (ordemAtual[index], ordemAtual[indiceSelecionado]);
        }

        indiceSelecionado = -1;
        ReconstruirUI();
    }

    public void VerificarOrdem()
    {
        if (EstaOrdenadoCorretamente())
        {
            if (feedbackText != null)
                feedbackText.text = "Tudo ordenado corretamente!";

            if (LivroAnotacoesManager.Instance != null)
                LivroAnotacoesManager.Instance.ConfirmarPistaMinigame();

            AoCompletar?.Invoke();
        }
        else
        {
            if (feedbackText != null)
                feedbackText.text = "Ainda não está na ordem certa. Tenta novamente!";
        }
    }

    private bool EstaOrdenadoCorretamente()
    {
        List<string> ordenada = ordemAtual
            .OrderBy(n => n, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        return ordemAtual.SequenceEqual(ordenada);
    }
}
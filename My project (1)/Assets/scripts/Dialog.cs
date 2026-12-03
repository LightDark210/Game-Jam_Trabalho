using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnitySceneManager = UnityEngine.SceneManagement.SceneManager; 

public class Dialog : MonoBehaviour
{

    public static bool EmDialogo { get; private set; }


    public static event Action AoTerminar;


    [SerializeField] private GameObject textBoxFala;
    [SerializeField] private GameObject TextBoxNomePersonagem;
    [SerializeField] private Canvas DialogoCanvas;

    // ---- Campos novos (para as escolhas) ----
    [Header("Escolhas")]
    [SerializeField] private Transform escolhasContainer; 
    [SerializeField] private Button botaoEscolhaPrefab;   

    [Header("Opções")]
    [SerializeField] private float caracteresPorSegundo = 40f; 

    private VariaveisGlobais variaveisGlobais;
    private TMP_Text textoFala;
    private TMP_Text textoNome;

    private readonly Dictionary<string, int> indicePorId = new Dictionary<string, int>();
    private readonly List<GameObject> botoesCriados = new List<GameObject>();
    private DialogoNo[] nos;
    private DialogoNo noAtual;
    private int indiceAtual;
    private bool aEscrever;
    private Coroutine escrita;
    private int frameInicio = -1;
    private int frameFim = -1;

    void Awake()
    {
        EmDialogo = false;

        textoFala = ProcurarTexto(textBoxFala) ?? EncontrarPorNome("fala", "dialogotext", "textbox");
        textoNome = ProcurarTexto(TextBoxNomePersonagem) ?? EncontrarPorNome("personagem", "label", "nome");

        if (textoFala == null) Debug.LogError("Dialog: não encontrei o TextMeshPro da FALA. Arrasta o objeto certo para 'Text Box Fala'.", this);
        if (textoNome == null) Debug.LogError("Dialog: não encontrei o TextMeshPro do NOME. Arrasta o objeto certo para 'Text Box Nome Personagem'.", this);

        if (DialogoCanvas != null) DialogoCanvas.enabled = false;
        variaveisGlobais = FindObjectOfType<VariaveisGlobais>();

        if (escolhasContainer != null)
        {
            foreach (Transform filho in escolhasContainer) filho.gameObject.SetActive(false);
            escolhasContainer.gameObject.SetActive(false);
        }
        if (botaoEscolhaPrefab != null) botaoEscolhaPrefab.gameObject.SetActive(false);
    }

    private TMP_Text ProcurarTexto(GameObject go)
    {
        return go == null ? null : go.GetComponentInChildren<TMP_Text>(true);
    }

    private TMP_Text EncontrarPorNome(params string[] partes)
    {
        if (DialogoCanvas == null) return null;
        foreach (TMP_Text t in DialogoCanvas.GetComponentsInChildren<TMP_Text>(true))
        {
            string n = t.gameObject.name.ToLower();
            foreach (string p in partes)
                if (n.Contains(p)) return t;
        }
        return null;
    }

    void Update()
    {
        if (!EmDialogo || Time.frameCount == frameInicio) return;

        bool carregou = Input.GetMouseButtonDown(0) ||
                        Input.GetKeyDown(KeyCode.Space) ||
                        Input.GetKeyDown(KeyCode.Return);
        if (!carregou) return;

        if (aEscrever) { TerminarEscrita(); return; }   
        if (TemEscolhas(noAtual)) return;                
        Avancar();
    }

    public void IniciarDialogo(TextAsset json)
    {
        if (EmDialogo || Time.frameCount == frameFim) return;

        if (json == null)
        {
            Debug.LogError("Dialog: este objeto não tem nenhum JSON atribuído.");
            return;
        }
        if (DialogoCanvas == null || textoFala == null || textoNome == null)
        {
            Debug.LogError("Dialog: faltam referências no Inspector (Canvas / textos).", this);
            return;
        }

        DialogoDados dados = JsonUtility.FromJson<DialogoDados>(json.text);
        if (dados == null || dados.nos == null || dados.nos.Length == 0)
        {
            Debug.LogError("Dialog: JSON inválido ou vazio -> " + json.name);
            return;
        }

        nos = dados.nos;
        indicePorId.Clear();
        for (int i = 0; i < nos.Length; i++)
            if (!string.IsNullOrEmpty(nos[i].id)) indicePorId[nos[i].id] = i;

        if (variaveisGlobais != null) variaveisGlobais.StopHover();

        EmDialogo = true;
        frameInicio = Time.frameCount;
        DialogoCanvas.enabled = true;
        MostrarNo(0);
    }

    private void MostrarNo(int indice)
    {
        indiceAtual = indice;
        noAtual = nos[indice];

        if (textoNome != null) textoNome.text = noAtual.personagem ?? "";
        LimparEscolhas();

        if (escrita != null) StopCoroutine(escrita);
        escrita = StartCoroutine(Escrever(noAtual.texto ?? ""));
    }

    private IEnumerator Escrever(string texto)
    {
        aEscrever = true;
        if (textoFala == null) { aEscrever = false; yield break; }
        textoFala.text = texto;

        if (caracteresPorSegundo > 0f)
        {
            textoFala.maxVisibleCharacters = 0;
            textoFala.ForceMeshUpdate();
            int total = textoFala.textInfo.characterCount;
            float t = 0f;
            while (textoFala.maxVisibleCharacters < total)
            {
                t += Time.unscaledDeltaTime * caracteresPorSegundo;
                textoFala.maxVisibleCharacters = Mathf.Min(total, (int)t);
                yield return null;
            }
        }
        TerminarEscrita();
    }

    private void TerminarEscrita()
    {
        if (escrita != null) { StopCoroutine(escrita); escrita = null; }
        if (textoFala != null) textoFala.maxVisibleCharacters = int.MaxValue;
        aEscrever = false;
        if (TemEscolhas(noAtual)) CriarEscolhas(noAtual.escolhas);
    }

    private void Avancar()
    {
        if (!string.IsNullOrEmpty(noAtual.mudarCena))
        {
            Fechar();
            UnitySceneManager.LoadScene(noAtual.mudarCena);
            return;
        }
        IrPara(noAtual.proximo);
    }

    private void IrPara(string proximo)
    {
        if (proximo == "fim") { Fechar(); return; }

        if (!string.IsNullOrEmpty(proximo))
        {
            if (indicePorId.TryGetValue(proximo, out int i)) { MostrarNo(i); return; }
            Debug.LogError("Dialog: o id '" + proximo + "' não existe no JSON.");
            Fechar();
            return;
        }

        if (indiceAtual + 1 < nos.Length) MostrarNo(indiceAtual + 1);
        else Fechar();
    }

    private static bool TemEscolhas(DialogoNo no) =>
        no != null && no.escolhas != null && no.escolhas.Length > 0;

    private void CriarEscolhas(DialogoEscolha[] escolhas)
    {
        if (botaoEscolhaPrefab == null || escolhasContainer == null)
        {
            Debug.LogError("Dialog: falta atribuir 'Escolhas Container' e 'Botao Escolha Prefab' no Inspector.", this);
            return;
        }

        escolhasContainer.gameObject.SetActive(true);

        foreach (var e in escolhas)
        {
            var escolha = e; 
            Button b = Instantiate(botaoEscolhaPrefab, escolhasContainer);
            b.gameObject.SetActive(true);
            botoesCriados.Add(b.gameObject);

            TMP_Text tmp = b.GetComponentInChildren<TMP_Text>(true);
            if (tmp != null) tmp.text = escolha.texto;
            else
            {
                Text legado = b.GetComponentInChildren<Text>(true);
                if (legado != null) legado.text = escolha.texto;
            }

            b.onClick.RemoveAllListeners();
            b.onClick.AddListener(() => EscolhaFeita(escolha));
        }
    }

    private void EscolhaFeita(DialogoEscolha escolha)
    {
        if (!string.IsNullOrEmpty(escolha.mudarCena))
        {
            Fechar();
            UnitySceneManager.LoadScene(escolha.mudarCena);
            return;
        }
        IrPara(escolha.proximo);
    }

    private void LimparEscolhas()
    {
        foreach (GameObject b in botoesCriados)
            if (b != null) Destroy(b);
        botoesCriados.Clear();

        if (escolhasContainer != null) escolhasContainer.gameObject.SetActive(false);
    }

    private void Fechar()
    {
        if (escrita != null) { StopCoroutine(escrita); escrita = null; }
        aEscrever = false;
        LimparEscolhas();
        if (DialogoCanvas != null) DialogoCanvas.enabled = false;
        EmDialogo = false;
        frameFim = Time.frameCount;
        if (variaveisGlobais != null) variaveisGlobais.ResumeHover();
        AoTerminar?.Invoke();
    }
}
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnitySceneManager = UnityEngine.SceneManagement.SceneManager;

public class Dialog : MonoBehaviour
{
    [Serializable]
    public struct SpriteMapeado
    {
        public string chave;   // ex: "daniel", "ana", "esq", "dir"
        public Sprite sprite;  // arrasta o Sprite aqui no Inspector
    }

    public static bool EmDialogo { get; private set; }

    public static event Action AoTerminar;

    [SerializeField] private GameObject textBoxFala;
    [SerializeField] private GameObject TextBoxNomePersonagem;
    [SerializeField] private Canvas DialogoCanvas;

    // ---- Campos para as escolhas ----
    [Header("Escolhas")]
    [SerializeField] private Transform escolhasContainer;
    [SerializeField] private Button botaoEscolhaPrefab;

    // ---- Campos para os sprites ----
    [Header("Sprites (Centro / Esquerda / Direita)")]
    [SerializeField] private Image imagemCentro;
    [SerializeField] private Image imagemEsquerda;
    [SerializeField] private Image imagemDireita;
    [SerializeField] private List<SpriteMapeado> spritesDisponiveis = new List<SpriteMapeado>();

    [Header("Opções")]
    [SerializeField] private float caracteresPorSegundo = 40f;

    private VariaveisGlobais variaveisGlobais;
    private TMP_Text textoFala;
    private TMP_Text textoNome;

    private readonly Dictionary<string, int> indicePorId = new Dictionary<string, int>();
    private readonly Dictionary<string, Sprite> dicionarioSprites = new Dictionary<string, Sprite>(StringComparer.OrdinalIgnoreCase);
    private readonly List<GameObject> botoesCriados = new List<GameObject>();

    private Dictionary<string, Sprite> spritesLocaisAtuais;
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

        ConstruirDicionarioSprites();

        textoFala = ProcurarTexto(textBoxFala) ?? EncontrarPorNome("fala", "dialogotext", "textbox");
        textoNome = ProcurarTexto(TextBoxNomePersonagem) ?? EncontrarPorNome("personagem", "label", "nome");

        if (textoFala == null) Debug.LogError("Dialog: não encontrei o TextMeshPro da FALA. Arrasta o objeto certo para 'Text Box Fala'.", this);
        if (textoNome == null) Debug.LogError("Dialog: não encontrei o TextMeshPro do NOME. Arrasta o objeto certo para 'Text Box Nome Personagem'.", this);

        EsconderTodosSprites();
        if (DialogoCanvas != null) DialogoCanvas.enabled = false;
        variaveisGlobais = FindObjectOfType<VariaveisGlobais>();

        if (escolhasContainer != null)
        {
            foreach (Transform filho in escolhasContainer) filho.gameObject.SetActive(false);
            escolhasContainer.gameObject.SetActive(false);
        }
        if (botaoEscolhaPrefab != null) botaoEscolhaPrefab.gameObject.SetActive(false);
    }

    private void ConstruirDicionarioSprites()
    {
        dicionarioSprites.Clear();
        foreach (var item in spritesDisponiveis)
        {
            if (!string.IsNullOrWhiteSpace(item.chave) && item.sprite != null)
            {
                dicionarioSprites[item.chave.Trim()] = item.sprite;
            }
        }
    }

    private Sprite ObterSprite(string chave)
    {
        if (string.IsNullOrWhiteSpace(chave)) return null;

        string k = chave.Trim();

        if (spritesLocaisAtuais != null && spritesLocaisAtuais.TryGetValue(k, out Sprite localSprite) && localSprite != null)
            return localSprite;

        if (dicionarioSprites.TryGetValue(k, out Sprite globalSprite) && globalSprite != null)
            return globalSprite;

        Debug.LogWarning($"Dialog: sprite '{chave}' não encontrado nos sprites do objeto nem na lista global do Dialog.", this);
        return null;
    }

    private void AtualizarSpritesNo(DialogoNo no)
    {
        if (no == null)
        {
            EsconderTodosSprites();
            return;
        }

        bool temEsquerda = !string.IsNullOrWhiteSpace(no.spriteEsquerda);
        bool temDireita = !string.IsNullOrWhiteSpace(no.spriteDireita);

        // Modo 1 ou 2 sprites nos lados
        if (temEsquerda || temDireita)
        {
            ConfigurarImagem(imagemCentro, null);
            ConfigurarImagem(imagemEsquerda, temEsquerda ? ObterSprite(no.spriteEsquerda) : null);
            ConfigurarImagem(imagemDireita, temDireita ? ObterSprite(no.spriteDireita) : null);
            return;
        }

        // Modo 1 sprite ao centro
        if (!string.IsNullOrWhiteSpace(no.sprite))
        {
            ConfigurarImagem(imagemEsquerda, null);
            ConfigurarImagem(imagemDireita, null);
            ConfigurarImagem(imagemCentro, ObterSprite(no.sprite));
            return;
        }

        // Nenhum sprite indicado neste nó
        EsconderTodosSprites();
    }

    private void ConfigurarImagem(Image img, Sprite spr)
    {
        if (img == null) return;

        if (spr != null)
        {
            img.sprite = spr;
            img.gameObject.SetActive(true);
        }
        else
        {
            img.sprite = null;
            img.gameObject.SetActive(false);
        }
    }

    private void EsconderTodosSprites()
    {
        ConfigurarImagem(imagemCentro, null);
        ConfigurarImagem(imagemEsquerda, null);
        ConfigurarImagem(imagemDireita, null);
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
        IniciarDialogo(json, null);
    }

    public void IniciarDialogo(TextAsset json, Dictionary<string, Sprite> spritesLocais)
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

        ConstruirDicionarioSprites();
        spritesLocaisAtuais = spritesLocais;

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
        AtualizarSpritesNo(noAtual);
        LimparEscolhas();

        if (escrita != null) StopCoroutine(escrita);
        escrita = StartCoroutine(Escrever(noAtual.texto ?? ""));
    }

    private IEnumerator Escrever(string texto)
    {   
        aEscrever = true;
        if (textoFala == null) { aEscrever = false; yield break; }
        textoFala.text = texto;

        int velocidadeModo = PlayerPrefs.GetInt("TextSpeedMode", 1);

        if (velocidadeModo == 3)
        {
            TerminarEscrita();
            yield break;
        }

        float cps = velocidadeModo switch
        {
            0 => 18f, // Lento
            1 => caracteresPorSegundo > 0f ? caracteresPorSegundo : 40f, // Normal
            2 => 90f, // Rápido
            _ => 40f
        };

        if (cps > 0f)
        {
            textoFala.maxVisibleCharacters = 0;
            textoFala.ForceMeshUpdate();
            int total = textoFala.textInfo.characterCount;
            float t = 0f;
            while (textoFala.maxVisibleCharacters < total)
            {
                t += Time.unscaledDeltaTime * cps;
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
        spritesLocaisAtuais = null;
        LimparEscolhas();
        EsconderTodosSprites();
        if (DialogoCanvas != null) DialogoCanvas.enabled = false;
        EmDialogo = false;
        frameFim = Time.frameCount;
        if (variaveisGlobais != null) variaveisGlobais.ResumeHover();
        AoTerminar?.Invoke();
    }
}
using System;
using System.Collections.Generic;
using UnityEngine;

public class clue : MonoBehaviour
{
    [Serializable]
    public struct SpriteObjeto
    {
        public string chave;   // ex: "esq", "dir", "npc", "daniel"
        public Sprite sprite;  // sprite usado por ESTE objeto
    }

    [Header("Diálogo deste objeto")]
    [SerializeField] private TextAsset dialogoJson;   // arrasta aqui o .json
    [SerializeField] private List<SpriteObjeto> spritesDoObjeto = new List<SpriteObjeto>();

    [Header("Som ao clicar")]
    [SerializeField] private AudioSource sfxClique;   // arrasta aqui o objeto "SFX" (serve de molde: clip, volume, mixer)

    bool isHovering = false;
    bool reading = false;

    Outline outline;
    PauseMenu pauseMenu;
    Dialog dialog;

    private void Awake()
    {
        outline = GetComponent<Outline>();
        pauseMenu = FindObjectOfType<PauseMenu>();
        dialog = FindObjectOfType<Dialog>();
    }

    private void OnEnable() { Dialog.AoTerminar += DialogoTerminou; }
    private void OnDisable() { Dialog.AoTerminar -= DialogoTerminou; }

    void Update()
    {
        if (Dialog.EmDialogo) return;

        if (isHovering && Input.GetMouseButtonDown(0))
        {
            Interaction();
        }
    }

    public void OnHover()
    {
        Debug.Log("I WAS HOVERED");
    }

    public void OnClick()
    {
        Debug.Log("I WAS CLICKED");
    }

    private void OnMouseExit()
    {
        SetOutline(false);
        isHovering = false;
    }

    private void OnMouseEnter()
    {
        if (Dialog.EmDialogo) return;

        if (pauseMenu == null || !pauseMenu.isPaused)
        {
            if (!reading)
            {
                SetOutline(true);
                isHovering = true;
            }
        }
    }

    private void Interaction()
    {
        SetOutline(false);
        isHovering = false;

        // 1) Toca o SFX primeiro, isolado de tudo o resto
        try
        {
            TocarSfx();
        }
        catch (Exception e)
        {
            Debug.LogWarning("Erro ao tocar SFX: " + e.Message);
        }

        // 2) Diálogo (mesmo que falhe, o som já tocou)
        if (dialog == null || dialogoJson == null) return;

        Dictionary<string, Sprite> mapaLocal = null;
        if (spritesDoObjeto != null && spritesDoObjeto.Count > 0)
        {
            mapaLocal = new Dictionary<string, Sprite>(StringComparer.OrdinalIgnoreCase);
            foreach (var item in spritesDoObjeto)
            {
                if (!string.IsNullOrWhiteSpace(item.chave) && item.sprite != null)
                {
                    mapaLocal[item.chave.Trim()] = item.sprite;
                }
            }
        }

        try
        {
            dialog.IniciarDialogo(dialogoJson, mapaLocal);
        }
        catch (Exception e)
        {
            Debug.LogError("Erro ao iniciar diálogo em '" + name + "': " + e);
        }
    }

    private void TocarSfx()
    {
        if (sfxClique == null || sfxClique.clip == null) return;

        // Objeto temporário que sobrevive à mudança de cena
        GameObject go = new GameObject("SFX_Temporario");
        DontDestroyOnLoad(go);

        AudioSource src = go.AddComponent<AudioSource>();
        src.clip = sfxClique.clip;
        src.outputAudioMixerGroup = sfxClique.outputAudioMixerGroup; // mantém o mixer/slider SFX
        src.volume = sfxClique.volume;
        src.pitch = sfxClique.pitch;
        src.spatialBlend = 0f;
        src.playOnAwake = false;
        src.loop = false;
        src.Play();

        // Apaga-se sozinho quando o som acabar
        float duracao = src.clip.length / Mathf.Max(0.01f, Mathf.Abs(src.pitch));
        Destroy(go, duracao + 0.1f);
    }

    private void DialogoTerminou()
    {
        reading = false;
    }

    public void UpdateReadability(bool readable)
    {
        reading = readable;
    }

    private void SetOutline(bool on)
    {
        if (outline == null) return;
        outline.enabled = on;
        outline.OutlineWidth = on ? 5 : 0;
    }
}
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

        if (dialog == null) return;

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

        dialog.IniciarDialogo(dialogoJson, mapaLocal);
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
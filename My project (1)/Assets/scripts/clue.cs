using UnityEngine;

public class clue : MonoBehaviour
{
    [Header("Diálogo deste objeto")]
    [SerializeField] private TextAsset dialogoJson;   // arrasta aqui o .json

    bool isHovering = false;
    bool reading = false;

    Outline outline;
    PauseMenu pauseMenu;
    Dialog dialog;

    private void Awake()
    {
        outline = GetComponent<Outline>();

        // O PauseMenu está no objeto do EventSystem, não neste objeto -> tem de ser FindObjectOfType
        pauseMenu = FindObjectOfType<PauseMenu>();

        dialog = FindObjectOfType<Dialog>();
    }

    private void OnEnable() { Dialog.AoTerminar += DialogoTerminou; }
    private void OnDisable() { Dialog.AoTerminar -= DialogoTerminou; }

    void Update()
    {
        if (Dialog.EmDialogo) return; // enquanto fala, não reage a cliques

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

        dialog.IniciarDialogo(dialogoJson);
    }

    private void DialogoTerminou()
    {
        reading = false; // volta a poder ser interagido
    }

    public void UpdateReadability(bool readable) // chamado pelo VariaveisGlobais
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
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogoAoIniciar : MonoBehaviour
{
    [Serializable]
    public struct SpriteObjeto
    {
        public string chave;   // ex: "esq", "dir", "npc", "daniel"
        public Sprite sprite;  // sprite usado por ESTE diálogo
    }

    [Header("Diálogo a iniciar")]
    [SerializeField] private TextAsset dialogoJson;   // arrasta aqui o .json
    [SerializeField] private List<SpriteObjeto> spritesDoObjeto = new List<SpriteObjeto>();

    [Header("Opções")]
    [SerializeField] private float atraso = 0f;       // segundos de espera antes de iniciar
    [SerializeField] private bool apenasUmaVez = true; // não repete se a cena for recarregada / objeto reativado

    private Dialog dialog;
    private bool jaIniciou = false;

    private void Awake()
    {
        dialog = FindObjectOfType<Dialog>();
    }

    private void Start()
    {
        if (apenasUmaVez && jaIniciou) return;
        StartCoroutine(IniciarComAtraso());
    }

    private IEnumerator IniciarComAtraso()
    {
        // Espera 1 frame para garantir que todos os Awake/Start já correram
        yield return null;

        if (atraso > 0f)
            yield return new WaitForSeconds(atraso);

        IniciarDialogo();
    }

    private void IniciarDialogo()
    {
        if (dialog == null)
        {
            Debug.LogWarning("DialogoAoIniciar: não foi encontrado nenhum 'Dialog' na cena.");
            return;
        }

        if (dialogoJson == null)
        {
            Debug.LogWarning("DialogoAoIniciar: falta arrastar o .json do diálogo em '" + name + "'.");
            return;
        }

        // Não interrompe um diálogo que já esteja a decorrer
        if (Dialog.EmDialogo) return;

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
            jaIniciou = true;
        }
        catch (Exception e)
        {
            Debug.LogError("Erro ao iniciar diálogo em '" + name + "': " + e);
        }
    }
}
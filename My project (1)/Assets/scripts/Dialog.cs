using TMPro;
using UnityEngine;

public class Dialog : MonoBehaviour
{
    [SerializeField] private GameObject textBoxFala;
    [SerializeField] private GameObject TextBoxNomePersonagem;
    [SerializeField] private Canvas DialogoCanvas;


    VariaveisGlobais variaveisGlobais;

    void Awake()
    {
        DialogoCanvas.enabled = false;

        variaveisGlobais = FindObjectOfType<VariaveisGlobais>();

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


     public void DialogTest()
    {

        variaveisGlobais.StopHover();

        DialogoCanvas.enabled = true;
        
        textBoxFala.GetComponent<TextMeshProUGUI>().text = "Happy Birthday DANIEL! Did you really think i'd let this day pass by quietly?";

        TextBoxNomePersonagem.GetComponent<TextMeshProUGUI>().text = "DANIEL";
    }
}

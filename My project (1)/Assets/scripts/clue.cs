using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class clue : MonoBehaviour
{
    bool isHovering = false;

    Outline outline;

    PauseMenu pauseMenu;

     Dialog dialog;


    bool reading = false;

    private void Awake()
    {
        outline = GetComponent<Outline>();    
        
        pauseMenu = GetComponent<PauseMenu>();

        dialog = FindObjectOfType<Dialog>();

    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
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
        outline.enabled = false;
        outline.OutlineWidth = 0;

        isHovering = false;

    }

    private void OnMouseEnter()
    {
        if(pauseMenu == null || !pauseMenu.isPaused)
        {
            if(!reading)
            {
                outline.enabled = true;
                outline.OutlineWidth = 5;

                isHovering = true;  
            }



        }


    }


    private void Interaction()
    {
              // reading = true;
               dialog.DialogTest();
            

    }

    public void UpdateReadability(bool readable) // -> chamado no Globais que é chamado no Dialog.cs
    {
        reading = readable;
    }

}

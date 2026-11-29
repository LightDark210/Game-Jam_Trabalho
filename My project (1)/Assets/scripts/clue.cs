using UnityEngine;

public class clue : MonoBehaviour
{
    bool isHovering = false;

    Outline outline;

    PauseMenu pauseMenu;


    private void Awake()
    {
        outline = GetComponent<Outline>();      
        
        pauseMenu = GameObject.Find("PauseMenu").GetComponent<PauseMenu>();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnMouseExit()
    {
            outline.enabled = false;
            outline.OutlineWidth = 0;

            isHovering = false;
        


    }

    private void OnMouseEnter()
    {
        if(pauseMenu.isPaused == false)
        {
            outline.enabled = true;
            outline.OutlineWidth = 5;
            isHovering = true;
        }
    }
}

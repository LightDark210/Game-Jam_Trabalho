using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PauseMenu : MonoBehaviour
{
     [SerializeField]private Canvas pauseMenu;
            
    public bool isPaused = false;


    void Awake()
    {


        if (pauseMenu != null)
        {
            pauseMenu.enabled = false;
        }
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if(Time.timeScale == 1)
            {
                Pause();
            }
            else
            {
                Unpause();
            }
        }
    }

    public void Pause()
    {
        Time.timeScale = 0;
        pauseMenu.enabled = true;
        isPaused = true;
    }

    public void Unpause()
    {
        Time.timeScale = 1;
        pauseMenu.enabled = false;
        isPaused = false;
    }
}

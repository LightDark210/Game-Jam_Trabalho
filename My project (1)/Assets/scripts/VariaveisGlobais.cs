using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.ProBuilder.MeshOperations;

public class VariaveisGlobais : MonoBehaviour
{

    public bool readingVn = false;
  
    clue clue;

    private void Awake()
    {
        clue = FindObjectOfType<clue>();
    }


    public void StopHover()
    {
        readingVn = true;

        clue.UpdateReadability(readingVn);


    }


}

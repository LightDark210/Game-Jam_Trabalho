using UnityEngine;

public class VariaveisGlobais : MonoBehaviour
{
    public bool readingVn = false;

    clue[] clues;

    private void Awake()
    {
        // TODOS os clues (antes só apanhava o primeiro)
        clues = FindObjectsOfType<clue>();
    }

    public void StopHover()
    {
        readingVn = true;
        foreach (clue c in clues) c.UpdateReadability(true);
    }

    public void ResumeHover()
    {
        readingVn = false;
        foreach (clue c in clues) c.UpdateReadability(false);
    }
}
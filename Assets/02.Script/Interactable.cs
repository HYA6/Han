using UnityEngine;

public class Interactable : MonoBehaviour
{
    private Outline outline; 
    public GameObject actionButtonUI;

    void Start()
    {
        outline = GetComponent<Outline>();
        if (outline != null) outline.enabled = false;

        if (actionButtonUI != null) actionButtonUI.SetActive(false);
    }

    void OnMouseEnter()
    {
        if (outline != null) outline.enabled = true;
    }

    void OnMouseExit()
    {
        if (outline != null) outline.enabled = false;
    }

    void OnMouseDown()
    {
        if (actionButtonUI != null)
            actionButtonUI.SetActive(true);
    }
}

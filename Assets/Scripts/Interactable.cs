using UnityEngine;

public class Interactable : MonoBehaviour
{
    public GameObject uiPanel;
    public KeyCode interactKey = KeyCode.E; // Set any key per object in Inspector

    protected virtual void Start()
    {
        if (uiPanel != null)
        {
            uiPanel.SetActive(false);
        }
    }

    public void SetPanelActive(bool islooking)
    {
        if (uiPanel != null && uiPanel.activeSelf != islooking)
        {
            uiPanel.SetActive(islooking);
        }
    }

    // Called once only on the frame the player presses this object's chosen key.
    public virtual void Interact()
    {
    }
}
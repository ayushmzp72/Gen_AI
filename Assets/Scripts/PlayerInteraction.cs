using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public Transform playerCamera;
    public float interactRange = 3f;

    private Interactable currentInteractable;

    private void Update()
    {
        Ray ray = new Ray(playerCamera.position, playerCamera.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
        {
            Interactable interactable = hit.collider.GetComponentInParent<Interactable>();

            if (interactable != null)
            {
                if (currentInteractable != interactable)
                {
                    ClearFocus();
                    currentInteractable = interactable;
                    currentInteractable.SetPanelActive(true);
                }

                // Checks whatever custom key is set on THAT specific object!
                if (Input.GetKeyDown(currentInteractable.interactKey))
                {
                    currentInteractable.Interact();
                }
                return;
            }
        }

        ClearFocus();
    }

    private void ClearFocus()
    {
        if (currentInteractable != null)
        {
            currentInteractable.SetPanelActive(false);
            currentInteractable = null;
        }
    }
}
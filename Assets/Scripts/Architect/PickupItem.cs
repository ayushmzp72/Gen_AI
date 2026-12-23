using UnityEngine;

// Put this on the Cell and on the Wire.
// Look at the item and press E to pick it up.
public class PickupItem : Interactable
{
    public string itemName = "Item";

    // Other scripts can read this, but only this script can change it
    public bool IsCollected { get; private set; }

    public override void Interact()
    {
        if (IsCollected) return;      // already picked up

        IsCollected = true;
        SetPanelActive(false);        // hide the "Press E" text
        gameObject.SetActive(false);  // hide the item: it is now in your pocket
        Debug.Log("Picked up: " + itemName);
    }
}
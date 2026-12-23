using UnityEngine;

// Keeps the Architect OFF until the player has picked up both the Cell and the Wire.
[DefaultExecutionOrder(100)]   // makes our Start() run after ArchitectChat's Start()
public class ArchitectGate : MonoBehaviour
{
    [Header("Drag these in from the Hierarchy")]
    public ArchitectChat architectChat;
    public PickupItem cell;
    public PickupItem wire;

    [Header("Status texts")]
    public string inactiveMessage = "ARCHITECT: INACTIVE";
    public string poweredMessage = "ARCHITECT: POWER RESTORED";

    bool unlocked = false;

    void Start()
    {
        // Stop here if something was not dragged in
        if (architectChat == null || cell == null || wire == null)
        {
            Debug.LogError("ArchitectGate: drag the Architect Chat, the Cell and the Wire into the Inspector!");
            enabled = false;   // switch this script off
            return;
        }

        // Start with the Architect switched off
        architectChat.SetOfflineMessage(inactiveMessage);
        architectChat.SetAvailable(false);
    }

    void Update()
    {
        if (unlocked) return;   // already done

        // Both items picked up? Switch the Architect on.
        if (cell.IsCollected && wire.IsCollected)
        {
            unlocked = true;
            architectChat.SetAvailable(true);
            architectChat.Flash(poweredMessage);
        }
    }
}

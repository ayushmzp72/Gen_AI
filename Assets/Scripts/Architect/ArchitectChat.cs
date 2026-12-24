using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Runs the chat window: opens with T, closes with Esc, sends your text to the Architect.
public class ArchitectChat : MonoBehaviour
{
    [Header("Drag these in from the Hierarchy")]
    public OllamaClient client;
    public GameObject chatPanel;
    public TMP_InputField inputField;
    public Button sendButton;
    public TextMeshProUGUI chatLog;
    public ScrollRect scrollRect;
    public TextMeshProUGUI statusText;
    public PlayerMovement playerMovement;
    public PlayerInteraction playerInteraction;

    [Header("Status text (bottom left)")]
    public bool availableAtStart = true;
    public string onlineMessage = "ARCHITECT: ONLINE   [T] talk";
    public string offlineMessage = "ARCHITECT: NO SIGNAL";

    bool isOpen = false;        // is the chat window open right now?
    public bool isAvailable = false;   // is the Architect switched on?
    bool clearInput = false;    // used to remove the "t" typed when opening

    void Start()
    {
        chatPanel.SetActive(false);
        chatLog.text = "";
        sendButton.onClick.AddListener(Send);
        inputField.onSubmit.AddListener(OnSubmit);
        SetAvailable(availableAtStart);
    }

    void Update()
    {
        // The frame after opening, remove the "t" that was typed into the box
        if (clearInput)
        {
            inputField.text = "";
            clearInput = false;
        }

        // T opens or closes the chat (but not while you are typing in the box)
        if (Input.GetKeyDown(KeyCode.T) && !inputField.isFocused)
        {
            if (isOpen) Close();
            else Open();
        }

        // Esc always closes it
        if (isOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            Close();
        }
    }

    void Open()
    {
        if (!isAvailable)
        {
            Flash(offlineMessage);   // Architect is off: just show the message
            return;
        }
        isOpen = true;
        chatPanel.SetActive(true);
        SetPlayerPaused(true);
        inputField.ActivateInputField();
        clearInput = true;
    }

    void Close()
    {
        isOpen = false;
        chatPanel.SetActive(false);
        SetPlayerPaused(false);
    }

    // true = freeze the player and show the mouse. false = give control back.
    void SetPlayerPaused(bool paused)
    {
        playerMovement.enabled = !paused;
        playerInteraction.enabled = !paused;

        if (paused)
        {
            playerMovement.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;   // stop sliding
        }

        if (paused) Cursor.lockState = CursorLockMode.None;
        else Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = paused;
    }

    // Enter key in the box
    void OnSubmit(string text)
    {
        Send();
    }

    void Send()
    {
        string text = inputField.text.Trim();
        if (text == "") return;

        if (client.IsBusy)
        {
            Flash("ARCHITECT: still thinking...");
            return;
        }

        inputField.text = "";
        AddLine("You", text, "#E8B04A");
        sendButton.interactable = false;
        statusText.text = "ARCHITECT: thinking...";
        client.Send(text, OnReply, OnError);
        inputField.ActivateInputField();
    }

    void OnReply(string reply)
    {
        AddLine("Architect", reply, "#5FE1EE");
        AnswerFinished();
    }

    void OnError(string error)
    {
        AddLine("System", "Could not reach the Architect: " + error, "#E5534B");
        AnswerFinished();
    }

    void AnswerFinished()
    {
        sendButton.interactable = true;
        ShowStatus();
    }

    // ---------- Used by ArchitectGate (Part 2) ----------

    // Switch the Architect on or off
    public void SetAvailable(bool value)
    {
        isAvailable = value;
        ShowStatus();
        if (!value && isOpen) Close();
    }

    // Change the text shown while the Architect is off
    public void SetOfflineMessage(string message)
    {
        offlineMessage = message;
        ShowStatus();
    }

    // Show a message for 3 seconds, then go back to the normal status text
    public void Flash(string message)
    {
        statusText.text = message;
        CancelInvoke("ShowStatus");
        Invoke("ShowStatus", 3f);
    }

    // Write the normal status text (online or offline)
    void ShowStatus()
    {
        if (isAvailable) statusText.text = onlineMessage;
        else statusText.text = offlineMessage;
    }

    // Add one line to the chat log, with a coloured name
    public void AddLine(string who, string text, string hexColor)
    {
        chatLog.text += "<color=" + hexColor + "><b>" + who + ":</b></color> <noparse>" + text + "</noparse>\n\n";
        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;   // scroll to the newest line
    }
}
using UnityEngine;
using TMPro;

public class KeypadDoor : Interactable
{
    [Header("Door & Code Settings")]
    public string correctCode = "472";
    public Transform doorTransform;
    public Vector3 openOffset = new Vector3(0f, 3f, 0f);
    public float openSpeed = 3f;

    [Header("Keypad UI")]
    public GameObject keypadPanel;
    public TMP_InputField codeInput;
    public TextMeshProUGUI feedbackText;

    [Header("Player Control")]
    public PlayerMovement playerMovement;
    public PlayerInteraction playerInteraction;

    private bool isUnlocked = false;
    private bool isOpen = false;
    private Vector3 closedPos;
    private Vector3 openPos;

    protected override void Start()
    {
        base.Start();

        if (doorTransform == null)
            doorTransform = transform;

        closedPos = doorTransform.position;
        openPos = closedPos + openOffset;

        if (keypadPanel != null)
            keypadPanel.SetActive(false);

        if (feedbackText != null)
            feedbackText.text = "";
    }

    public override void Interact()
    {
        if (isUnlocked) return;
        OpenKeypad();
    }

    void Update()
    {
        if (isOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseKeypad();
        }

        if (isUnlocked)
        {
            doorTransform.position = Vector3.MoveTowards(
                doorTransform.position,
                openPos,
                openSpeed * Time.deltaTime
            );
        }
    }

    public void OpenKeypad()
    {
        isOpen = true;

        if (keypadPanel != null)
            keypadPanel.SetActive(true);

        if (codeInput != null)
        {
            codeInput.text = "";
            codeInput.ActivateInputField();
        }

        if (feedbackText != null)
            feedbackText.text = "Enter 3-digit code";

        SetPlayerPaused(true);
    }

    public void CloseKeypad()
    {
        isOpen = false;

        if (keypadPanel != null)
            keypadPanel.SetActive(false);

        SetPlayerPaused(false);
    }

    public void OnCodeSubmitted(string _)
    {
        CheckCode();
    }

    public void CheckCode()
    {
        if (codeInput == null) return;

        if (codeInput.text.Trim() == correctCode)
        {
            isUnlocked = true;

            if (feedbackText != null)
                feedbackText.text = "ACCESS GRANTED";

            Invoke(nameof(CloseKeypad), 0.6f);
        }
        else
        {
            if (feedbackText != null)
                feedbackText.text = "INVALID CODE";

            codeInput.text = "";
            codeInput.ActivateInputField();
        }
    }

    private void SetPlayerPaused(bool paused)
    {
        if (playerMovement != null)
            playerMovement.enabled = !paused;

        if (playerInteraction != null)
            playerInteraction.enabled = !paused;

        if (paused && playerMovement != null)
        {
            Rigidbody rb = playerMovement.GetComponent<Rigidbody>();

            if (rb != null)
                rb.linearVelocity = Vector3.zero;
        }

        Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = paused;
    }
}

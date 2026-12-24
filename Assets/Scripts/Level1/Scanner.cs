
using UnityEngine;
using UnityEngine.UI;

public class Scanner : MonoBehaviour
{
    [Header("Raycast & Input")]
    public Transform playerCamera;
    public float scanRange = 4f;
    public float scanTime = 1f;
    public KeyCode scanKey = KeyCode.F;

    [Header("References")]
    public OllamaClient ollamaClient;
    public ArchitectChat architectChat;
    public Image scanRing;

    [Header("Scan UI")]
    public GameObject holdFPanel;

    [Header("Feedback")]
    public bool autoReplyOnScan = false;

    private float progress = 0f;
    private LabEntity currentTarget;

    void Start()
    {
        if (holdFPanel != null)
            holdFPanel.SetActive(false);

        ResetRing();
    }

    void Update()
    {
        // Architect must be activated first
        if (architectChat == null || !architectChat.isAvailable)
        {
            ResetScan();
            return;
        }

        if (playerCamera == null)
        {
            ResetScan();
            return;
        }

        Ray ray = new Ray(
            playerCamera.position,
            playerCamera.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, scanRange))
        {
            LabEntity entity =
                hit.collider.GetComponentInParent<LabEntity>();

            if (entity != null && !entity.isScanned)
            {
                if (currentTarget != entity)
                {
                    currentTarget = entity;
                    progress = 0f;
                }

                if (holdFPanel != null)
                    holdFPanel.SetActive(true);

                if (Input.GetKey(scanKey))
                {
                    progress += Time.deltaTime / scanTime;

                    if (scanRing != null)
                        scanRing.fillAmount = progress;

                    if (progress >= 1f)
                    {
                        CompleteScan(entity);
                        ResetScan();
                    }
                }
                else
                {
                    ResetRing();
                }

                return;
            }
        }

        ResetScan();
    }

    void CompleteScan(LabEntity entity)
    {
        entity.MarkScanned();

        string systemNote =
            "The player just scanned '" + entity.displayName + "'. " +
            "Exact verified data: " + entity.telemetry + " " +
            "Remind the player if relevant that you cannot open doors or enter codes yourself.";

        if (ollamaClient != null)
            ollamaClient.AddSystemNote(systemNote);

        if (architectChat != null)
        {
            architectChat.Flash("LINKED: " + entity.displayName);

            if (autoReplyOnScan &&
                ollamaClient != null &&
                !ollamaClient.IsBusy)
            {
                ollamaClient.Send(
                    "I just scanned " + entity.displayName +
                    ". Briefly tell me what it says.",

                    reply => architectChat.AddLine(
                        "Architect", reply, "#5FE1EE"
                    ),

                    err => Debug.LogWarning(
                        "Auto-scan reply failed: " + err
                    )
                );
            }
        }
    }

    void ResetScan()
    {
        progress = 0f;
        currentTarget = null;

        ResetRing();

        if (holdFPanel != null)
            holdFPanel.SetActive(false);
    }

    void ResetRing()
    {
        progress = 0f;

        if (scanRing != null)
            scanRing.fillAmount = 0f;
    }
}

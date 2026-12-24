using System.Collections;
using UnityEngine;

public class LabEntity : MonoBehaviour
{
    [Header("Identity & Ground-Truth Data")]
    public string displayName = "File";

    [TextArea(3, 6)]
    public string telemetry = "Write the exact fact or rule here.";

    public bool isScanned = false;

    [Header("Outline Feedback")]
    public Material outlineMaterial;
    public float outlineFadeDuration = 2f;

    private static readonly int AlphaID = Shader.PropertyToID("_Alpha");
    private GameObject outlineObj;

    public void MarkScanned()
    {
        if (isScanned) return;
        isScanned = true;

        if (outlineMaterial != null)
            StartCoroutine(ShowOutline());
    }

    private IEnumerator ShowOutline()
    {
        MeshFilter src = GetComponentInChildren<MeshFilter>();
        if (src == null) yield break;

        outlineObj = new GameObject("Outline");
        outlineObj.transform.SetParent(src.transform, false);
        outlineObj.AddComponent<MeshFilter>().sharedMesh = src.sharedMesh;

        var rend = outlineObj.AddComponent<MeshRenderer>();
        rend.sharedMaterial = outlineMaterial;

        var mpb = new MaterialPropertyBlock();
        float t = 0f;

        while (t < outlineFadeDuration)
        {
            t += Time.deltaTime;
            mpb.SetFloat(AlphaID, 1f - Mathf.Clamp01(t / outlineFadeDuration));
            rend.SetPropertyBlock(mpb);
            yield return null;
        }

        Destroy(outlineObj);
    }

    private void OnDestroy()
    {
        if (outlineObj != null) Destroy(outlineObj);
    }
}
using UnityEngine;

public class TestInteraction : Interactable
{
    public Color targetColor = Color.green;
    private MeshRenderer meshRenderer;

    protected override void Start()
    {
        base.Start();
        meshRenderer = GetComponentInParent<MeshRenderer>();
    }

    public override void Interact()
    {
        if (meshRenderer != null)
        {
            meshRenderer.material.color = targetColor;
        }
    }
}
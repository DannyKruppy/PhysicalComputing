
using UnityEngine;

public class FallIndicator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Settings")]
    [SerializeField] private float verticalOffset = 0.02f;

    private Transform target;

    private float groundHeight;

    // ==================================================
    // INITIALIZATION
    // ==================================================

    public void Initialize(
        Transform targetObject,
        float floorHeight,
        Color indicatorColor)
    {
        target = targetObject;

        groundHeight = floorHeight;

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.color = indicatorColor;
        }
    }

    // ==================================================
    // FOLLOW OBJECT
    // ==================================================

    private void LateUpdate()
    {
        if (target == null)
            return;

        transform.position = new Vector3(
            target.position.x,
            groundHeight + verticalOffset,
            target.position.z
        );
    }
}

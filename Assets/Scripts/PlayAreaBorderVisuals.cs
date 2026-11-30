
using UnityEngine;

[ExecuteAlways]
public class PlayAreaBorderVisuals : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BoxCollider bounds;

    [SerializeField] private Transform northBorder;
    [SerializeField] private Transform southBorder;
    [SerializeField] private Transform eastBorder;
    [SerializeField] private Transform westBorder;

    [Header("Appearance")]
    [SerializeField] private float borderThickness = 0.1f;
    [SerializeField] private float borderHeight = 0.1f;
    [SerializeField] private float verticalOffset = 0.05f;

    private void OnValidate()
    {
        UpdateBorders();
    }

    private void Update()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            UpdateBorders();
        }
#endif
    }

    private void UpdateBorders()
    {
        if (bounds == null)
            return;

        Vector3 center = bounds.center;
        Vector3 size = bounds.size;

        float halfWidth = size.x * 0.5f;
        float halfDepth = size.z * 0.5f;

        float y = center.y + verticalOffset;

        SetBorder(
            northBorder,
            new Vector3(center.x, y, center.z + halfDepth),
            new Vector3(size.x, borderHeight, borderThickness)
        );

        SetBorder(
            southBorder,
            new Vector3(center.x, y, center.z - halfDepth),
            new Vector3(size.x, borderHeight, borderThickness)
        );

        SetBorder(
            eastBorder,
            new Vector3(center.x + halfWidth, y, center.z),
            new Vector3(borderThickness, borderHeight, size.z)
        );

        SetBorder(
            westBorder,
            new Vector3(center.x - halfWidth, y, center.z),
            new Vector3(borderThickness, borderHeight, size.z)
        );
    }

    private void SetBorder(
        Transform border,
        Vector3 position,
        Vector3 scale)
    {
        if (border == null)
            return;

        border.localPosition = position;
        border.localRotation = Quaternion.identity;
        border.localScale = scale;
    }
}

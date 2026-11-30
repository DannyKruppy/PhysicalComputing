
using UnityEngine;

public class PropGameLogic : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CoconutGameManager gameManager;

    private void OnTriggerEnter(Collider other)
    {
        // Find the DroppedObject component.
        // GetComponentInParent supports child colliders.
        DroppedObject droppedObject =
            other.GetComponentInParent<DroppedObject>();

        if (droppedObject == null)
            return;

        if (gameManager == null)
            return;

        // Register the catch.
        gameManager.RegisterCatch(droppedObject.Type);

        // Remove the object and its indicator.
        droppedObject.ResolveCaught();
    }
}

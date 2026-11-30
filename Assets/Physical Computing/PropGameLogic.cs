using UnityEngine;

public class PropGameLogic : MonoBehaviour
{
    [SerializeField] CoconutGameManager gameManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bomb"))
        {
            gameManager.LoseLife();
            Destroy(other);
        }
        else if (other.CompareTag("Duck"))
        {
            gameManager.GetPoint();
            Destroy(other);
        }
    }
}

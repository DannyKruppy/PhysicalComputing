using UnityEngine;

public class CoconutGameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject duck;
    [SerializeField] private GameObject bomb;

    private const float SPAWN_RADIUS = 5f;
    private const float SPAWN_HEIGHT = 5f;

    [Header("Debug")]
    private float waveSpawnCooldown = 15f;
    [SerializeField] private float currentWaveCooldown;
    private int startingLife = 3;
    private int currentLife;

    private void Awake()
    {
        currentLife = startingLife;
        currentWaveCooldown = waveSpawnCooldown;
    }

    void Update()
    {
        currentWaveCooldown -= Time.deltaTime;

        if (currentWaveCooldown <= 0)
        {
            for (int i = 0; i < 1; i++)
            {
                float x = Random.Range(-SPAWN_RADIUS, SPAWN_RADIUS);
                float z = Random.Range(-SPAWN_RADIUS, SPAWN_RADIUS);
                Instantiate(duck, new Vector3(x, SPAWN_HEIGHT, z), Quaternion.identity);
            }

            currentWaveCooldown += waveSpawnCooldown;
        }
    }

    public void LoseLife()
    {
        currentLife -= 1;
        //end game if lives = 0 or less
    }
}

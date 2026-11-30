using UnityEngine;

public class CoconutGameManager : MonoBehaviour
{
    private const float SPAWN_RADIUS = 5f;
    private const float SPAWN_HEIGHT = 5f;

    [Header("References")]
    [SerializeField] private GameObject duck;
    [SerializeField] private GameObject bomb;
    [SerializeField] private CanvasGroup endGameUI;

    [Header("Parameters")]
    [SerializeField, Tooltip("Time in seconds.")] private float gameDuration = 120f;
    [SerializeField] private float startingWaveCooldown = 3f;
    [SerializeField] private float waveSpawnCooldown = 15f;

    [Header("Debug")]
    [SerializeField] private float currentWaveCooldown;
    private int startingLife = 3;
    private int currentLife;
    private int points;

    private void Awake()
    {
        currentLife = startingLife;
        currentWaveCooldown = startingWaveCooldown;
    }

    void Update()
    {
        if(Time.timeSinceLevelLoad > gameDuration)
        {
            EndGame();
        }

        currentWaveCooldown -= Time.deltaTime;

        if (currentWaveCooldown <= 0)
        {
            for (int i = 0; i < 1; i++)
            {
                float x = Random.Range(-SPAWN_RADIUS, SPAWN_RADIUS);
                float z = Random.Range(-SPAWN_RADIUS, SPAWN_RADIUS);
                Instantiate(duck, new Vector3(x, SPAWN_HEIGHT, z), Quaternion.identity);
            }

            for (int i = 0; i < 1; i++)
            {
                float x = Random.Range(-SPAWN_RADIUS, SPAWN_RADIUS);
                float z = Random.Range(-SPAWN_RADIUS, SPAWN_RADIUS);
                Instantiate(bomb, new Vector3(x, SPAWN_HEIGHT, z), Quaternion.identity);
            }

            currentWaveCooldown += waveSpawnCooldown;
        }
    }

    public void LoseLife()
    {
        currentLife -= 1;
        EndGame();
    }

    public void GetPoint()
    {
        points += 1;
    }

    public void EndGame()
    {
        Time.timeScale = 0f;

        endGameUI.alpha = 1;
        endGameUI.interactable = true;
    }
}

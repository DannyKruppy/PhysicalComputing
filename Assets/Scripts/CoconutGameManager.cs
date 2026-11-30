
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoconutGameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform indicatorGround;

    [SerializeField] private GameObject duckPrefab;
    [SerializeField] private GameObject bombPrefab;
    [SerializeField] private GameObject fallIndicatorPrefab;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private GameUIController uiController;

    [Header("Play Area")]
    [SerializeField] private BoxCollider playAreaBounds;
    [SerializeField] private float outOfBoundsGracePeriod = 3f;

    [Header("Spawning")]
    [SerializeField] private float spawnHeight = 5f;
    [SerializeField] private float spawnEdgePadding = 0.25f;

    [Header("Object Settings")]
    [SerializeField] private float duckFallSpeed = 2f;
    [SerializeField] private float objectLifetime = 10f;

    [Header("Wave Settings")]
    [Min(1)]
    [SerializeField] private int configuredWaveCount = 10;

    [SerializeField] private int ducksPerWave = 20;
    [SerializeField] private float minimumSpawnDelay = 0.5f;
    [SerializeField] private float maximumSpawnDelay = 2f;
    [SerializeField] private float waveBreakDelay = 6f;
    [SerializeField] private float countdownStepDuration = 1f;

    [Header("Scoring")]
    [SerializeField] private int duckScore = 100;
    [SerializeField] private int bombPenalty = 300;

    [SerializeField, Range(1, 5)]
    private int maximumChain = 5;

    [SerializeField] private float chainMultiplierStep = 0.05f;

    [Header("Indicator Colors")]
    [SerializeField] private Color duckIndicatorColor =
        new Color(1f, 0.72f, 0.1f);

    [SerializeField] private Color bombIndicatorColor = Color.red;

    [Header("Audio")]
    [SerializeField] private AudioClip objectSpawnSound;
    [SerializeField] private AudioClip duckCatchSound;
    [SerializeField] private AudioClip bombCatchSound;
    [SerializeField] private AudioClip duckMissSound;

    [Header("Runtime Information")]
    [SerializeField] private int currentWave;
    [SerializeField] private int totalWaves;
    [SerializeField] private int currentDifficulty;

    [SerializeField] private int currentScore;
    [SerializeField] private int ducksCaught;
    [SerializeField] private int bombsCaught;
    [SerializeField] private int ducksMissed;

    [SerializeField] private int ducksSpawned;
    [SerializeField] private int bombsSpawned;
    [SerializeField] private int activeObjects;

    [SerializeField] private int currentDuckChain;
    [SerializeField] private float currentMultiplier = 1f;

    private int totalDucksSpawned;
    private int totalBombsSpawned;

    private float outOfBoundsTimer;

    private bool runActive;
    private bool gameOver;
    private bool isPaused;

    private Coroutine waveRoutine;

    private readonly List<DroppedObject> liveObjects =
        new List<DroppedObject>();

    public bool IsGameOver => gameOver;
    public bool IsPaused => isPaused;

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (!runActive || gameOver)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }

        if (!isPaused)
            CheckPlayArea();
    }

    // ==================================================
    // RUN MANAGEMENT
    // ==================================================

    // Starts a run using the wave count configured in the Inspector.
    public void StartRun()
    {
        StopWaveRoutine();
        ClearLiveObjects();

        Time.timeScale = 1f;

        totalWaves = Mathf.Max(1, configuredWaveCount);

        currentWave = 1;
        currentDifficulty = 0;

        currentScore = 0;

        ducksCaught = 0;
        bombsCaught = 0;
        ducksMissed = 0;

        ducksSpawned = 0;
        bombsSpawned = 0;

        totalDucksSpawned = 0;
        totalBombsSpawned = 0;

        activeObjects = 0;

        currentDuckChain = 0;
        currentMultiplier = 1f;

        outOfBoundsTimer = 0f;

        isPaused = false;
        gameOver = false;
        runActive = true;

        UpdateHUD();

        if (uiController != null)
            uiController.ShowGameplay();

        waveRoutine = StartCoroutine(RunWaves());
    }

    // ==================================================
    // WAVE MANAGEMENT
    // ==================================================

    private IEnumerator RunWaves()
    {
        while (currentWave <= totalWaves)
        {
            if (gameOver)
                yield break;

            currentDifficulty = currentWave - 1;

            ducksSpawned = Mathf.Max(
                0,
                ducksPerWave - currentDifficulty
            );

            bombsSpawned = currentDifficulty;

            List<DroppedObject.ObjectType> waveObjects =
                new List<DroppedObject.ObjectType>();

            for (int i = 0; i < ducksSpawned; i++)
                waveObjects.Add(DroppedObject.ObjectType.Duck);

            for (int i = 0; i < bombsSpawned; i++)
                waveObjects.Add(DroppedObject.ObjectType.Bomb);

            ShuffleWave(waveObjects);

            UpdateHUD();

            // Spawn objects individually.
            for (int i = 0; i < waveObjects.Count; i++)
            {
                if (gameOver)
                    yield break;

                SpawnObject(waveObjects[i]);

                UpdateHUD();

                if (i < waveObjects.Count - 1)
                {
                    float delay = Random.Range(
                        minimumSpawnDelay,
                        maximumSpawnDelay
                    );

                    yield return new WaitForSeconds(delay);
                }
            }

            // Wait until every object is resolved.
            while (activeObjects > 0)
            {
                if (gameOver)
                    yield break;

                yield return null;
            }

            // End the game after the final wave.
            if (currentWave >= totalWaves)
            {
                EndGame();
                yield break;
            }

            yield return new WaitForSeconds(waveBreakDelay);

            if (gameOver)
                yield break;

            currentWave++;
            currentDifficulty++;

            UpdateHUD();

            // Countdown before the next wave.
            for (int i = 3; i >= 1; i--)
            {
                if (uiController != null)
                    uiController.ShowWaveAnnouncement(i.ToString());

                yield return new WaitForSeconds(countdownStepDuration);
            }

            if (uiController != null)
                uiController.ShowWaveAnnouncement("WAVE START");

            yield return new WaitForSeconds(countdownStepDuration);

            if (uiController != null)
                uiController.HideWaveAnnouncement();
        }
    }

    private void ShuffleWave(List<DroppedObject.ObjectType> objects)
    {
        for (int i = objects.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            DroppedObject.ObjectType temp = objects[i];
            objects[i] = objects[randomIndex];
            objects[randomIndex] = temp;
        }
    }

    // ==================================================
    // OBJECT SPAWNING
    // ==================================================

    private void SpawnObject(DroppedObject.ObjectType type)
    {
        GameObject prefab =
            type == DroppedObject.ObjectType.Duck
            ? duckPrefab
            : bombPrefab;

        if (prefab == null)
        {
            Debug.LogError("Missing prefab for: " + type);
            return;
        }

        if (playAreaBounds == null)
        {
            Debug.LogError("Play Area Bounds has not been assigned.");
            return;
        }

        Vector3 spawnPosition = GetRandomSpawnPosition();

        GameObject spawnedObject = Instantiate(
            prefab,
            spawnPosition,
            Quaternion.identity
        );

        DroppedObject droppedObject =
            spawnedObject.GetComponent<DroppedObject>();

        if (droppedObject == null)
        {
            Debug.LogError(
                "Prefab requires DroppedObject component."
            );

            Destroy(spawnedObject);
            return;
        }

        // Spawn the floor indicator.
        GameObject indicator = null;

        if (fallIndicatorPrefab != null)
        {
            float groundHeight = indicatorGround != null
                ? indicatorGround.position.y
                : 0f;

            Vector3 indicatorPosition = new Vector3(
                spawnPosition.x,
                groundHeight,
                spawnPosition.z
            );

            indicator = Instantiate(
                fallIndicatorPrefab,
                indicatorPosition,
                Quaternion.Euler(90f, 0f, 0f)
            );

            FallIndicator fallIndicator =
                indicator.GetComponent<FallIndicator>();

            if (fallIndicator != null)
            {
                Color indicatorColor =
                    type == DroppedObject.ObjectType.Duck
                    ? duckIndicatorColor
                    : bombIndicatorColor;

                fallIndicator.Initialize(
                    spawnedObject.transform,
                    groundHeight,
                    indicatorColor
                );
            }
        }

        droppedObject.Initialize(
            this,
            type,
            indicator,
            duckFallSpeed,
            objectLifetime
        );

        liveObjects.Add(droppedObject);
        activeObjects++;

        if (type == DroppedObject.ObjectType.Duck)
            totalDucksSpawned++;
        else
            totalBombsSpawned++;

        PlaySound(objectSpawnSound);
    }

    private Vector3 GetRandomSpawnPosition()
    {
        Transform boundsTransform = playAreaBounds.transform;

        Vector3 center = playAreaBounds.center;
        Vector3 size = playAreaBounds.size;

        float halfWidth = size.x * 0.5f;
        float halfDepth = size.z * 0.5f;

        float paddingX = Mathf.Clamp(
            spawnEdgePadding, 0f, halfWidth
        );

        float paddingZ = Mathf.Clamp(
            spawnEdgePadding, 0f, halfDepth
        );

        float randomX = Random.Range(
            center.x - halfWidth + paddingX,
            center.x + halfWidth - paddingX
        );

        float randomZ = Random.Range(
            center.z - halfDepth + paddingZ,
            center.z + halfDepth - paddingZ
        );

        Vector3 localPosition = new Vector3(
            randomX,
            center.y,
            randomZ
        );

        Vector3 worldPosition =
            boundsTransform.TransformPoint(localPosition);

        worldPosition.y = spawnHeight;

        return worldPosition;
    }

    // ==================================================
    // OBJECT LIFECYCLE
    // ==================================================

    public void RegisterObjectDespawned(DroppedObject obj)
    {
        liveObjects.Remove(obj);
        activeObjects = Mathf.Max(0, activeObjects - 1);
    }

    private void ClearLiveObjects()
    {
        for (int i = liveObjects.Count - 1; i >= 0; i--)
        {
            if (liveObjects[i] != null)
                liveObjects[i].ForceDespawn();
        }

        liveObjects.Clear();
        activeObjects = 0;
    }

    private void StopWaveRoutine()
    {
        if (waveRoutine != null)
        {
            StopCoroutine(waveRoutine);
            waveRoutine = null;
        }
    }

    // ==================================================
    // SCORING
    // ==================================================

    public void RegisterCatch(DroppedObject.ObjectType type)
    {
        if (gameOver)
            return;

        if (type == DroppedObject.ObjectType.Duck)
        {
            ducksCaught++;

            currentDuckChain = Mathf.Min(
                currentDuckChain + 1,
                maximumChain
            );

            currentMultiplier = Mathf.Min(
                1.2f,
                1f + ((currentDuckChain - 1) * chainMultiplierStep)
            );

            int earnedPoints = Mathf.RoundToInt(
                duckScore * currentMultiplier
            );

            currentScore += earnedPoints;

            PlaySound(duckCatchSound);
        }
        else
        {
            bombsCaught++;
            currentScore -= bombPenalty;

            ResetDuckChain();

            PlaySound(bombCatchSound);
        }

        UpdateHUD();
    }

    public void RegisterMissedDuck()
    {
        if (gameOver)
            return;

        ducksMissed++;

        ResetDuckChain();

        PlaySound(duckMissSound);

        UpdateHUD();
    }

    private void ResetDuckChain()
    {
        currentDuckChain = 0;
        currentMultiplier = 1f;
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }

    // ==================================================
    // PLAY AREA
    // ==================================================

    private void CheckPlayArea()
    {
        if (player == null || playAreaBounds == null)
            return;

        Vector3 localPlayerPosition =
            playAreaBounds.transform.InverseTransformPoint(
                player.position
            );

        Vector3 center = playAreaBounds.center;
        Vector3 size = playAreaBounds.size;

        bool insideX =
            Mathf.Abs(localPlayerPosition.x - center.x)
            <= size.x * 0.5f;

        bool insideZ =
            Mathf.Abs(localPlayerPosition.z - center.z)
            <= size.z * 0.5f;

        bool insidePlayArea = insideX && insideZ;

        if (insidePlayArea)
        {
            outOfBoundsTimer = 0f;
        }
        else
        {
            outOfBoundsTimer += Time.deltaTime;

            if (outOfBoundsTimer >= outOfBoundsGracePeriod)
                EndGame();
        }
    }

    // ==================================================
    // PAUSE MANAGEMENT
    // ==================================================

    public void PauseGame()
    {
        if (!runActive || gameOver || isPaused)
            return;

        isPaused = true;
        Time.timeScale = 0f;

        if (uiController != null)
            uiController.ShowPauseMenu();
    }

    public void ResumeGame()
    {
        if (!isPaused)
            return;

        isPaused = false;
        Time.timeScale = 1f;

        if (uiController != null)
            uiController.ShowGameplay();
    }

    // ==================================================
    // GAME OVER
    // ==================================================

    public void EndGame()
    {
        if (gameOver)
            return;

        gameOver = true;
        runActive = false;
        isPaused = false;

        StopWaveRoutine();
        ClearLiveObjects();

        // Easter egg: every spawned bomb caught, zero ducks caught.
        bool easterEgg =
            totalBombsSpawned > 0 &&
            bombsCaught == totalBombsSpawned &&
            ducksCaught == 0;

        if (easterEgg)
            currentScore = 9999;

        int maximumPossibleScore = CalculateMaximumScore();

        Time.timeScale = 0f;

        if (uiController != null)
        {
            uiController.ShowScorecard(
                currentScore,
                ducksCaught,
                bombsCaught,
                ducksMissed,
                maximumPossibleScore,
                easterEgg
            );
        }
    }

    private int CalculateMaximumScore()
    {
        int maximum = 0;

        for (int i = 1; i <= totalDucksSpawned; i++)
        {
            int chain = Mathf.Min(i, maximumChain);

            float multiplier = Mathf.Min(
                1.2f,
                1f + ((chain - 1) * chainMultiplierStep)
            );

            maximum += Mathf.RoundToInt(
                duckScore * multiplier
            );
        }

        return maximum;
    }

    // ==================================================
    // MENU NAVIGATION
    // ==================================================

    public void ReturnToMenu()
    {
        StopWaveRoutine();

        runActive = false;
        isPaused = false;
        gameOver = false;

        ClearLiveObjects();

        Time.timeScale = 1f;

        if (uiController != null)
            uiController.ShowMainMenu();
    }

    // ==================================================
    // HUD
    // ==================================================

    private void UpdateHUD()
    {
        if (uiController == null)
            return;

        uiController.UpdateHUD(
            currentWave,
            totalWaves,
            currentDifficulty,
            currentScore,
            currentDuckChain,
            currentMultiplier
        );
    }
}

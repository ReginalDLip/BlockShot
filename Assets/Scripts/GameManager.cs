using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using TMPro;

[System.Serializable]
public class GamePhase
{
    public string phaseName;
    public float duration = 20f;
    public float spawnInterval = 3f;
    public float enemySpeed = 5f;
    [Range(0, 1)] public float weakChance = 0.5f;
}

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI References")]
    public TMP_Text timerText;    
    public GameObject gameOverPanel; 

    [Header("Game Logic")]
    public ArenaSpawner spawner;
    public List<GamePhase> phases; 

    private float totalSurvivalTime = 0f;
    private float phaseTimer = 0f;
    private int currentPhaseIndex = 0;
    private bool isGameOver = false;

    void Awake()
    {
        if (instance == null) instance = this;
    }

    void Start()
    {
        if (phases.Count > 0) ApplyPhase(phases[0]);
    }

    void Update()
    {
        if (isGameOver) return;

        totalSurvivalTime += Time.deltaTime;
        phaseTimer += Time.deltaTime;

        int minutes = Mathf.FloorToInt(totalSurvivalTime / 60F);
        int seconds = Mathf.FloorToInt(totalSurvivalTime % 60F);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        if (currentPhaseIndex < phases.Count - 1)
        {
            if (phaseTimer >= phases[currentPhaseIndex].duration)
            {
                currentPhaseIndex++;
                phaseTimer = 0f; 
                ApplyPhase(phases[currentPhaseIndex]);
            }
        }
    }

    void ApplyPhase(GamePhase phase)
    {
        if (spawner != null)
        {
            spawner.currentSpawnInterval = phase.spawnInterval;
            spawner.currentMoveSpeed = phase.enemySpeed;
            spawner.currentWeakChance = phase.weakChance;
        }
    }

    public void TriggerGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        
     
        float previousBest = PlayerPrefs.GetFloat("BestTime", 0);
        if (totalSurvivalTime > previousBest)
        {
            PlayerPrefs.SetFloat("BestTime", totalSurvivalTime);
            PlayerPrefs.Save();
            Debug.Log("Rekor Baru Tersimpan!");
        }
      

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0; 
    }

    public void RetryGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    
    public void BackToMenu()
    {
        Time.timeScale = 1; 
        SceneManager.LoadScene("MainMenu"); 
    }
}
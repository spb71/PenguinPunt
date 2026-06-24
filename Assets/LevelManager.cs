using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Counts")]
    public int totalPenguins = 3;
    [HideInInspector] public int penguinsRemaining;
    private int totalBlocks;
    private int blocksCleared;

    [Header("UI")]
    public Text penguinsText;
    public Text blocksText;
    public GameObject winPanel;
    public GameObject losePanel;

    void Awake() { Instance = this; }

    void Start()
    {
        penguinsRemaining = totalPenguins;
        totalBlocks = GameObject.FindGameObjectsWithTag("Block").Length;
        blocksCleared = 0;
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        UpdateUI();
    }

    public void UsePenguin()
    {
        penguinsRemaining--;
        UpdateUI();
    }

    public void BlockCleared()
    {
        blocksCleared++;
        UpdateUI();
        if (blocksCleared >= totalBlocks && winPanel != null)
            winPanel.SetActive(true);
    }

    public bool HasPenguinsLeft()
    {
        return penguinsRemaining > 0;
    }

    // Called after the last penguin comes to rest
    public void CheckComplete()
    {
        // If blocks remain when penguins run out, the player loses
        if (penguinsRemaining <= 0 && blocksCleared < totalBlocks && losePanel != null)
            losePanel.SetActive(true);
    }

    void UpdateUI()
    {
        if (penguinsText != null) penguinsText.text = "Penguins: " + penguinsRemaining;
        if (blocksText != null)   blocksText.text   = "Blocks: " + (totalBlocks - blocksCleared);
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void NextLevel()
    {
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(next);
        else
            SceneManager.LoadScene(0);
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene(0);
    }
}
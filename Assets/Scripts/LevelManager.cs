using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    [Header("Level Complete UI")]
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private Button nextLevelButton;

    private int enemyCount;
    private bool levelCompleted = false;

    void Start()
    {
        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(false);
        }

        if (nextLevelButton != null)
        {
            nextLevelButton.onClick.RemoveAllListeners();
            nextLevelButton.onClick.AddListener(OnNextLevelButtonClicked);
        }

        FindAllEnemies();
    }

    void FindAllEnemies()
    {
        GameObject[] allObjects = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        enemyCount = 0;

        foreach (GameObject obj in allObjects)
        {
            if (obj.layer == LayerMask.NameToLayer("Enemy"))
            {
                if (obj.transform.parent == null || (obj.transform.parent.GetComponent<SimpleEnemy>() == null &&
                    obj.transform.parent.GetComponent<SkeletonArcher>() == null &&
                    obj.transform.parent.GetComponent<Lancer>() == null))
                {
                    if (obj.GetComponent<SimpleEnemy>() != null ||
                        obj.GetComponent<SkeletonArcher>() != null ||
                        obj.GetComponent<Lancer>() != null)
                    {
                        enemyCount++;
                    }
                }
            }
        }
    }

    public void EnemyDied()
    {
        if (levelCompleted) return;

        enemyCount--;

        if (enemyCount <= 0)
        {
            CompleteLevel();
        }
    }

    private void CompleteLevel()
    {
        if (levelCompleted) return;
        levelCompleted = true;

        AudioManager.Instance?.PlaySFX(AudioManager.Instance.levelWinClip, false);

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.saveData.currentLevelIndex = nextSceneIndex;

            if (!SaveManager.Instance.saveData.unlockedLevels.Contains(nextSceneIndex))
            {
                SaveManager.Instance.saveData.unlockedLevels.Add(nextSceneIndex);
            }

            SaveManager.Instance.SaveGame();
        }

        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
            // Interstitial между уровнями (в AdManager проверим кулдаун >= 180 сек)
            AdManager.Instance?.TryShowInterstitial();
        }
        else
        {
            LoadNextLevel();
        }
    }

    public void OnNextLevelButtonClicked()
    {
        LoadNextLevel();
    }

    void LoadNextLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            SceneManager.LoadScene(0);
        }
    }
}
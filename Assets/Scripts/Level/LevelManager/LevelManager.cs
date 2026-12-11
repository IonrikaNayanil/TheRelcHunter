using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private int chestNum;
    [SerializeField] private int gemNum;
    [SerializeField] private int enemiesNum;


    private UIController _uiController;
    private GameObject player;
    private int _chestsMaxNum;
    private int _rubyMaxNum;
    private int _enemiesMaxNum;
    public static event Action PlayerInteract;
    private void Start()
    {
        _uiController = GameObject.Find("UI").GetComponent<UIController>();
        player = GameObject.Find("NewPlayer");
        _chestsMaxNum = (GameObject.FindObjectsByType<Chest>(FindObjectsSortMode.None) == null) ? (0) : (GameObject.FindObjectsByType<Chest>(FindObjectsSortMode.None).Length);
        _rubyMaxNum = (GameObject.FindObjectsByType<Gem>(FindObjectsSortMode.None) == null) ? (0) : (GameObject.FindObjectsByType<Gem>(FindObjectsSortMode.None).Length);
        _enemiesMaxNum = (GameObject.FindObjectsByType<EnemyEntity>(FindObjectsSortMode.None) == null) ? (0) : (GameObject.FindObjectsByType<EnemyEntity>(FindObjectsSortMode.None).Length);
    }

    private void OnEnable() => NewPlayerInput.OnPlayerInteract += TryToInteract;

    private void OnDisable() => NewPlayerInput.OnPlayerInteract -= TryToInteract;

    private void TryToInteract()
    {
        PlayerInteract?.Invoke();
    }


    public void LevelRestart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToNextLevel()
    {
        int maxBuildIndex = SceneManager.sceneCountInBuildSettings - 1;
        
        if ((SceneManager.GetActiveScene().buildIndex + 1) <= maxBuildIndex)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void LevelEnded()
    {
        player.SetActive(false);
        _uiController.ShowLevelResult(chestNum, gemNum,  enemiesNum, _chestsMaxNum, _rubyMaxNum, _enemiesMaxNum);
    }

    public void SetChestNum(int num)
    {
        chestNum = num;
        ChestNumUpdate();
    }
    public void SetGemNum(int num)
    {
        gemNum = num;
        GemNumUpdate();
    }
    public void SetEnemyNum(int num)
    {
        enemiesNum = num;
        EnemiesNumUpdate();
    }


    public void AddChestNum(int num)
    {
        chestNum = ((chestNum + num) > 0) ? (chestNum + num) : 0;
        ChestNumUpdate();
    }

    public void AddGemNum(int num)
    {
        gemNum = ((gemNum + num) > 0) ? (gemNum + num) : 0;
        GemNumUpdate();
    }

    public void AddEnemiesNum(int num)
    {
        enemiesNum = ((enemiesNum + num) > 0) ? (enemiesNum + num) : 0;
        EnemiesNumUpdate();
    }

    private void ChestNumUpdate()
    {
        _uiController.ChangeChestCounter(chestNum);
    }
    private void GemNumUpdate()
    {
        _uiController.ChangeGemCounter(gemNum);
    }

    private void EnemiesNumUpdate()
    {
        _uiController.ChangeEnemyCounter(enemiesNum);
    }
}

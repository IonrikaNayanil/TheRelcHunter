using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class L1UIController : UIController
{
    TextMeshProUGUI _playerCurHealth;
    TextMeshProUGUI _playerMaxHealth;
    TextMeshProUGUI _gameOverText;
    TextMeshProUGUI _chestsText;
    TextMeshProUGUI _gemsText;
    Image _gameOverBack;
    GameObject _endLevelMenu;
    LevelManager levelManager;
    TextMeshProUGUI _menuChestsNum;
    TextMeshProUGUI _menuRubyNum;
    TextMeshProUGUI _menuEnemiesNum;
    TextMeshProUGUI _menuChestsMaxNum;
    TextMeshProUGUI _menuRubyMaxNum;
    TextMeshProUGUI _menuEnemiesMaxNum;

    private void Awake()
    {
        levelManager = GameObject.Find("LevelManager").GetComponent<LevelManager>();
        Canvas canvas = GameObject.Find("Canvas").GetComponent<Canvas>();
        _playerCurHealth = canvas.transform.Find("PlayerHP/PlayerCurHP").gameObject.GetComponent<TextMeshProUGUI>(); 
        _playerMaxHealth = canvas.transform.Find("PlayerHP/PlayerMaxHP").gameObject.GetComponent<TextMeshProUGUI>();
        _gameOverText = canvas.transform.Find("GameOverL/GameOverText").gameObject.GetComponent<TextMeshProUGUI>();
        _gameOverBack = canvas.transform.Find("GameOverL/GameOverBack").gameObject.GetComponent<Image>();
        _chestsText = canvas.transform.Find("Chest/ChestNum/ChestNumText").gameObject.GetComponent<TextMeshProUGUI>();
        _gemsText = canvas.transform.Find("Gem/GemNum/GemNumText").gameObject.GetComponent<TextMeshProUGUI>();
        _endLevelMenu = canvas.transform.Find("Menu").gameObject;
        _menuChestsNum = _endLevelMenu.transform.Find("ChestStat/ChestNumText").gameObject.GetComponent<TextMeshProUGUI>();
        _menuChestsMaxNum = _endLevelMenu.transform.Find("ChestStat/ChestMaxNumText").gameObject.GetComponent<TextMeshProUGUI>();
        _menuRubyNum = _endLevelMenu.transform.Find("RubyStat/RubyNumText").gameObject.GetComponent<TextMeshProUGUI>();
        _menuRubyMaxNum = _endLevelMenu.transform.Find("RubyStat/RubyMaxNumText").gameObject.GetComponent<TextMeshProUGUI>();
        _menuEnemiesNum = _endLevelMenu.transform.Find("EnemyStat/EnemyNumText").gameObject.GetComponent<TextMeshProUGUI>();
        _menuEnemiesMaxNum = _endLevelMenu.transform.Find("EnemyStat/EnemyMaxNumText").gameObject.GetComponent<TextMeshProUGUI>();

    }

    private void Start()
    {
        _gameOverText.alpha = 0f;
        Color backColor = _gameOverBack.color;
        backColor.a = 0f;
        _gameOverBack.color = backColor;
    }

    public override void ApplyPlayerCurrentHealth(string newHealthStr)
    {
        _playerCurHealth.text = newHealthStr;
    }

    public override void ApplyPlayerMaxHealth(string newHealthStr)
    {
        _playerMaxHealth.text = newHealthStr;
    }

    public override void ShowGameOver()
    {
        StartCoroutine(FadeRoutine(_gameOverText.alpha, 1f, 2f));

    }



    private IEnumerator FadeRoutine(float startAlpha, float targetAlpha, float duration)
    {
        float time = 0;
        Color backColor;

        while (time < duration)
        {
            time += Time.deltaTime;
            //_gameOverText.alpha = _gameOverBack.canvas.al =  Mathf.Lerp(startAlpha, targetAlpha, time / duration);
            float newAlpha = Mathf.Lerp(startAlpha, targetAlpha, time / duration);
            _gameOverText.alpha = newAlpha;
            backColor = _gameOverBack.color;
            backColor.a = newAlpha;
            _gameOverBack.color = backColor;

            yield return null; 
        }

        _gameOverText.alpha = targetAlpha;
        backColor = _gameOverBack.color;
        backColor.a = targetAlpha;
        _gameOverBack.color = backColor;
        levelManager.LevelRestart();
    }





    public override void ApplyChestNum(string newChestNum)
    {
        _chestsText.text = newChestNum;
    }

    public override void ApplyGemNum(string newGemNum)
    {
        _gemsText.text = newGemNum;
    }

    public override void ApplyEnemiesNum(string newEnemiesNum)
    {
        _menuEnemiesNum.text = newEnemiesNum;
    }

    public override void ShowLevelResult(int chestsNum, int gemNum, int enemiesNum, int chestsMaxNum, int gemMaxNum, int enemiesMaxNum)
    {
        _menuChestsNum.text = chestsNum.ToString();
        _menuChestsMaxNum.text = chestsMaxNum.ToString();
        _menuRubyNum.text = gemNum.ToString();
        _menuRubyMaxNum.text = gemMaxNum.ToString();
        _menuEnemiesNum.text = enemiesNum.ToString();
        _menuEnemiesMaxNum.text = enemiesMaxNum.ToString();
        StartCoroutine(LevelResultRoutine(1f));
    }

    private IEnumerator LevelResultRoutine(float duration)
    {
        float time = 0;

        while (time < duration)
        {
            time += Time.deltaTime;
            float newScale = Mathf.Lerp(0f, 1f, time / duration);
            _endLevelMenu.transform.localScale = new Vector3(newScale, newScale, 1f);

            yield return null;
        }
        _endLevelMenu.transform.localScale = new Vector3(1f, 1f, 1f);
    }


}

using System;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public abstract class UIController : MonoBehaviour
{
    public void ChangePlayerCurrentHealth(float newHealth)
    {
        string newHealthStr = ((int)Math.Round(newHealth, MidpointRounding.AwayFromZero)).ToString();
        ApplyPlayerCurrentHealth(newHealthStr);
    }
    public void ChangePlayerMaxHealth(float newHealth)
    {
        string newHealthStr = ((int)Math.Round(newHealth, MidpointRounding.AwayFromZero)).ToString();
        ApplyPlayerMaxHealth(newHealthStr);
    }

    public abstract void ApplyPlayerCurrentHealth(string newHealthStr);

    public abstract void ApplyPlayerMaxHealth(string newHealthStr);

    public abstract void ApplyChestNum(string newChestNum);


    public abstract void ApplyGemNum(string newGemNum);

    public abstract void ApplyEnemiesNum(string newEnemiesNum);


    public void ChangeChestCounter(int chestNum)
    {
        string newChestNum = chestNum.ToString();
        ApplyChestNum(newChestNum);
    }

    public void ChangeGemCounter(int gemNum)
    {
        string newGemNum = gemNum.ToString();
        ApplyGemNum(newGemNum);
    }

    public void ChangeEnemyCounter(int enemyNum)
    {
        string newEnemiesNum = enemyNum.ToString();
        ApplyEnemiesNum(newEnemiesNum);
    }

    public abstract void ShowGameOver();

    public abstract void ShowLevelResult(int chestsNum, int gemNum, int enemiesNum,
        int chestsMaxNum, int gemMaxNum, int enemiesMaxNum);
}

using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerProgress : MonoBehaviour
{
    public static PlayerProgress Instance { get; private set; }

    [Header("Progress Settings")]
    [SerializeField] private float startCoins = 100f;

    [Header("Experience Settings")]
    [SerializeField] private Image experienceFillImage;
    [SerializeField] private int baseExpToNextLevel = 100;
    [SerializeField] private int expIncrementPerLevel = 50;

    public float Coins { get; set; }
    public int Level { get; set; } = 1;
    public int Exp { get; set; }
    public int ExpToNextLevel => baseExpToNextLevel + (Level * expIncrementPerLevel);

    public float BaseBallProfit { get; private set; } = 0.5f;
    public float CurrentBallProfit { get; set; }
    public float IncomeMultiplier { get; set; } = 1f;

    public static event Action<int> OnLevelChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        Coins = startCoins;
        CurrentBallProfit = BaseBallProfit;
        UpdateExperienceUI();
        NotifyLevelChanged();
    }

    public void NotifyLevelChanged()
    {
        OnLevelChanged?.Invoke(Level);
    }

    public void AddCoins(float amount)
    {
        Coins += amount * IncomeMultiplier;
    }

    public bool SpendCoins(float amount)
    {
        if (Coins >= amount)
        {
            Coins -= amount;
            return true;
        }
        return false;
    }

    public void AddExp(int amount)
    {
        Exp += amount;
        UpdateExperienceUI();
        TryLevelUp();
    }

    public void IncreaseBallProfit(float amount = 0.1f)
    {
        BaseBallProfit += amount;
        CurrentBallProfit += amount;
    }

    public void IncreaseIncome(float multiplier = 0.05f)
    {
        IncomeMultiplier += multiplier;
    }

    public void AddReward(float coins, int exp)
    {
        AddCoins(coins);
        AddExp(exp);
    }

    private void TryLevelUp()
    {
        while (Exp >= ExpToNextLevel)
        {
            Exp -= ExpToNextLevel;
            Level++;
            NotifyLevelChanged();
        }
        UpdateExperienceUI();
    }

    private void UpdateExperienceUI()
    {
        if (experienceFillImage != null)
        {
            experienceFillImage.fillAmount = (float)Exp / ExpToNextLevel;
        }
    }

    public void ResetProgress()
    {
        Coins = startCoins;
        Level = 1;
        Exp = 0;
        CurrentBallProfit = BaseBallProfit;
        IncomeMultiplier = 1f;
        UpdateExperienceUI();
        NotifyLevelChanged();
    }

    public static string FormatFloat(float value)
    {
        return value.ToString("F2");
    }
}
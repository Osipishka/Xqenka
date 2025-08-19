using System;
using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    public static GameDataManager Instance { get; private set; }

    [Header("Настройки")]
    [SerializeField] private float autoSaveInterval = 30f;

    private float lastSaveTime;
    private PlayerProgress playerProgress;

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
        playerProgress = PlayerProgress.Instance;
        lastSaveTime = Time.time;
        LoadGame();
    }

    private void Update()
    {
        if (Time.time - lastSaveTime >= autoSaveInterval)
        {
            SaveGame();
            lastSaveTime = Time.time;
        }
    }

    public void SaveGame()
    {
        try
        {
            PlayerPrefs.SetFloat("Coins", playerProgress.Coins);
            PlayerPrefs.SetInt("Level", playerProgress.Level);
            PlayerPrefs.SetInt("Exp", playerProgress.Exp);
            PlayerPrefs.SetFloat("CurrentBallProfit", playerProgress.CurrentBallProfit);
            PlayerPrefs.SetFloat("IncomeMultiplier", playerProgress.IncomeMultiplier);

            FindObjectOfType<CircleManager>()?.SaveCirclesData();
            FindObjectOfType<BallSpawner>()?.SaveBallsData();
            FindObjectOfType<UpdateManager>()?.SaveUpgradePrices();

            PlayerPrefs.Save();
        }
        catch (Exception e)
        {
            Debug.LogError($"Ошибка сохранения: {e.Message}");
        }
    }

    public void LoadGame()
    {
        try
        {
            playerProgress.Coins = PlayerPrefs.GetFloat("Coins", playerProgress.Coins);
            playerProgress.Level = PlayerPrefs.GetInt("Level", playerProgress.Level);
            playerProgress.Exp = PlayerPrefs.GetInt("Exp", playerProgress.Exp);
            playerProgress.CurrentBallProfit = PlayerPrefs.GetFloat("CurrentBallProfit", playerProgress.CurrentBallProfit);
            playerProgress.IncomeMultiplier = PlayerPrefs.GetFloat("IncomeMultiplier", playerProgress.IncomeMultiplier);

            FindObjectOfType<CircleManager>()?.LoadCirclesData();
            FindObjectOfType<BallSpawner>()?.LoadBallsData();
            FindObjectOfType<UpdateManager>()?.LoadUpgradePrices();

            playerProgress.NotifyLevelChanged();

            FindObjectOfType<UpdateManager>()?.UpdateUI();
            FindObjectOfType<UpdateManager>()?.UpdateAllPricesUI();
        }
        catch (Exception e)
        {
            Debug.LogError($"Ошибка загрузки: {e.Message}");
        }
    }

    public void ResetGameData()
    {
        PlayerPrefs.DeleteAll();
        playerProgress.ResetProgress();
    }

    private void OnApplicationQuit()
    {
        SaveGame();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            SaveGame();
        }
    }
}
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpdateManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerProgress playerProgress;
    [SerializeField] private CircleManager circleManager;
    [SerializeField] private BallSpawner ballSpawner;

    [Header("UI References")]
    [SerializeField] private Button addBallButton;
    [SerializeField] private Button addCircleButton;
    [SerializeField] private Button addGapButton;
    [SerializeField] private Button ballProfitButton;
    [SerializeField] private Button incomeIncreaseButton;

    [SerializeField] private TextMeshProUGUI coinsText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI ballsText;
    [SerializeField] private TextMeshProUGUI addBallPriceText;
    [SerializeField] private TextMeshProUGUI addCirclePriceText;
    [SerializeField] private TextMeshProUGUI addGapPriceText;
    [SerializeField] private TextMeshProUGUI ballProfitPriceText;
    [SerializeField] private TextMeshProUGUI incomeIncreasePriceText;

    [Header("Upgrade Prices")]
    [SerializeField] private int addBallPrice = 50;
    [SerializeField] private int addCirclePrice = 100;
    [SerializeField] private int addGapPrice = 75;
    [SerializeField] private int ballProfitPrice = 60;
    [SerializeField] private int incomeIncreasePrice = 80;

    [Header("initialUpgrade Prices")]
    [SerializeField] private int initialAddBallPrice = 50;
    [SerializeField] private int initialAddCirclePrice = 100;
    [SerializeField] private int initialAddGapPrice = 75;
    [SerializeField] private int initialBallProfitPrice = 60;
    [SerializeField] private int initialIncomeIncreasePrice = 80;
    [Header("Settings")]
    [SerializeField] private float uiUpdateInterval = 0.2f;
    private float lastUIUpdateTime;

    private void Start()
    {
        LoadUpgradePrices();
        InitializeUI();
        UpdateAllPricesUI();
        UpdateUI();
        UpdateAllButtonStates();
    }

    public void SaveUpgradePrices()
    {
        PlayerPrefs.SetInt("AddBallPrice", addBallPrice);
        PlayerPrefs.SetInt("AddCirclePrice", addCirclePrice);
        PlayerPrefs.SetInt("AddGapPrice", addGapPrice);
        PlayerPrefs.SetInt("BallProfitPrice", ballProfitPrice);
        PlayerPrefs.SetInt("IncomeIncreasePrice", incomeIncreasePrice);
    }

    public void LoadUpgradePrices()
    {
        addBallPrice = PlayerPrefs.GetInt("AddBallPrice", initialAddBallPrice);
        addCirclePrice = PlayerPrefs.GetInt("AddCirclePrice", initialAddCirclePrice);
        addGapPrice = PlayerPrefs.GetInt("AddGapPrice", initialAddGapPrice);
        ballProfitPrice = PlayerPrefs.GetInt("BallProfitPrice", initialBallProfitPrice);
        incomeIncreasePrice = PlayerPrefs.GetInt("IncomeIncreasePrice", initialIncomeIncreasePrice);
    }

    private void Update()
    {
        if (Time.time - lastUIUpdateTime > uiUpdateInterval)
        {
            UpdateUI();
            UpdateAllButtonStates();
            lastUIUpdateTime = Time.time;
        }
    }

    private void InitializeUI()
    {
        UpdateAllPricesUI();
        UpdateUI();
        UpdateAllButtonStates();
    }

    private void UpdateAllButtonStates()
    {
        addBallButton.interactable = playerProgress.Coins >= addBallPrice;
        addCircleButton.interactable = playerProgress.Coins >= addCirclePrice &&
                                     circleManager.ActiveCirclesCount < circleManager.MaxCircles;
        addGapButton.interactable = playerProgress.Coins >= addGapPrice &&
                              circleManager.CanRemoveGap();
        ballProfitButton.interactable = playerProgress.Coins >= ballProfitPrice;
        incomeIncreaseButton.interactable = playerProgress.Coins >= incomeIncreasePrice;
    }

    public void UpdateUI()
    {
        coinsText.text = PlayerProgress.FormatFloat(playerProgress.Coins);
        levelText.text = playerProgress.Level.ToString();
        ballsText.text = $"{ballSpawner.CurrentBalls}";
    }

    public void UpdateAllPricesUI()
    {
        addBallPriceText.text = addBallPrice.ToString();
        addCirclePriceText.text = addCirclePrice.ToString();
        addGapPriceText.text = addGapPrice.ToString();
        ballProfitPriceText.text = ballProfitPrice.ToString();
        incomeIncreasePriceText.text = incomeIncreasePrice.ToString();
    }

    public void BuyAddBall()
    {
        SoundManager.Instance.PlayButtonClickSound();
        if (!playerProgress.SpendCoins(addBallPrice)) return;

        ballSpawner.IncreaseMaxBalls(1);
        addBallPrice = CalculateNewPrice(addBallPrice, 1.5f);
        UpdateAllPricesUI();
        UpdateAllButtonStates();
        SaveUpgradePrices();
    }

    public void BuyAddCircle()
    {
        SoundManager.Instance.PlayButtonClickSound();

        if (playerProgress.SpendCoins(addCirclePrice) &&
            circleManager.ActiveCirclesCount < circleManager.MaxCircles)
        {
            circleManager.AddNewCircle();
            addCirclePrice = CalculateNewPrice(addCirclePrice, 2f);
            UpdateAllPricesUI();
            UpdateAllButtonStates();
            SaveUpgradePrices();
        }
    }

    public void BuyAddGap()
    {
        SoundManager.Instance.PlayButtonClickSound();
        if (playerProgress.SpendCoins(addGapPrice))
        {
            circleManager.RemoveNextGap();
            addGapPrice = (int)(addGapPrice * 1.8f);
            UpdateAllPricesUI();
            UpdateAllButtonStates();
            SaveUpgradePrices();
        }
    }

    public void BuyBallProfit()
    {
        SoundManager.Instance.PlayButtonClickSound();
        if (!playerProgress.SpendCoins(ballProfitPrice)) return;

        playerProgress.IncreaseBallProfit(0.1f);
        ballProfitPrice = CalculateNewPrice(ballProfitPrice, 1.7f);
        UpdateAllPricesUI();
        UpdateAllButtonStates();
        SaveUpgradePrices();
    }

    public void BuyIncomeIncrease()
    {
        SoundManager.Instance.PlayButtonClickSound();
        if (!playerProgress.SpendCoins(incomeIncreasePrice)) return;

        playerProgress.IncreaseIncome(0.05f);
        incomeIncreasePrice = CalculateNewPrice(incomeIncreasePrice, 1.9f);
        UpdateAllPricesUI();
        UpdateAllButtonStates();
        SaveUpgradePrices();
    }

    private int CalculateNewPrice(int currentPrice, float multiplier)
    {
        return Mathf.RoundToInt(currentPrice * multiplier);
    }
}
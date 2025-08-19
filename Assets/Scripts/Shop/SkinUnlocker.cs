using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SkinUnlocker : MonoBehaviour
{
    public static event System.Action<string> OnSkinEquipped;

    public enum SkinType { DefaultPlayer, DefaultLevel, Unlockable }

    [Header("References")]
    public GameObject playerPrefab;
    public Image lockImage;
    public GameObject priceObject;
    public TMP_Text priceText;
    public Button buyButton;
    public Button equipButton;
    public GameObject equippedIndicator;

    [Header("Skin Settings")]
    public SkinType skinType = SkinType.Unlockable;
    public Sprite skinSprite;
    public Material skinMaterial;
    public int requiredLevel = 5;
    public int skinPrice = 100;
    public string skinId;

    private bool isUnlocked = false;

    private void Awake()
    {
        if (string.IsNullOrEmpty(skinId))
        {
            skinId = "skin_" + gameObject.name;
        }
    }

    private void Start()
    {
        if (skinType != SkinType.Unlockable)
        {
            isUnlocked = true;
            if (skinType == SkinType.DefaultLevel && PlayerProgress.Instance.Level >= requiredLevel)
            {
                EquipSkin();
            }
        }
        else
        {
            LoadSkinState();
        }

        UpdateUI();

        buyButton.onClick.AddListener(BuySkin);
        equipButton.onClick.AddListener(EquipSkin);

        PlayerProgress.OnLevelChanged += HandleLevelChanged;
        OnSkinEquipped += HandleSkinEquipped;
    }

    private void Update()
    {
        if (skinType == SkinType.Unlockable && !isUnlocked && PlayerProgress.Instance.Level >= requiredLevel)
        {
            UpdateBuyButtonState();
        }
    }

    private void OnDestroy()
    {
        PlayerProgress.OnLevelChanged -= HandleLevelChanged;
        OnSkinEquipped -= HandleSkinEquipped;
    }

    private void HandleSkinEquipped(string equippedSkinId)
    {
        if (equippedSkinId != skinId && isUnlocked)
        {
            equipButton.interactable = true;
            if (equippedIndicator != null)
                equippedIndicator.SetActive(false);
        }
    }

    private void LoadSkinState()
    {
        isUnlocked = PlayerPrefs.GetInt("SkinUnlocked_" + skinId, 0) == 1;
    }

    private void HandleLevelChanged(int newLevel)
    {
        if (skinType == SkinType.DefaultLevel && newLevel >= requiredLevel)
        {
            EquipSkin();
        }
        UpdateUI();
    }

    private void UpdateUI()
    {
        bool levelReached = PlayerProgress.Instance.Level >= requiredLevel;

        if (skinType != SkinType.Unlockable)
        {
            lockImage.gameObject.SetActive(false);
            priceObject.SetActive(false);
            buyButton.gameObject.SetActive(false);
            equipButton.gameObject.SetActive(true);

            bool isEquipped = PlayerPrefs.GetString("SelectedPlayerSkin", "") == skinId;
            equipButton.interactable = !isEquipped || skinType == SkinType.DefaultLevel;
            if (equippedIndicator != null)
                equippedIndicator.SetActive(isEquipped);

            return;
        }

        if (isUnlocked)
        {
            lockImage.gameObject.SetActive(false);
            priceObject.SetActive(false);
            buyButton.gameObject.SetActive(false);
            equipButton.gameObject.SetActive(true);

            bool isEquipped = PlayerPrefs.GetString("SelectedPlayerSkin", "") == skinId;
            equipButton.interactable = !isEquipped;
            if (equippedIndicator != null)
                equippedIndicator.SetActive(isEquipped);
        }
        else if (levelReached)
        {
            lockImage.gameObject.SetActive(false);
            priceObject.SetActive(true);
            priceText.text = skinPrice.ToString();
            UpdateBuyButtonState();
            equipButton.gameObject.SetActive(false);
            if (equippedIndicator != null)
                equippedIndicator.SetActive(false);
        }
        else
        {
            lockImage.gameObject.SetActive(true);
            priceObject.SetActive(false);
            buyButton.gameObject.SetActive(false);
            equipButton.gameObject.SetActive(false);
            if (equippedIndicator != null)
                equippedIndicator.SetActive(false);
        }
    }

    private void UpdateBuyButtonState()
    {
        bool canAfford = PlayerProgress.Instance.Coins >= skinPrice;
        buyButton.gameObject.SetActive(canAfford);
        buyButton.interactable = canAfford;
    }

    public void BuySkin()
    {
        if (skinType != SkinType.Unlockable || isUnlocked) return;

        SoundManager.Instance.PlayPurchaseSound();
        if (PlayerProgress.Instance.SpendCoins(skinPrice))
        {
            isUnlocked = true;
            PlayerPrefs.SetInt("SkinUnlocked_" + skinId, 1);
            PlayerPrefs.Save();
            UpdateUI();
            EquipSkin();
        }
    }

    public void EquipSkin()
    {
        SoundManager.Instance.PlayEquipSound();
        ApplyPlayerSkin();

        PlayerPrefs.SetString("SelectedPlayerSkin", skinId);
        PlayerPrefs.Save();

        OnSkinEquipped?.Invoke(skinId);
        UpdateUI();
    }

    private void ApplyPlayerSkin()
    {
        if (playerPrefab == null || skinSprite == null) return;

        SpriteRenderer playerRenderer = playerPrefab.GetComponentInChildren<SpriteRenderer>();
        if (playerRenderer != null)
        {
            playerRenderer.sprite = skinSprite;
            if (skinMaterial != null)
            {
                playerRenderer.material = skinMaterial;
            }
        }
    }
}
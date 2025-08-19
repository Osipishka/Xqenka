using UnityEngine;
using System.Collections.Generic;

public class CircleManager : MonoBehaviour
{
    [Header("Настройки колец")]
    [SerializeField] private GameObject circlePrefab;
    [SerializeField] private int initialCircles = 1;
    [SerializeField] private int maxCircles = 3;
    [SerializeField] private float sizeIncreasePerCircle = 0.2f;
    [SerializeField] private float initialSizeMultiplier = 0.3f;

    [Header("Настройки скинов")]
    [SerializeField] private List<Sprite> circleSkins = new List<Sprite>();
    [SerializeField] private string circleTag = "Circle";

    [Header("Настройки промежутков")]
    [SerializeField] private int[] gapIndices = new int[2];

    private List<List<Transform>> circleElements = new List<List<Transform>>();
    private int currentCircleIndex = 0;
    private int currentGapIndex = 0;
    private float currentSizeMultiplier = 0.3f;
    private int currentSkinIndex = 0;

    private void Start()
    {
        currentSizeMultiplier = initialSizeMultiplier;
        ClearAllCircles();

        if (!PlayerPrefs.HasKey("ActiveCirclesCount"))
        {
            CreateSingleCircle();
        }
        else
        {
            LoadCirclesData();
        }

        LoadSavedSkin();
    }

    private void CreateSingleCircle()
    {
        GameObject newCircle = Instantiate(circlePrefab, transform);
        newCircle.name = "Circle_" + circleElements.Count;
        newCircle.tag = circleTag;
        newCircle.transform.localScale = Vector3.one * initialSizeMultiplier;
        ApplySkinToCircle(newCircle);

        List<Transform> elements = new List<Transform>();
        foreach (Transform child in newCircle.transform)
        {
            if (child != newCircle.transform)
            {
                elements.Add(child);
            }
        }
        circleElements.Add(elements);
    }

    private void ClearAllCircles()
    {
        var allCircles = GameObject.FindGameObjectsWithTag(circleTag);
        foreach (var circle in allCircles)
        {
            if (circle != null) Destroy(circle);
        }
        circleElements.Clear();
        currentSizeMultiplier = initialSizeMultiplier;
    }

    public void AddNewCircle()
    {
        if (circleElements.Count >= maxCircles) return;

        currentSizeMultiplier += sizeIncreasePerCircle;
        GameObject newCircle = Instantiate(circlePrefab, transform);
        newCircle.transform.localScale = Vector3.one * currentSizeMultiplier;

        ApplySkinToCircle(newCircle);

        List<Transform> elements = new List<Transform>();
        foreach (Transform child in newCircle.transform)
        {
            if (child != newCircle.transform)
            {
                elements.Add(child);
            }
        }
        circleElements.Add(elements);

        SaveCirclesData();
    }

    public void SaveCirclesData()
    {
        PlayerPrefs.SetInt("ActiveCirclesCount", circleElements.Count);
        PlayerPrefs.SetFloat("CurrentSizeMultiplier", currentSizeMultiplier);

        for (int i = 0; i < circleElements.Count; i++)
        {
            for (int j = 0; j < circleElements[i].Count; j++)
            {
                PlayerPrefs.SetInt($"Circle_{i}_Element_{j}_Active", circleElements[i][j] != null ? 1 : 0);
            }
        }
        PlayerPrefs.Save();
    }

    public void LoadCirclesData()
    {
        ClearAllCircles();

        int loadedCirclesCount = Mathf.Clamp(
            PlayerPrefs.GetInt("ActiveCirclesCount", initialCircles),
            initialCircles,
            maxCircles
        );

        currentSizeMultiplier = PlayerPrefs.GetFloat("CurrentSizeMultiplier", initialSizeMultiplier);

        float tempSize = initialSizeMultiplier;
        for (int i = 0; i < loadedCirclesCount; i++)
        {
            GameObject newCircle = Instantiate(circlePrefab, transform);
            newCircle.tag = circleTag;

            if (i == 0)
            {
                newCircle.transform.localScale = Vector3.one * initialSizeMultiplier;
            }
            else
            {
                tempSize += sizeIncreasePerCircle;
                newCircle.transform.localScale = Vector3.one * tempSize;
            }

            ApplySkinToCircle(newCircle);

            List<Transform> elements = new List<Transform>();
            int elementIndex = 0;
            foreach (Transform child in newCircle.transform)
            {
                if (child != newCircle.transform)
                {
                    int isActive = PlayerPrefs.GetInt($"Circle_{i}_Element_{elementIndex}_Active", 1);
                    if (isActive == 0)
                    {
                        Destroy(child.gameObject);
                        elements.Add(null);
                    }
                    else
                    {
                        elements.Add(child);
                    }
                    elementIndex++;
                }
            }
            circleElements.Add(elements);
        }

        currentSizeMultiplier = tempSize;
    }

    public void ApplySkin(int skinIndex)
    {
        if (skinIndex < 0 || skinIndex >= circleSkins.Count)
        {
            return;
        }

        currentSkinIndex = skinIndex;
        PlayerPrefs.SetInt("CurrentCircleSkin", skinIndex);
        PlayerPrefs.Save();

        RefreshAllCirclesSkin();
    }

    private void LoadSavedSkin()
    {
        if (PlayerPrefs.HasKey("CurrentCircleSkin"))
        {
            currentSkinIndex = PlayerPrefs.GetInt("CurrentCircleSkin");
            RefreshAllCirclesSkin();
        }
    }

    private void RefreshAllCirclesSkin()
    {
        GameObject[] circles = GameObject.FindGameObjectsWithTag(circleTag);
        foreach (GameObject circle in circles)
        {
            ApplySkinToCircle(circle);
        }
    }

    private void ApplySkinToCircle(GameObject circle)
    {
        if (circleSkins.Count == 0 || currentSkinIndex >= circleSkins.Count)
            return;

        Sprite newSprite = circleSkins[currentSkinIndex];
        Transform circleTransform = circle.transform;

        for (int i = 0; i < circleTransform.childCount; i++)
        {
            Transform segment = circleTransform.GetChild(i);
            SpriteRenderer renderer = segment.GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                renderer.sprite = newSprite;
            }
        }
    }

    public void RemoveNextGap()
    {
        if (circleElements.Count == 0) return;

        bool gapFound = false;
        int startCircleIndex = currentCircleIndex;

        do
        {
            foreach (int gapIndex in gapIndices)
            {
                if (gapIndex < circleElements[currentCircleIndex].Count &&
                    circleElements[currentCircleIndex][gapIndex] != null)
                {
                    Destroy(circleElements[currentCircleIndex][gapIndex].gameObject);
                    circleElements[currentCircleIndex][gapIndex] = null;
                    gapFound = true;
                    SaveCirclesData();
                    break;
                }
            }

            if (!gapFound)
            {
                currentCircleIndex = (currentCircleIndex + 1) % circleElements.Count;
            }
        }
        while (!gapFound && currentCircleIndex != startCircleIndex);

        currentGapIndex = (currentGapIndex + 1) % gapIndices.Length;
    }

    public bool CanRemoveGap()
    {
        if (circleElements.Count == 0) return false;

        for (int i = 0; i < circleElements.Count; i++)
        {
            int circleToCheck = (currentCircleIndex + i) % circleElements.Count;

            foreach (int gapIndex in gapIndices)
            {
                if (gapIndex < circleElements[circleToCheck].Count &&
                    circleElements[circleToCheck][gapIndex] != null)
                {
                    return true;
                }
            }
        }

        return false;
    }

    public int GetMaxGapsPerCircle()
    {
        return gapIndices.Length;
    }

    public int GetRemainingGapsInCurrentCircle()
    {
        if (circleElements.Count == 0) return 0;

        int remaining = 0;
        foreach (int gapIndex in gapIndices)
        {
            if (gapIndex < circleElements[currentCircleIndex].Count &&
                circleElements[currentCircleIndex][gapIndex] != null)
            {
                remaining++;
            }
        }

        return remaining;
    }

    public int MaxCircles => maxCircles;
    public int ActiveCirclesCount => circleElements.Count;
}
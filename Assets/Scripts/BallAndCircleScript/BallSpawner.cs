using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class BallSpawner : MonoBehaviour
{
    [Header("Основные настройки")]
    [SerializeField] private GameObject ballPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private TextMeshProUGUI ballsCounterText;
    [SerializeField] private int maxBalls = 10;
    [SerializeField] private int initialMaxBalls = 10;
    [SerializeField] private LayerMask touchBlockingLayers;
    [SerializeField] private Color ballColor = Color.white;

    private List<GameObject> activeBalls = new List<GameObject>();
    internal int currentBalls;

    private void Start()
    {
        LoadBallsData();
        currentBalls = maxBalls;
        UpdateBallsCounter();
    }

    private void Update()
    {
        if (currentBalls <= 0) return;

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            if (touch.phase == TouchPhase.Began)
            {
                if (!IsPointerOverUIObject(touch.position))
                {
                    SpawnBall();
                }
            }
        }
    }

    private bool IsPointerOverUIObject(Vector2 touchPosition)
    {
        Ray ray = Camera.main.ScreenPointToRay(touchPosition);
        RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction, Mathf.Infinity, touchBlockingLayers);
        return hit.collider != null;
    }

    private void SpawnBall()
    {
        GameObject ball = Instantiate(ballPrefab, spawnPoint.position, Quaternion.identity);
        ball.GetComponent<Renderer>().material.color = ballColor;
        activeBalls.Add(ball);
        currentBalls--;
        UpdateBallsCounter();
    }

    public void UpdateBallsCounter()
    {
        ballsCounterText.text = $"{currentBalls}";
    }

    public void AddBalls(int amount)
    {
        currentBalls = Mathf.Min(currentBalls + amount, maxBalls);
        UpdateBallsCounter();
    }

    public void IncreaseMaxBalls(int amount)
    {
        maxBalls += amount;
        currentBalls += amount;
        UpdateBallsCounter();
        SaveBallsData();
    }

    public void SetBallColor(Color color)
    {
        ballColor = color;
        foreach (var ball in activeBalls)
        {
            if (ball != null)
            {
                ball.GetComponent<Renderer>().material.color = color;
            }
        }
    }

    public void RemoveBall(GameObject ball)
    {
        activeBalls.Remove(ball);
    }

    public void LoadBallsData()
    {
        maxBalls = PlayerPrefs.GetInt("MaxBalls", initialMaxBalls);
    }

    public void SaveBallsData()
    {
        PlayerPrefs.SetInt("MaxBalls", maxBalls);
    }

    public int CurrentBalls => currentBalls;
    public int MaxBalls => maxBalls;
}
using UnityEngine;

public class BouncingBall : MonoBehaviour
{
    [Header("Movement Settings")]
    public float baseSpeed = 5f;
    public float bounceForce = 7f;
    public float speedVariation = 0.5f;
    public float minBounceForce = 5f;

    [Header("Color Settings")]
    public int maxBounces = 20;
    public int bouncesPerValueIncrease = 2;
    private int _bounceCount = 0;
    private SpriteRenderer _spriteRenderer;

    [Header("Earning Settings")]
    public float baseValue = 0.5f;
    public float valueIncrease = 0.1f;
    private float _currentValue;

    [Header("Trail Settings")]
    [SerializeField] private float trailWidth = 0.2f;
    [SerializeField] private float trailTime = 0.3f;
    [SerializeField] private Gradient trailColorGradient;

    private TrailRenderer trail;
    private Material trailMaterial;

    private Vector2 _direction;
    private Rigidbody2D _rb;
    private float _currentSpeed;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        _spriteRenderer.color = Color.white;
        _direction = Random.insideUnitCircle.normalized;
        _currentSpeed = baseSpeed + Random.Range(-speedVariation, speedVariation);
        _rb.velocity = _direction * _currentSpeed;
        _currentValue = baseValue;

        CreateTrail();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision == null || collision.contacts == null || collision.contacts.Length == 0)
            return;
        SoundManager.Instance.PlayBounceSound();
        Vector2 normal = collision.contacts[0].normal;
        _direction = Vector2.Reflect(_direction, normal).normalized;
        float angleVariation = Random.Range(-0.1f, 0.1f);
        _direction = Quaternion.Euler(0, 0, angleVariation * Mathf.Rad2Deg) * _direction;
        _currentSpeed = Mathf.Max(minBounceForce, bounceForce + Random.Range(-speedVariation, speedVariation));

        if (_rb != null)
        {
            _rb.velocity = _direction * _currentSpeed;
        }

        _bounceCount++;
        UpdateColor();

        if (_bounceCount % bouncesPerValueIncrease == 0)
        {
            _currentValue += valueIncrease;
        }
    }

    private void CreateTrail()
    {
        GameObject trailObject = new GameObject("BallTrail");
        trailObject.transform.SetParent(transform);
        trailObject.transform.localPosition = Vector3.zero;

        trail = trailObject.AddComponent<TrailRenderer>();

        trailMaterial = new Material(Shader.Find("Sprites/Default"));
        trail.material = trailMaterial;

        trail.widthCurve = AnimationCurve.Linear(0, trailWidth, 1, 0);
        trail.time = trailTime;
        trail.minVertexDistance = 0.05f;
        trail.autodestruct = false;

        UpdateTrailColor(_spriteRenderer.color);
    }

    void UpdateColor()
    {
        if (_spriteRenderer == null) return;

        Color newColor = CalculateCurrentColor();
        _spriteRenderer.color = newColor;
        UpdateTrailColor(newColor);
    }

    private Color CalculateCurrentColor()
    {
        float t = Mathf.Clamp01((float)_bounceCount / maxBounces);
        if (t < 0.5f)
        {
            float tGreen = t * 2f;
            return Color.Lerp(Color.white, Color.green, tGreen);
        }
        else
        {
            float tBlue = (t - 0.5f) * 2f;
            return Color.Lerp(Color.green, Color.cyan, tBlue);
        }
    }

    private void UpdateTrailColor(Color color)
    {
        if (trail == null) return;

        Gradient newGradient = new Gradient();
        newGradient.SetKeys(
            new GradientColorKey[] { new GradientColorKey(color, 0f) },
            new GradientAlphaKey[] {
                new GradientAlphaKey(0.4f, 0f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        trail.colorGradient = newGradient;
    }

    void OnDestroy()
    {
        if (trail != null && trail.gameObject != null)
        {
            Destroy(trail.gameObject);
        }
    }

    public float GetBallValue()
    {
        return _currentValue;
    }

    public Color GetColor()
    {
        return _spriteRenderer.color;
    }
}
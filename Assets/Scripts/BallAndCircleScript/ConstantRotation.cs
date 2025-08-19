using UnityEngine;

public class ConstantRotation : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private Vector3 rotationAxis = Vector3.forward;
    [SerializeField] private bool randomizeDirection = false;

    private void Start()
    {
        if (randomizeDirection && Random.value > 0.5f)
        {
            rotationSpeed *= -1;
        }
    }

    private void Update()
    {
        transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime);
    }

    public void SetRotationSpeed(float speed)
    {
        rotationSpeed = speed;
    }

    public void SetRotationAxis(Vector3 axis)
    {
        rotationAxis = axis.normalized;
    }

    public void ReverseDirection()
    {
        rotationSpeed *= -1;
    }
}
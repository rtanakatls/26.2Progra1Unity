using UnityEngine;

public class Enemy3 : MonoBehaviour
{
    private Rigidbody rb;
    private float speed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        GameManager2.Instance.OnProgressionChanged += Execute;
    }

    public void Execute(int progression)
    {
        speed = progression;
    }

    private void Update()
    {
        rb.linearVelocity = Vector3.forward * speed;
    }

    private void OnDestroy()
    {
        GameManager2.Instance.OnProgressionChanged -= Execute;
    }
}

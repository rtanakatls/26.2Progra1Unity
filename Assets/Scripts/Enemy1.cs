using UnityEngine;

public class Enemy1 : MonoBehaviour,IObserver
{
    private Rigidbody rb;
    private float speed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        GameManager.Instance.Attach(this);
    }

    public void Execute(ISubject subject)
    {
        if(subject is GameManager gameManager)
        {
            speed = gameManager.Progression;
        }
    }

    private void Update()
    {
        rb.linearVelocity=Vector3.forward * speed;
    }

}

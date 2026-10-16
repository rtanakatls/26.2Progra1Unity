using System;
using System.Collections.Generic;
using UnityEngine;

public class GameManager2 : MonoBehaviour
{
    private static GameManager2 instance;

    public event Action<int> OnProgressionChanged;

    private float timer;
    private int progression;
    public static GameManager2 Instance
    {
        get
        {
            return instance;
        }
    }

    private void Awake()
    {
        instance = this;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= progression)
        {
            progression++;
            OnProgressionChanged?.Invoke(progression);
        }
    }
}

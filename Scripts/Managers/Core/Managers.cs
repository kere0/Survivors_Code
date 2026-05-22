using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Managers : MonoBehaviour
{
    public static Managers Instance;
    private readonly PoolManager poolManager = new PoolManager();
    private readonly ResourceManager resourceManager = new ResourceManager();
    private readonly DataManager dataManager = new DataManager();
    private readonly CSVLoader csvLoader = new CSVLoader();
    private readonly InputManager inputManager = new InputManager();
    public static PoolManager Pool => Instance.poolManager;
    public static ResourceManager Resource => Instance.resourceManager;
    public static DataManager Data => Instance.dataManager;
    public static CSVLoader CSVLoader => Instance.csvLoader;
    public static InputManager InputManager => Instance.inputManager;
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        inputManager.Start();
    }
    public void Clear()
    {
        poolManager.Clear();
    }
}
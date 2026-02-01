using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
//using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;

    public static GameManager Inst
    {
        get
        {
            return instance;
        }
    }


    StageManager stageManager;
    public StageManager stageMan  => stageManager;

    GoldManager goldManager;
    public GoldManager goldMan => goldManager;

    UnitManager unitManager;
    public UnitManager unitMan => unitManager;

    UpgradeManager upgradeManager;
    public UpgradeManager upgradeMan => upgradeManager;

    FoodManager foodManager;
    public FoodManager foodMan => foodManager;

    DataManager dataManager;
    public DataManager dataMan => dataManager;

    AudioManager audioManager;
    public AudioManager audioMan => audioManager;




    public SaveData saveData;
    private bool isLoaded = false;


    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            Initialize();

        }
        else
        {
            if(instance != this)
            {
                Destroy(gameObject);
            }
            
        }
    }

    private void Initialize()
    {
        stageManager = GetComponentInChildren<StageManager>();
        goldManager = GetComponentInChildren<GoldManager>();
        unitManager = GetComponentInChildren<UnitManager>();
        upgradeManager = GetComponentInChildren<UpgradeManager>();
        foodManager = GetComponentInChildren<FoodManager>();
        dataManager = GetComponentInChildren<DataManager>();
        audioManager = GetComponentInChildren<AudioManager>();

        if (stageManager == null || goldManager == null || unitManager == null ||
       upgradeManager == null || foodManager == null || dataManager == null)
        {
            Debug.LogError("One or more managers are missing from GameManager.");
        }



        dataManager.Initialize();

        if (dataManager != null && !isLoaded)
        {
            LoadGame();
            isLoaded = true;
        }

        InitializeManagers();

    }

    // 세이브 데이터 로드
    public void LoadGame()
    {
        saveData = dataManager.ReturnSave();
        stageManager.clearStage = saveData.stgClear;
        unitManager.UnitUnlock = saveData.unitUnlock;
        upgradeManager.playerLv = saveData.playerLv;
        upgradeManager.currentJob = saveData.job;
        foodManager.foodSpdLv = saveData.foodSpdLv;
        foodManager.foodMaxLv = saveData.foodMaxLv;
        unitManager.unitLv = saveData.unitLv.ToList();
        goldManager.Gold = saveData.gold;
        audioManager.bgmVolume = saveData.bgmVolume;
        audioManager.sfxVolume = saveData.sfxVolume;
    }


    public void InitializeManagers()
    {
        unitManager.Initialize();
        upgradeManager.Initialize();
        goldManager.Initialize();
        foodManager.Initialize();
        
        stageManager.Initialize();
    }


   




}


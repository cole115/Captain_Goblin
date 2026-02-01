using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayManager : MonoBehaviour
{
    [HideInInspector]
    public InGameFood inGameFood;
    InGameGold inGameGold;
    InGameScreen inGameScreen;
    public BackgroundChange backChange;
    public GameObject timeUpText;
    public GameObject playerButtons;
    public GameObject staminaGuage;


    [Header("Player")]
    //플레이어 소환
    public GameObject player_Normal;
    public GameObject player_Warrior;
    public GameObject player_Archer;
    public GameObject player_Magician;

    public GameObject playerSpawnPoint;

    [Header("Boss")]
    public GameObject boss_Colosseum;
    public GameObject boss_Forest;
    public GameObject boss_Outpost;
    public GameObject boss_Border;

    public GameObject bossSpawnPoint;


    public GameObject enemyBase;

    // 승패 관련 변수
    public int playerHealth = 100;
    public int baseHealth = 100;
    public float gameTimer;


    [Header("UI")]
    public TextMeshProUGUI TimerText; // 타이머를 표시할 UI 텍스트
    public GameObject bossHpBar;


    public int currStage;
    public Area currArea;

    public bool isStagePlay;
    private bool timeUp;

    //// 유닛 소환 관련 변수
    //public GameObject[] unitPrefabs;
    //public int[] unitFoodCosts;

    public bool isGameLose = false;
    public bool isGameWin = false;





    private void Awake()
    {
        gameTimer = 300.0f;

        inGameFood = GetComponentInChildren<InGameFood>();
        inGameGold = GetComponentInChildren<InGameGold>();
        inGameScreen = GetComponentInChildren<InGameScreen>();
        isStagePlay = true;

        isGameLose = false;
        isGameWin = false;
    }



    private void Start()
    {
        StageStart();
        UpdateTimerUI();
        
    }


    private void StageStart()
    {
        currStage = GameManager.Inst.stageMan.currentStage;
        currArea = GameManager.Inst.stageMan.currentArea;

        currStage = 20;
        currArea = Area.Border;


        GameManager.Inst.audioMan.ChangeBgm(currArea);

        backChange.ChangeBackground(currArea);
        //Debug.Log($"현재 스테이지 : {currStage}");

        inGameGold.currStage = this.currStage;
        inGameGold.InitInGameGold();


        inGameFood.food = 0;
        //inGameFood.foodIncTimer = inGameFood.foodIncInterval;

        

        SummonPlayer();
        SummonBaseOrBoss();
    }

    



    private void SummonPlayer()
    {
        GameObject player = new();
        Job currentJob = GameManager.Inst.upgradeMan.currentJob;

        playerButtons.GetComponent<ActiveJobBtns>().TurnJobBtnsOn(currentJob);
        staminaGuage.SetActive(false);

        switch(currentJob)
        {
            case (Job.Normal):
                player = Instantiate(player_Normal, playerSpawnPoint.transform.position, Quaternion.Euler(0, 180, 0));
                break;
            case (Job.Warrior):
                player = Instantiate(player_Warrior, playerSpawnPoint.transform.position, Quaternion.Euler(0, 180, 0));
                break;
            case(Job.Archer):
                player = Instantiate(player_Archer, playerSpawnPoint.transform.position, Quaternion.Euler(0, 180, 0));
                staminaGuage.SetActive(true);
                break;
            case (Job.Magician):
                player = Instantiate(player_Magician, playerSpawnPoint.transform.position, Quaternion.Euler(0, 180, 0));
                break;

        }
        Camera.main.GetComponent<MainCamera>().target = player;
    }

    private void SummonBaseOrBoss()
    {
        EnemyBase baseScript = enemyBase.GetComponent<EnemyBase>();

        if(currStage%5 !=0)
        {
            //bossHpBar.SetActive(true);  
            baseScript.InitBaseHp(currStage);
        }
        else
        {
            GameObject boss = new();
            bossHpBar.SetActive(true);  // 가능하면 나중에 보스용 체력바를 따로 만들기

            enemyBase.SetActive(false);
            if (currStage >= 1 && currStage <= 5)
                boss = Instantiate(boss_Colosseum, bossSpawnPoint.transform.position, Quaternion.identity);
            else if(currStage >= 6 && currStage <= 10)
                boss = Instantiate(boss_Forest, bossSpawnPoint.transform.position, Quaternion.identity);
            else if (currStage >= 11 && currStage <= 15)
                boss = Instantiate(boss_Outpost, bossSpawnPoint.transform.position, Quaternion.identity);
            else if (currStage >= 16 && currStage <= 20)
                boss = Instantiate(boss_Border, bossSpawnPoint.transform.position, Quaternion.identity);

            IEnemyBoss bossInterface = boss.transform.GetComponentInChildren<IEnemyBoss>();
            bossInterface.SetHpBar();
        }
    }






    void Update()
    {
        if (isGameLose)
        {
            isGameLose = false;
            var script = FindObjectOfType<Player_Normal>();

            if (script != null)
            {
                script.footStepAudioSource.Stop();
            }                
            else
                Debug.LogWarning("Player Manager에서 플레이어 스크립트 찾지 못함");

            GameManager.Inst.audioMan.bgmSource.Stop();
            //GameManager.Inst.audioMan.ClearAllAudioObjects();
            inGameScreen.OpenLoseScreen();
            return;

        }

        if(isGameWin)
        {
            isGameWin = false;
            var script = FindObjectOfType<Player_Normal>();
            if (script != null)
            {
                script.footStepAudioSource.Stop();
                script.isActing = true;
            }                
            else
                Debug.LogWarning("Player Manager에서 플레이어 스크립트 찾지 못함");

            GameManager.Inst.audioMan.bgmSource.Stop();
            //GameManager.Inst.audioMan.ClearAllAudioObjects();
            inGameScreen.OpenWinScreen();
            return;
        }

        if (isGameLose || isGameWin) return;
        UpdateTimerUI();
        CheckGameTimer();
    }



    // 게임 타이머 체크
    void CheckGameTimer()
    {
        if (isGameLose || isGameWin || timeUp) return;
        if (gameTimer > 0)
        {
            gameTimer -= Time.deltaTime;
        }
        else
        {
            gameTimer = 0;
            if(!timeUp)
            {
                timeUp = true;
                StartCoroutine(TimeUp());
            }
        }          
        
        UpdateTimerUI();
    }

    
    IEnumerator TimeUp()
    {
        GraphicRaycaster mainCanvasRaycaster = GameObject.FindWithTag("MainCanvas").GetComponent<GraphicRaycaster>();
        mainCanvasRaycaster.enabled = false;
        Time.timeScale = 0;
        timeUpText.SetActive(true);
        yield return new WaitForSecondsRealtime(3);

        
        timeUpText.SetActive(false);
        isGameLose = true;
        inGameScreen.OpenLoseScreen();

    }



    // 타이머 UI 업데이트
    void UpdateTimerUI()
    {
        if (TimerText != null)
        {
            int minutes = Mathf.FloorToInt(gameTimer / 60F);
            int seconds = Mathf.FloorToInt(gameTimer % 60F);
            TimerText.text = string.Format("{0:0}:{1:00}", minutes, seconds);
        }
    }

    public void AddMoney()
    {
        inGameGold.AddGold();
    }


    //private void UnlockUnit()
    //{
    //    GameManager.Inst.stageMan


    //    int[] unitUnlockStages = {}

    //    if(currStat==)
    //}

}

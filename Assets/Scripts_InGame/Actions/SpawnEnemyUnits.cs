using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class SpawnEnemyUnits : MonoBehaviour
{
    public EnemyPattern_Data enemyPatternData;
    public GameObject[] unitArray;


    public Transform[] spawnPoint;
    Vector2[] spawnPosition;


    float cooltimeLength;


    List<List<int>> finalList = new();

    int currentStage;
    int currentArea;


    int enemyPattern;   // 들어간 스테이지의 패턴값

    PlayManager playManager;


    private void Start()
    {
        playManager = GameObject.FindWithTag("PlayManager").GetComponent<PlayManager>();
        Initialize();

        SpawnEnemy();

    }




    private void Initialize()
    {
        
        // 패턴값 설정
        currentArea = (int)GameManager.Inst.stageMan.currentArea;
        currentStage = GameManager.Inst.stageMan.currentStage;
        Debug.Log($"에너미 스포너의 현재 에리어 : {currentArea} 현재 스테이지 : {currentStage}");

        if (currentArea >= 1 && currentArea <= 4 && currentStage >= 1 && currentStage <= 20)
            enemyPattern = ConvertToPattern(currentArea, currentStage);
        else
            Debug.LogError("적절하지 않은 패턴값입니다.");

        // 쿨타임 설정
        int stage = currentStage %100;        
        cooltimeLength = 17 - (stage - (currentArea - 1) * 5) * 2;
        Debug.Log($"현재 스테이지의 적 스폰 쿨 : {cooltimeLength}");

        List<int> patternList = CreatePatternList(enemyPattern);        // 스테이지의 패턴값에 맞게 새로운 패턴값의 리스트를 생성

        finalList.Clear(); // 파이널 리스트 클리어


        for (int i =0; i<patternList.Count; i++)
        {
            //Debug.Log(patternList[i]);
            List<int> unitIndexList = CreateUnitIndexList(patternList[i]);           // 대상 패턴의 유닛 리스트를 생성         
            finalList.Add(unitIndexList);                  // 유닛 리스트를 최종 리스트에 더함
        }


        
        // 배열에 있는 게임 오브젝트들로부터 Vector2 배열을 생성
        spawnPosition = new Vector2[spawnPoint.Length];

        for (int i = 0; i < spawnPoint.Length; i++)
        {
            // 각 게임 오브젝트의 Transform.position을 Vector2로 변환하여 저장
            spawnPosition[i] = new Vector2(spawnPoint[i].transform.position.x, spawnPoint[i].transform.position.y);
        }



    }


    // 지역 번호와 스테이지 번호를 참조해서 패턴값으로 바꾸기
    private int ConvertToPattern(int areaNum, int stageNum)
    {
        int patternNum = areaNum * 100 + (stageNum - (areaNum - 1) * 5);
        return patternNum;
    }



    // 패턴 '종류'의 리스트, 소환될 패턴값의 리스트를 돌려줌
    private List<int> CreatePatternList(int inputPattern)
    {
        List<int> result = new();

        switch (currentArea)
        {
            case 1:
            case 2:
                if (inputPattern % 100 > 4)
                {
                    inputPattern = (currentArea * 100) + 4;
                }
                for (int i = currentArea * 100 + 1; i <= inputPattern; i++)
                {
                    
                    result.Add(i);
                }
                break;
            case 3:
                for (int i = currentArea * 100 + 1; i <= inputPattern; i++)
                {
                    result.Add(i);
                }
                break;
            case 4:
                if (inputPattern % 100 > 4)
                {
                    inputPattern = (currentArea * 100) + 4;
                }
                for (int i = currentArea * 100 + 1; i <= inputPattern; i++)
                {
                    int temp = (i % 100) * 2;
                    result.Add(400 + temp - 1);
                    result.Add(400 + temp);
                }
                break;

            default:
                break;
        }
        return result;
    }

    
    // 패턴 리스트를 생성, 새로운 리스트에 하나씩 유닛 인덱스의 리스트를 만들어 넣기
    private List<int> CreateUnitIndexList(int targetPattern)
    {
        //Debug.Log(targetPattern);
        // 패턴에 해당하는 데이터 찾기 
        List<PatternData> targetData = new();
        foreach(var data in enemyPatternData.dataArray)
        {
            if(data.pattern == targetPattern)
            {
                targetData.Add(data);
            }
        }

        // 데이터를 새로운 리스트에 추가
        List<int> enemySpawnList = new();
        foreach (var data in targetData)
        {
            for(int i= 0;i<data.quantity; i++)
            {
                enemySpawnList.Add(data.unitIndex);
            }
        }

        return enemySpawnList;
    }


    // 유닛 인덱스의 리스트를 셔플
    private List<int> ShuffleList(List<int> list)
    {
        for (int i = list.Count - 1; i > 0; i--) 
        {
            int randomIndex = Random.Range(0, i + 1);
            int temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
        return list;
    }



       

    private void SpawnEnemy()
    {
        if (finalList.Count == 0)
        {
            Debug.LogError("finalList가 비어 있습니다. 올바르게 초기화되지 않았습니다");
            return;
        }

        StartCoroutine(SpawnEnemyCoroutine());

    }


    IEnumerator SpawnEnemyCoroutine()
    {
        while(playManager.isStagePlay)
        {
            int randomPattern = Random.Range(0, finalList.Count);
            Debug.Log($"randomPattern: {randomPattern}, finalList.Count: {finalList.Count}");
            
            List<int> unitList = finalList[randomPattern];
            
            unitList = ShuffleList(unitList);

            yield return StartCoroutine(SpawnCoroutine(unitList));


            yield return new WaitForSeconds(cooltimeLength);
                
        }


    }


    float spawnTerm = 2f;
    IEnumerator SpawnCoroutine(List<int> list) 
    {
        for (int i = 0; i < list.Count; i++)
        {
            //Debug.Log("스포너 가동");
            GameObject unit = unitArray[list[i]];

            int ran = Random.Range(0, 5);
            //unit.GetComponent<SpriteRenderer>().sortingOrder = ran;

            SortOrder(unit, ran);
            Instantiate(unit, spawnPosition[ran], Quaternion.identity);
            yield return new WaitForSeconds(spawnTerm);
        }
    }

    private void SortOrder(GameObject unit, int sortNum)
    {
        SortingGroup sortingGroup = unit.GetComponent<SortingGroup>();
        if (sortingGroup != null)
        {
            sortingGroup.sortingOrder = sortNum;
        }
        else
        {
            SpriteRenderer spriteRenderer = unit.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.sortingOrder = sortNum;
            }

        }
    }


}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class SpawnAllyUnits : MonoBehaviour
{
    [SerializeField]
    Transform[] spawnPoint;
    Vector3[] spawnPosition;

    [SerializeField]
    GameObject unit;


    Button button;

    [SerializeField]
    Image buttonImage;
    [SerializeField]
    Image iconImage;
    [SerializeField]
    GameObject lockImageObj;

    public AudioClip clickSound;

    AllyStat allyStat;
    PlayManager playMan;

    int index;
    int cost;

    float cooltimeLength;
    public float cooltimeCounter;

    // 유닛 언락 체크
    int currUnlock;
    bool isLocked =false;


    // Start is called before the first frame update
    private void Start()
    {
        button = GetComponent<Button>();
        playMan = FindObjectOfType<PlayManager>();

        allyStat = unit.GetComponent<AllyStat>();
        if (allyStat != null)
        {
            index = allyStat.index;
        }
        else
        {
            Debug.Log("유닛을 찾지 못했습니다");
        }
        cost = GameManager.Inst.unitMan.ally_cost[index];
        cooltimeLength = GameManager.Inst.unitMan.ally_smnCool[index];

        currUnlock = GameManager.Inst.unitMan.UnitUnlock;
        CheckUnlock();


        SetSpawnPos();

        UpdateBtnState();

    }

    private void SetSpawnPos()
    {
        // 배열에 있는 게임 오브젝트들로부터 Vector2 배열을 생성
        spawnPosition = new Vector3[spawnPoint.Length];

        for (int i = 0; i < spawnPoint.Length; i++)
        {
            // 각 게임 오브젝트의 Transform.position을 Vector2로 변환하여 저장
            spawnPosition[i] = new Vector3(spawnPoint[i].transform.position.x, spawnPoint[i].transform.position.y, spawnPoint[i].transform.position.z);
        }
    }


    private void Update()
    {
        if (isLocked) return;

        if (cooltimeCounter > 0)
            cooltimeCounter -= Time.deltaTime;

        UpdateBtnState();

    }

    private void UpdateBtnState()
    {
        if (isLocked) return;

        if (cooltimeCounter > 0)
        {
            buttonImage.fillAmount = cooltimeCounter / cooltimeLength;
            iconImage.fillAmount = cooltimeCounter / cooltimeLength;
            button.interactable = false;
        }
        else if(playMan.inGameFood.food < cost)
        {
            buttonImage.fillAmount = 0;
            iconImage.fillAmount = 0;
            button.interactable = false;
        }
        else
        {
            buttonImage.fillAmount = 1;
            iconImage.fillAmount = 1;
            button.interactable = true;
        }

        

    }

    public void Spawn()
    {

        if(playMan.inGameFood.TryConsumeFood(cost))
        {
            if (cooltimeCounter <= 0)
            {
                GameManager.Inst.audioMan.PlayImportantSfx(clickSound);

                int randomNum = Random.Range(0, 5);
                //unit.GetComponent<SpriteRenderer>().sortingOrder = randomNum;

                SortOrder(randomNum);
                Instantiate(unit, spawnPosition[randomNum], Quaternion.identity);                
                cooltimeCounter = cooltimeLength;
                Debug.Log($"현재 식량 : {playMan.inGameFood.food}");
            }
        }
        else
        {
            
            Debug.Log("식량 부족! 유닛 소환 실패.");
        }

                
    }

    private void SortOrder(int sortNum)
    {
        SortingGroup sortingGroup = unit.GetComponent<SortingGroup>();
        if(sortingGroup != null)
        {
            sortingGroup.sortingOrder = sortNum;
        }
        else
        {
            SpriteRenderer spriteRenderer = unit.GetComponent<SpriteRenderer>();
            if(spriteRenderer != null)
            {
                spriteRenderer.sortingOrder = sortNum;
            }

        }
    }





    // 유닛 잠금
    private void CheckUnlock()
    {
        if (index +1 > currUnlock && index !=0)
        { 
            lockImageObj.SetActive(true);
            buttonImage.fillAmount = 0;
            iconImage.fillAmount = 0;
            button.interactable = false;

            isLocked = true;
        }
        else
        {
            lockImageObj.SetActive(false);
            button.interactable = true;
            isLocked = false;
        }

    }

}
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InGameFood : MonoBehaviour
{
    public float food = 0;    // 현재 식량

    public int foodSpd = 5;  // 식량 속도 
    public int maxFood = 100;   // 최대 식량


    public Image foodFill;

    private void Start()
    {
        foodSpd = GameManager.Inst.foodMan.foodSpd;
        maxFood = GameManager.Inst.foodMan.foodMax;

        if (foodFill == null)
            foodFill = GameObject.FindWithTag("FoodFillUI").GetComponent<Image>();

    }

    private void FixedUpdate()
    {
        IncFoodOverTime();
        foodFill.fillAmount = food/maxFood;
    }


    private void IncFoodOverTime()
    {
        if(food < maxFood)
        {
            food += foodSpd* Time.fixedDeltaTime;
        }

        if (food > maxFood)
            food = maxFood;
        
    }



    // 유닛 소환 시 식량 소모
    public bool TryConsumeFood(int amount)
    {
        if (food >= amount)
        {
            food -= amount;
            return true; // 식량이 충분하여 소모 성공
        }
        return false; // 식량 부족으로 소모 실패
    }

}

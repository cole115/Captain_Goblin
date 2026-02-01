using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoodManager : MonoBehaviour
{
    public int foodSpd = 5;  // 식량 속도
    public int foodMax = 100;   // 최대 식량

    public int foodSpdInc = 5; // 식량 속도의 레벨별 증가량
    public int foodMaxInc = 200; // 최대 식량의 레벨 별 증가량

    public int foodSpdLv = 1;
    public int foodMaxLv = 1;

    
    public void Initialize()
    {
        //foodSpdLv = 1;
        //foodMaxLv = 1;
        UpdateFoodSpeed();
        UpdateFoodMax();
    }
    

    public void UpdateFoodSpeed()
    {
        if(foodSpdLv >= 1 && foodSpdLv <= 10)
            foodSpd = 5 + foodSpdInc * (foodSpdLv - 1);
    }

    public void UpdateFoodMax()
    {
        if (foodMaxLv >= 1 && foodMaxLv <= 9)
            foodMax = 100 + foodMaxInc * (foodMaxLv - 1);
        else if (foodMaxLv == 10)
            foodMax = 2000;
    }

}

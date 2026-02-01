using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;
using Unity.VisualScripting;
using UnityEditor.EditorTools;

[Serializable]
public class SaveData
{
    public int stgClear =0 ;        // 스테이지 클리어 수
    public int unitUnlock = 0;      // 유닛 해금 수
    public int storyUnlock = 0;     // 스토리 언락 수

    public int playerLv = 1;        // 플레이어 레벨
    public Job job = Job.Normal;             // 플레이어 전직
    public int foodSpdLv = 1;       // 식량 회복 속도
    public int foodMaxLv = 1;       // 식량 최대치

    public int[] unitLv = new int[9] { 1, 1, 1, 1, 1, 1, 1, 1, 1 };        // 유닛 레벨 배열
    public int gold = 0;            // 골드 소지량
            
    public float bgmVolume = 0.5f;     // 배경음 크기
    public float sfxVolume = 0.5f;     // 효과음 크기
}



public enum Job
{
    Normal,
    Warrior,
    Archer,
    Magician
}


public class DataBuilder
{
    private SaveData data;
    private SaveData existingData;

    public DataBuilder(SaveData existingData)
    {
        this.existingData = existingData;
        data = new SaveData();
    }


    //SaveData data = new();

    public DataBuilder SetStgClear(int stg) { data.stgClear = stg; return this; }
    public DataBuilder SetUnitUnlock(int units) { data.unitUnlock = units; return this; }
    public DataBuilder SetStoryUnlock(int stry) { data.storyUnlock = stry; return this; }
    public DataBuilder SetPlayerLv(int plyrLv) { data.playerLv = plyrLv; return this; }
    public DataBuilder SetJob(Job job) { data.job = job; return this; }
    public DataBuilder SetFoodSpdLv(int foodSpd) { data.foodSpdLv = foodSpd; return this; }
    public DataBuilder SetFoodMaxLv(int foodMax) { data.foodMaxLv = foodMax; return this; }
    public DataBuilder SetUnitLv(int[] unitLv) { data.unitLv = unitLv; return this; }
    public DataBuilder SetGold(int gold) { data.gold = gold; return this; }
    public DataBuilder SetBgmVol(float bgm) { data.bgmVolume = bgm; return this; }
    public DataBuilder SetSfxVol(float sfx) { data.sfxVolume = sfx; return this; }

    //public SaveData Build() => data;

    public SaveData Build()
    {
        // 기존 값과 새로운 데이터를 병합
        SaveData mergedData = new SaveData
        {
            stgClear = data.stgClear != 0 ? data.stgClear : existingData.stgClear,
            unitUnlock = data.unitUnlock != 0 ? data.unitUnlock : existingData.unitUnlock,
            storyUnlock = data.storyUnlock != 0 ? data.storyUnlock : existingData.storyUnlock,
            playerLv = data.playerLv != 1 ? data.playerLv : existingData.playerLv,
            job = data.job != Job.Normal ? data.job : existingData.job,
            foodSpdLv = data.foodSpdLv != 1 ? data.foodSpdLv : existingData.foodSpdLv,
            foodMaxLv = data.foodMaxLv != 1 ? data.foodMaxLv : existingData.foodMaxLv,
            unitLv = data.unitLv != new int[] { 1, 1, 1, 1, 1, 1, 1, 1, 1 } ? data.unitLv : existingData.unitLv, // 배열 비교
            gold = data.gold != 0 ? data.gold : existingData.gold,
            bgmVolume = data.bgmVolume != 0.5f ? data.bgmVolume : existingData.bgmVolume,
            sfxVolume = data.sfxVolume != 0.5f ? data.sfxVolume : existingData.sfxVolume
        };
        return mergedData;
    }

}

public class DataManager : MonoBehaviour
{


    private string path;

    public void Initialize()
    {
        path = Application.persistentDataPath + "/SaveData.json";
    }

    public SaveData ReturnSave()
    {
        SaveData saveData;
        if (File.Exists(path))
        {
            Debug.Log("세이브 파일이 존재합니다. 데이터를 로드합니다.");

        }
        else
        {
            Debug.Log("세이브 파일이 없습니다. 새로 생성합니다.");
            ResetSave();
        }
        saveData = LoadSaveFile();
        return saveData;
    }




    public SaveData LoadSaveFile()
    {
        string json = File.ReadAllText(path);
        SaveData data = JsonUtility.FromJson<SaveData>(json);
        try
        {
            if (data == null)
            {
                throw new Exception("JSON 파일이 비어있거나 손상되었습니다 ");
            }
            return data;
        }
        catch (Exception e)
        {
            Debug.LogError($"세이브 파일 로드 실패 : {e.Message}");
            ResetSave();
            return new SaveData();
        }
    }



    public void ResetSave()
    {
        SaveData resetData = new SaveData();

        string json = JsonUtility.ToJson(resetData, true);
        File.WriteAllText(path, json);
        Debug.Log("세이브를 생성 혹은 리셋했습니다.");
    }


    // 사용법: SaveData data = new DataBuilder().원하는 항목.Build();
    // Save(data);
    public void Save(SaveData saveData)
    {
        string json = JsonUtility.ToJson(saveData, true);

        File.WriteAllText(path, json);
    }

        //dataManager.SaveUpdatedData(builder =>
        //{
        //    builder.SetPlayerLv(2); // 플레이어 레벨만 수정
        //);
    public void SaveUpdatedData(Action<DataBuilder> modifyAction)
    {
        SaveData existingData = LoadSaveFile();

        // 빌더에 기존 데이터를 전달하고 수정할 항목만 설정
        DataBuilder builder = new DataBuilder(existingData);
        modifyAction(builder);

        // 수정된 데이터를 저장
        SaveData updatedData = builder.Build();
        Save(updatedData);
    }


   

}



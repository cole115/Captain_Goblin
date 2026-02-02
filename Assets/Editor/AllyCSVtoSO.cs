using UnityEngine;
using UnityEditor;
using System.IO;

// CSV를 Scriptable Object로 변환
public class AllyCSVtoSO
{
    private const string AllyCSVPath = "/Datas/UnitStat/DataTable_Ally.csv";


    [MenuItem("Utilities/Generate Ally")]
    public static void GenerateAlly()
    {
        string[] allLines = File.ReadAllLines(Application.dataPath + AllyCSVPath);


        for (int i = 1; i < allLines.Length; i++)
        {
            string[] splitData = allLines[i].Split(',');

            string assetPath = $"Assets/ScriptableObjects/ally/{splitData[1]}.asset";

            AllyUnitData ally = AssetDatabase.LoadAssetAtPath<AllyUnitData>(assetPath);
            if(ally == null)
            {
                ally = ScriptableObject.CreateInstance<AllyUnitData>();
                AssetDatabase.CreateAsset(ally, assetPath);
                Debug.Log($"Created new asset for {splitData[1]} at {assetPath}");
            }
            else
            {
                Debug.Log($"Updating existing asset for {splitData[1]} at {assetPath}");
            }

            // 스테이터스 값 설정
            ally.index = int.Parse(splitData[0]);
            ally.unitID = splitData[1];
            ally.unitName = splitData[2];
            ally.health = int.Parse(splitData[3]);
            ally.attack = int.Parse(splitData[4]);
            ally.inc_Hp = int.Parse(splitData[5]);
            ally.inc_Atk = int.Parse(splitData[6]);
            ally.speed = float.Parse(splitData[7]);
            ally.atkCool = float.Parse(splitData[8]);
            ally.range = float.Parse(splitData[9]);           
            ally.cost = int.Parse(splitData[10]);
            ally.smnCool = int.Parse(splitData[11]);

            // 변경된 것만 저장되도록
            EditorUtility.SetDirty(ally);
        }
        // 종료 후 에셋 저장
        AssetDatabase.SaveAssets();

    }
}

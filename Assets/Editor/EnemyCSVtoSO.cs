using UnityEditor;
using UnityEngine;
using System.IO;

public class EnemyCSVtoSO
{
    private static string EnemyCSVPath = "/Datas/UnitStat/DataTable_Enemy.csv";

    [MenuItem("Utilities/Generate Enemy")]
    public static void GenerateEnemy()
    {
        string[] allLines = File.ReadAllLines(Application.dataPath + EnemyCSVPath);


        for (int i = 1; i < allLines.Length; i++)
        {
            string[] splitData = allLines[i].Split(',');

            string assetPath = $"Assets/ScriptableObjects/enemy/{splitData[1]}.asset";

            EnemyUnitData enemy = AssetDatabase.LoadAssetAtPath<EnemyUnitData>(assetPath) ;
            if(enemy == null)
            {
                enemy = ScriptableObject.CreateInstance<EnemyUnitData>();
                AssetDatabase.CreateAsset(enemy, assetPath);
                Debug.Log($"Created new asset for {splitData[1]} at {assetPath}");
            }
            else
            {
                Debug.Log($"Updating existing asset for {splitData[1]} at {assetPath}");
            }


            enemy.index = int.Parse(splitData[0]);
            enemy.unitID = splitData[1];
            enemy.unitName = splitData[2];
            enemy.health = int.Parse(splitData[3]);
            enemy.attack = int.Parse(splitData[4]);
            enemy.speed = float.Parse(splitData[5]);
            enemy.atkCool = float.Parse(splitData[6]);
            enemy.range = float.Parse(splitData[7]);           // 공격 라인에 맞춰 0x0x 방식으로 예 : 1칸에서 3칸 사이 때리는 경우 0103

            EditorUtility.SetDirty(enemy);

        }
        AssetDatabase.SaveAssets();
    }
}
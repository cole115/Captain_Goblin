using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEditor;
public class PatternCSVtoSO
{


    [MenuItem("Utilities/Generate Pattern")]
    public static void GeneratePattern()
    {
        string csvPath = "Assets/Datas/EnemySetting/EnemyPattern.csv";

        string[] allLines = File.ReadAllLines(csvPath);

        string assetPath = "Assets/ScriptableObjects/EnemySetting/EnemyPattern.asset";

        EnemyPattern_Data patt = AssetDatabase.LoadAssetAtPath<EnemyPattern_Data>(assetPath);
        if (patt == null)
        {
            patt = ScriptableObject.CreateInstance<EnemyPattern_Data>();
            patt.dataArray = new PatternData[allLines.Length - 1];
            AssetDatabase.CreateAsset(patt, assetPath);
            Debug.Log("Scriptable Object : EnemyPattern 생성");
        }
        else { Debug.Log("Scriptable Object : EnemyPattern 갱신"); }

        UpdatePatt(patt, allLines);
        EditorUtility.SetDirty(patt);

        AssetDatabase.SaveAssets();

    }

    private static void UpdatePatt(EnemyPattern_Data data, string[] allLines)
    {
        for (int i = 1; i < allLines.Length; i++)
        {
            string[] splitData = allLines[i].Split(',');
            PatternData patternData = new PatternData
            {
                pattern = int.Parse(splitData[0]),
                unitIndex = int.Parse(splitData[1]),
                unitName = splitData[2],
                quantity = int.Parse(splitData[3])
            };
            data.dataArray[i-1] = patternData;
        }

    }
}

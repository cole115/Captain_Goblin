using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
public class PlayerStat_CSVtoSO 
{

    private static readonly Dictionary<Job, string> CSVPaths = new Dictionary<Job, string>
    {
        {Job.Normal,"/Datas/PlayerStat/Stat_Normal.csv" },
        {Job.Warrior,"/Datas/PlayerStat/Stat_Warrior.csv"},
        {Job.Archer,"/Datas/PlayerStat/Stat_Archer.csv"},
        {Job.Magician,"/Datas/PlayerStat/Stat_Magician.csv" }
    };

    [MenuItem("Utilities/GeneratePlayer")]
    public static void GeneratePlayer()
    {
        foreach(var csvEntry in CSVPaths)
        {
            Job job = csvEntry.Key;
            string csvPath = Application.dataPath + csvEntry.Value;
            if(!File.Exists(csvPath))
            {
                Debug.LogWarning($"{csvPath}에 파일이 없습니다");
                continue;
            }

            string[] allLines = File.ReadAllLines(csvPath);

            string assetPath = $"Assets/ScriptableObjects/player/Player_{job}.asset";


            switch(job)
            {
                case Job.Normal:
                    PlayerNorm_Data norm = AssetDatabase.LoadAssetAtPath<PlayerNorm_Data>(assetPath);
                    if(norm==null)
                    {
                        norm = ScriptableObject.CreateInstance<PlayerNorm_Data>();
                        norm.dataArray = new NormLvData[allLines.Length - 1];
                        AssetDatabase.CreateAsset(norm, assetPath);
                        Debug.Log($"Scriptable Object : Player_{job} 생성");
                    }
                    else { Debug.Log($"Scriptable Object : Player_{job} 갱신"); }

                    UpdateNorm(norm, allLines);
                    EditorUtility.SetDirty(norm);
                    
                    break;
                case Job.Warrior:
                    PlayerWarr_Data warr = AssetDatabase.LoadAssetAtPath<PlayerWarr_Data>(assetPath);
                    if (warr == null)
                    {
                        warr = ScriptableObject.CreateInstance<PlayerWarr_Data>();
                        warr.dataArray = new WarrLvData[allLines.Length - 1];
                        AssetDatabase.CreateAsset(warr, assetPath);
                        Debug.Log($"Scriptable Object : Player_{job} 생성");
                    }
                    else { Debug.Log($"Scriptable Object : Player_{job} 갱신"); }

                    UpdateWarr(warr, allLines);
                    EditorUtility.SetDirty(warr);

                    break;
                case Job.Archer:
                    PlayerArch_Data arch = AssetDatabase.LoadAssetAtPath<PlayerArch_Data>(assetPath);
                    if (arch == null)
                    {
                        arch = ScriptableObject.CreateInstance<PlayerArch_Data>();
                        arch.dataArray = new ArchLvData[allLines.Length - 1];
                        AssetDatabase.CreateAsset(arch, assetPath);
                        Debug.Log($"Scriptable Object : Player_{job} 생성");
                    }
                    else { Debug.Log($"Scriptable Object : Player_{job} 갱신"); }

                    UpdateArch(arch, allLines);
                    EditorUtility.SetDirty(arch);

                    break;
                case Job.Magician:
                    PlayerMagi_Data magi = AssetDatabase.LoadAssetAtPath<PlayerMagi_Data>(assetPath);
                    if (magi == null)
                    {
                        magi = ScriptableObject.CreateInstance<PlayerMagi_Data>();
                        magi.dataArray = new MagiLvData[allLines.Length - 1];
                        AssetDatabase.CreateAsset(magi, assetPath);
                        Debug.Log($"Scriptable Object : Player_{job} 생성");
                    }
                    else { Debug.Log($"Scriptable Object : Player_{job} 갱신"); }

                    UpdateMagi(magi, allLines);
                    EditorUtility.SetDirty(magi);

                    break;
            }

        }

        AssetDatabase.SaveAssets();

    }



    private static void UpdateNorm(PlayerNorm_Data data, string[] allLines)
    {
        for (int i = 1; i < allLines.Length; i++)
        {
            string[] splitData = allLines[i].Split(',');
            NormLvData normLvData = new NormLvData
            {
                Normal_Lv = int.Parse(splitData[0]),
                health = int.Parse(splitData[1]),
                attack = int.Parse(splitData[2]),
                skill1_damage = int.Parse(splitData[3]),
                skill2_damage = int.Parse(splitData[4]),
                skill1_cooltime = int.Parse(splitData[5]),
                skill2_cooltime = int.Parse(splitData[6])

            };
            data.dataArray[i - 1] = normLvData;
        }
    }
    private static void UpdateWarr(PlayerWarr_Data data, string[] allLines)
    {
        for (int i = 1; i < allLines.Length; i++)
        {
            string[] splitData = allLines[i].Split(',');
            WarrLvData warrLvData = new WarrLvData
            {
                Warrior_Lv = int.Parse(splitData[0]),
                health = int.Parse(splitData[1]),
                attack = int.Parse(splitData[2]),
                skill1_damage = int.Parse(splitData[3]),
                skill2_damage = int.Parse(splitData[4]),
                lifeSteal = float.Parse(splitData[5]),
                skill1_consHp = int.Parse(splitData[6]),
                skill2_consHp = int.Parse(splitData[7])

            };
            data.dataArray[i - 1] = warrLvData;
        }
    }

    private static void UpdateArch(PlayerArch_Data data, string[] allLines)
    {
        for (int i = 1; i < allLines.Length; i++)
        {
            string[] splitData = allLines[i].Split(',');
            ArchLvData archLvData = new ArchLvData
            {
                Archer_Lv = int.Parse(splitData[0]),
                health = int.Parse(splitData[1]),
                attack = int.Parse(splitData[2]),
                skill1_damage = int.Parse(splitData[3]),
                skill2_damage = int.Parse(splitData[4]),
                critical = int.Parse(splitData[5]),
                stamina = int.Parse(splitData[6]),
                stamina_regen = float.Parse(splitData[7]),
                attack_stamCons = int.Parse(splitData[8]),
                skill1_stamCons = int.Parse(splitData[9]),
                skill2_stamCons = int.Parse(splitData[10])

            };
            data.dataArray[i - 1] = archLvData;
        }
    }


    private static void UpdateMagi(PlayerMagi_Data data, string[] allLines)
    {
        for (int i = 1; i < allLines.Length; i++)
        {
            string[] splitData = allLines[i].Split(',');
            MagiLvData magiLvData = new MagiLvData
            {
                Magician_Lv = int.Parse(splitData[0]),
                health = int.Parse(splitData[1]),
                attack = int.Parse(splitData[2]),
                skill1_damage = int.Parse(splitData[3]),
                skill2_damage = int.Parse(splitData[4]),
                skill_coolReduction = int.Parse(splitData[5]),
                skill1_cooltime = int.Parse(splitData[6]),
                skill2_cooltime = int.Parse(splitData[7])

            };
            data.dataArray[i - 1] = magiLvData;
        }
        
    }

}

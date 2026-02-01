using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEngine.Networking;

[System.Serializable]
public class Dialogue
{
    public string code;
    public string name;
    public string script;
}

public class DialogueLoader : MonoBehaviour
{
    private List<Dialogue> dialogueList = new List<Dialogue>();
    public Dictionary<char, List<Dialogue>> dialogueDictionary = new();

    private string filePath;

    void Awake()
    {
        DialogueToDictionary("Dialogue_data 1.csv"); // 파일 이름을 정확히 입력
    }
    private void DialogueToDictionary(string fileName)
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, fileName);

        if (File.Exists(filePath))
        {
            string[] lines = File.ReadAllLines(filePath);

            for (int i = 1; i < lines.Length; i++) // 첫 줄은 헤더
            {
                string line = lines[i].Trim();
                if (string.IsNullOrEmpty(line))
                {
                    Debug.LogWarning($"라인 {i + 1}: 빈 줄입니다. 건너뜁니다.");
                    continue;
                }

                string[] data = line.Split(',');

                if (data.Length < 4)
                {
                    Debug.LogWarning($"라인 {i + 1}: 데이터가 부족합니다. 건너뜁니다. 내용: {line}");
                    continue;
                }

                Dialogue dialogue = new Dialogue
                {
                    code = data[1].Trim(),
                    name = data[2].Trim(),
                    script = data[3].Trim().Replace("#", ",") // 스크립트를 따옴표 제거 후 저장
                };

                dialogueList.Add(dialogue);
            }

            dialogueDictionary = StoryDictionary(dialogueList);

            //Debug.Log($"대화 데이터 로드 완료! 총 {dialogueList.Count}개의 대화가 로드되었습니다.");
            Debug.Log($"대화 데이터 로드 완료! 총 {dialogueDictionary.Count}개의 스토리가 로드되었습니다.");
        }
        else
        {
            Debug.LogError($"대화 파일을 찾을 수 없습니다: {filePath}");
        }
    }

    //private IEnumerator FilePath(string fileName)
    //{
    //    filePath = Path.Combine(Application.streamingAssetsPath, fileName);

    //    if (Application.platform == RuntimePlatform.Android)
    //    {
    //        filePath = "jar:file://" + filePath;

    //        UnityWebRequest request = UnityWebRequest.Get(filePath);
    //        yield return request.SendWebRequest();
    //        if (request.result == UnityWebRequest.Result.Success)
    //        {
    //            Debug.Log("File Content: " + request.downloadHandler.text);
    //        }
    //        else
    //        {
    //            Debug.LogError("Failed to load file: " + request.error);
    //        }
    //    }
    //    else 
    //    {
    //        filePath = "file://" + filePath;
    //        yield return null;
    //    }

    //}







    // 알파벳 코드를 키로 딕셔너리 생성
    private Dictionary<char, List<Dialogue>> StoryDictionary(List<Dialogue> dialogues)
    {
        Dictionary<char, List<Dialogue>> dictionary = new();
        
        foreach(Dialogue logue in  dialogues)
        {
            char storyCode = logue.code[0];

            if(!dictionary.ContainsKey(storyCode))
            {
                dictionary[storyCode] = new List<Dialogue>();
            }
            dictionary[storyCode].Add(logue);
        }

        return dictionary;
    }


}

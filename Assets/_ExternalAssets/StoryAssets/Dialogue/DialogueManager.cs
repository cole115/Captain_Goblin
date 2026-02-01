using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class DialogueManager : MonoBehaviour
{
    public DialogueLoader dialogueLoader;    // DialogueLoader 연결
    public TMP_Text characterNameText;      // 캐릭터 이름 텍스트
    public TMP_Text dialogueText;           // 대화 텍스트
    public GameObject dialoguePanel;        // 대화창 패널
    public GameObject nameEdge;             // 말풍선 오브젝트
    public GameObject Grimm;                // 주인공
    public GameObject Character;            // 대화 상대 캐릭터 부모 오브젝트

    // 배경 리스트와 현재 배경 인덱스
    public List<GameObject> backgrounds = new();    // 배경 리스트
    private int currentBackgroundIndex = 0;

    // 배경 음악 관련
    public AudioSource audioSource;         // 배경 음악 재생을 위한 AudioSource
    public List<AudioClip> backgroundMusic; // 배경 음악 리스트
    //private int currentMusicIndex = -1;     // 현재 배경 음악 인덱스

    private int currentIndex = 0;           // 현재 대화 인덱스
    public char currentCode = 'a';       // 현재 코드의 알파벳
    private List<Dialogue> currentStory = null;
    private Dictionary<string, GameObject> characterMap = new Dictionary<string, GameObject>();

    // 한글 이름 -> 영어 이름 매핑
    private Dictionary<string, string> nameTranslation = new Dictionary<string, string>()
    {
        { "그림", "Grimm" },
        { "경비병", "Guard" },
        { "투기장 챔피언", "Champion" },
        { "엘프", "Elf" },
        { "오크", "Orc" },
        { "레인저", "Ranger" },
        { "풀메탈나이트", "Knight" },
        { "대마법사", "Wizard" },
        { "리자드맨", "Lizardman" },
        { "미노타우르스", "Minotaur" },
        { "제국군", "Enemys" },
        { "연합군", "Allys" },
        { "제국군 병사", "Soldier" }
    };

    void Start()
    {

        // 필드 확인
        if (dialogueLoader == null || characterNameText == null || dialogueText == null ||
            dialoguePanel == null || nameEdge == null || Grimm == null || Character == null || backgrounds == null || backgrounds.Count == 0)
        {
            Debug.LogError("DialogueManager 필드가 올바르게 설정되지 않았습니다!");
            return;
        }


        InitializeCharacterMap();
        InitializeBackgrounds();

        dialoguePanel.SetActive(false); // 대화창 비활성화
        //DisplayDialogueByIndex(currentIndex); // 첫 대화 표시

        ShowStory(currentCode);

    }

    private void InitializeCharacterMap()
    {
        characterMap.Clear();

        foreach (Transform child in Character.transform)
        {
            characterMap[child.name] = child.gameObject;
            Debug.Log($"캐릭터 매핑: {child.name} -> {child.gameObject.name}");
        }

        Debug.Log($"총 {characterMap.Count}개의 캐릭터가 매핑되었습니다.");
    }

    private void InitializeBackgrounds()
    {
        // 모든 배경 비활성화
        foreach (var bg in backgrounds)
        {
            bg.SetActive(false);
        }

        // 첫 배경 활성화
        if (backgrounds.Count > 0)
        {
            backgrounds[0].SetActive(true);
        }
    }

   
    public void DisplayDialogueByIndex(Dialogue story)
    {
        //if (story.index < 0 || index >= dialogueLoader.dialogueList.Count)
        //{
        //    Debug.LogWarning("유효하지 않은 대화 인덱스입니다!");
        //    dialoguePanel.SetActive(false);
        //    return;
        //}

        // 캐릭터 상태 업데이트
        UpdateCharacterState(story.name);

        // 이름 및 대화 텍스트 업데이트
        if (string.IsNullOrEmpty(story.name))
        {
            characterNameText.gameObject.SetActive(false);
            nameEdge.SetActive(false);
        }
        else
        {
            characterNameText.gameObject.SetActive(true);
            nameEdge.SetActive(true);
            characterNameText.text = story.name;
        }

        dialogueText.text = FormatTextWithLineBreaks(story.script, 40);
        dialoguePanel.SetActive(true); // 대화창 활성화
    }

    private void ShowStory(char newStage)
    {
        currentStory = dialogueLoader.dialogueDictionary[newStage];
        if (currentStory == null)
        {
            Debug.LogError("유효하지 않은 대화 코드입니다");
            return;
        }

        // 새로운 코드에서 모든 캐릭터를 비활성화
        foreach (var character in characterMap.Values)
        {
            character.SetActive(false);
        }
        // Grimm 초기화
        Grimm.SetActive(false);

        DisplayDialogueByIndex(currentStory[0]);



        int stageIndex = newStage - 'a';
        int backNumber = stageIndex / 3;

        // 배경 업데이트
        UpdateBackground(backNumber);

        // 배경 음악 업데이트
        UpdateBackgroundMusic(stageIndex); // 이 줄 추가
    }

    private void UpdateCharacterState(string activeCharacterName)
    {
        // 한글 이름을 영어 이름으로 변환
        string englishName = string.IsNullOrEmpty(activeCharacterName) ? null :
            nameTranslation.ContainsKey(activeCharacterName) ? nameTranslation[activeCharacterName] : null;

        // 모든 캐릭터 비활성화
        foreach (var character in characterMap.Values)
        {
            character.SetActive(false);
        }

        // 특정 캐릭터 활성화
        if (!string.IsNullOrEmpty(englishName) && characterMap.ContainsKey(englishName))
        {
            characterMap[englishName].SetActive(true);
        }

        // Grimm 처리
        if (activeCharacterName == "그림")
        {
            Grimm.SetActive(true);
        }
        else
        {
            Grimm.SetActive(false);
        }
    }

    private void UpdateBackground(int index)
    {
        if (index != currentBackgroundIndex && index < backgrounds.Count)
        {
            // 현재 배경 비활성화
            if (currentBackgroundIndex < backgrounds.Count)
            {
                backgrounds[currentBackgroundIndex].SetActive(false);
            }

            // 새 배경 활성화
            backgrounds[index].SetActive(true);
            currentBackgroundIndex = index;
        }
    }

    private void UpdateBackgroundMusic(int index)
    {
        if (audioSource == null)
        {
            Debug.LogError("AudioSource가 연결되지 않았습니다!");
            return;
        }

        // 기존 음악 중지
        if (audioSource.isPlaying)
        {
            audioSource.Stop();
        }

        // 새로운 음악 재생
        if (index < backgroundMusic.Count && backgroundMusic[index] != null)
        {
            audioSource.clip = backgroundMusic[index];
            audioSource.Play();
            Debug.Log($"새로운 배경 음악 재생: {audioSource.clip.name}");
        }
        else
        {
            Debug.LogWarning($"'{index}'에 해당하는 배경 음악이 없습니다.");
        }
    }

    //줄바꿈
    private string FormatTextWithLineBreaks(string text, int maxLength)
    {
        if (string.IsNullOrEmpty(text)) return text;

        string formattedText = "";
        int currentLength = 0;

        foreach (var word in text.Split(' '))
        {
            if (currentLength + word.Length > maxLength)
            {
                formattedText += "\n";
                currentLength = 0;
            }

            formattedText += word + " ";
            currentLength += word.Length + 1;
        }

        return formattedText.TrimEnd();
    }


    // 대화 넘기기
    public void OnClick()
    {

        currentIndex++;
        if (currentIndex < currentStory.Count)
        {
            DisplayDialogueByIndex(currentStory[currentIndex]);
        }
        else
        {
            Debug.Log("모든 대화가 종료되었습니다.");
            dialoguePanel.SetActive(false);
        }
    }


}

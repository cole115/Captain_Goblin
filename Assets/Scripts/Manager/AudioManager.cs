using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public enum AttackType
{
    Melee,
    Arrow,
    Musket,
    Magic,

    Flare,

    MeleeHit,
    ArrowHit,
    MusketHit,
    MagicHit,

    Heal,

    BaseAttacked,
    PlayerSkill,
    BossSkill
}

public class AudioManager : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource unitSfxSource;
    public AudioSource importantSfxSource;


    public AudioClip mainBgm;
    public AudioClip area_1;
    public AudioClip area_2;
    public AudioClip area_3;
    public AudioClip area_4;




    [Header("Setting")]
    [SerializeField] AudioMixer audioMixer;

    [HideInInspector]
    [Range(0, 1)] public float bgmVolume;
    [HideInInspector]
    [Range(0, 1)] public float sfxVolume;

    [Header("Audio Limit")]
    //public float soundPlayProbability = 0.5f;   // 일반 유닛 재생 확률
    //public int maxGlobalSfx = 20;   // 전체 동시 재생 수 제한
    public int maxGroupSfx = 5;     // 공격 그룹별 최대 재생 수 제한
    public int maxQueue = 5;


    private Dictionary<AttackType, Queue<AudioSource>> groupSfxQueues = new();
    private List<AudioSource> activeUnitSfxSources = new();


    private void Start()
    {
        Debug.Log("소리 설정");
        SetBgmVolume(bgmVolume);
        SetSfxVolume(sfxVolume);
        ChangeBgm(default);

    }




    public void PlayUnitSfx(AttackType typeName, AudioClip clip)
    {
        //// 확률 재생
        //if(Random.value > soundPlayProbability)
        //{
        //    return;
        //}

        //// 전체 제한 체크
        //if(activeUnitSfxSources.Count >= maxGlobalSfx)
        //{
        //    Debug.Log("Global Sfx limit reached.");
        //    return;

        //}

        // 키가 없으면 새로운 큐 생성
        if (!groupSfxQueues.ContainsKey(typeName))
        {
            groupSfxQueues[typeName] = new();
        }

        Queue<AudioSource> groupQueue = groupSfxQueues[typeName];

        int playingCount = 0;
        foreach (var temp in groupQueue)
        {
            if (temp.isPlaying)
                playingCount++;
        }

        // 그룹 제한 체크
        if (playingCount >= maxGroupSfx)
        {
            Debug.Log($"Group {typeName} Sfx limit reached");
            return;
        }


        AudioSource source;
        if (groupQueue.Count > 0 && !groupQueue.Peek().isPlaying)
        {
            var dequedSource = groupQueue.Dequeue();
            if (dequedSource == null || dequedSource.gameObject == null)
            {
                source = Instantiate(unitSfxSource, transform);
            }
            else
            {
                source = dequedSource;
            }
        }
        else
        {
            source = Instantiate(unitSfxSource, transform);
        }


        source.clip = clip;
        source.Play();
        groupQueue.Enqueue(source);
        activeUnitSfxSources.Add(source);

        StartCoroutine(HandleSfx(source));

    }

    public void PlayImportantSfx(AudioClip clip)
    {
        AudioSource source = Instantiate(unitSfxSource, transform);
        source.clip = clip;

        source.volume = sfxVolume;

        source.Play();

        StartCoroutine(DestroyAfterPlay(source));
    }


    IEnumerator HandleSfx(AudioSource source)
    {
        yield return new WaitForSeconds(source.clip.length);
        if (source != null && !source.isPlaying)
        {
            source.Stop();
        }
    }


    IEnumerator DestroyAfterPlay(AudioSource source)
    {
        if (source == null || source.clip == null) yield break;

        yield return new WaitForSeconds(source.clip.length);
        if (source != null && source.gameObject != null)
        {
            Destroy(source.gameObject);

        }

    }


    public void ClearAllAudioObjects()
    {
        foreach (Transform child in transform)
        {
            if (child.CompareTag("UnitSfxSource"))
                Destroy(child.gameObject);
        }
        activeUnitSfxSources.Clear();
        groupSfxQueues.Clear();

    }


    public void SaveVolumeSetting()
    {
        //SaveData data = new DataBuilder().SetBgmVol(bgmVolume).SetSfxVol(sfxVolume).Build();
        //GameManager.Inst.dataMan.Save(data);

        GameManager.Inst.dataMan.SaveUpdatedData(builder =>
        {
            builder.SetBgmVol(bgmVolume)
                    .SetSfxVol(sfxVolume);
        });
    }


    public void SetBgmVolume(float volume)
    {
        volume = Mathf.Clamp(volume, 0.001f, 1f);
        audioMixer.SetFloat("BgmVolume", Mathf.Log10(volume) * 20);
        bgmVolume = volume;
    }

    public void SetSfxVolume(float volume)
    {
        volume = Mathf.Clamp(volume, 0.001f, 1f);
        audioMixer.SetFloat("SfxVolume", Mathf.Log10(volume) * 20);
        sfxVolume = volume;
    }

    public void ShowVolume(Slider bgmSlider, Slider sfxSlider)
    {
        audioMixer.GetFloat("BgmVolume", out float bgm);
        audioMixer.GetFloat("SfxVolume", out float sfx);

        bgmSlider.value = Mathf.Pow(10, bgm / 20);
        sfxSlider.value = Mathf.Pow(10, sfx / 20);

    }


    public void ChangeBgm(Area area)
    {

        AudioClip nextClip = area switch
        {
            Area.Colosseum => area_1,
            Area.Forest => area_2,
            Area.Outpost => area_3,
            Area.Border => area_4,
            _ => mainBgm
        };

        if (bgmSource.clip == nextClip && bgmSource.isPlaying)
        {
            return;

        }
        bgmSource.clip = nextClip;
        bgmSource.loop = true;

        bgmSource.Play();


    }

}
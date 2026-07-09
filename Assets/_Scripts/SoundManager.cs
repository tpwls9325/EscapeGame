using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 사운드 목록
public enum SoundName { Magic, MagicAnswer, StoneMove, BGM };

[System.Serializable]
public class SoundEffect
{
    public SoundName name;
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 1f;
}


public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource bgmSource;

    [Header("Sound List")]
    public List<SoundEffect> sfxList;
    public SoundEffect bgm;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        PlayBGM(bgm.clip);
    }

    public void PlaySFX(SoundName soundName)
    {
        SoundEffect effect = GetSoundEffect(soundName);
        if (effect != null)
        {
            sfxSource.PlayOneShot(effect.clip, effect.volume);
        }
    }

    public void PlaySFXAtPoint(SoundName soundName, Vector3 position)
    {
        SoundEffect effect = GetSoundEffect(soundName);
        if (effect != null)
        {
            AudioSource.PlayClipAtPoint(effect.clip, position, effect.volume);
        }
    }

    private SoundEffect GetSoundEffect(SoundName name)
    {
        SoundEffect effect = sfxList.Find(s => s.name == name);
        if (effect == null) Debug.LogWarning($"사운드 '{name}'를 찾을 수 없습니다!");
        return effect;
    }

    public void PlayBGM(AudioClip bgmClip)
    {
        bgmSource.clip = bgmClip;
        bgmSource.loop = true;
        bgmSource.Play();
    }
}

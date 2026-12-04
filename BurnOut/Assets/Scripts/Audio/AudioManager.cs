using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using static Unity.VisualScripting.Member;

public static class AudioManager
{
    private static AudioSource musicSource;
    private static AudioSource fireSource;
    private static AudioSource sfxSource;
    private static AudioSource hoseSource;

    private static Dictionary<string, AudioClip> audioClips = new Dictionary<string, AudioClip>();

    static AudioManager()
    {
        GameObject AM = new GameObject("AudioManager");
        Object.DontDestroyOnLoad(AM);

        musicSource = AM.AddComponent<AudioSource>();
        musicSource.loop = true;
        fireSource = AM.AddComponent<AudioSource>();
        fireSource.loop = true;
        sfxSource = AM.AddComponent<AudioSource>();
        hoseSource = AM.AddComponent<AudioSource>();

        RegisterClip("fireHose", "Audio/firingWaterGun");
        RegisterClip("onboardingMusic", "Audio/onboarding");
        RegisterClip("lvl1Music", "Audio/lvl1");
        RegisterClip("fireBGRD", "Audio/roaringFireBGRD");
        RegisterClip("stationAlarm", "Audio/stationAlarm");

    }

    private static void RegisterClip(string clipName, string resourcePath)
    {
        try
        {
            audioClips.Add(clipName, Resources.Load<AudioClip>(resourcePath));
        }
        catch { }
    }

    public static void PlayLvl1Music()
    {
        if (audioClips.TryGetValue("lvl1Music", out AudioClip clip))
        {
            StopMusic();
            musicSource.clip = clip;
            musicSource.Play();
            return;

        }
    }

    public static void PlayLvl0Music()
    {
        if (audioClips.TryGetValue("onboardingMusic", out AudioClip clip))
        {
            StopMusic();
            musicSource.clip = clip;
            musicSource.Play();
            return;

        }
    }

    public static void StopMusic()
    {
        if(musicSource.isPlaying) musicSource.Stop();
    }

    public static void PlayFire()
    {
        if (audioClips.TryGetValue("fireBGRD", out AudioClip clip))
        {
            fireSource.clip = clip;
            fireSource.Play();
            return;

        }
    }

    public static void StopFire()
    {
       if(fireSource.isPlaying) fireSource.Stop();
    }

    public static void PlayAlarmSFX()
    {
        if (audioClips.TryGetValue("stationAlarm", out AudioClip clip))
        { 
              sfxSource.PlayOneShot(clip);
              return;

        }
    }

    public static void PlayHose()
    {
        if (audioClips.TryGetValue("fireHose", out AudioClip clip))
        {
            hoseSource.clip = clip;
            hoseSource.Play();
        }
    }

    public static void StopHose()
    {
        if(hoseSource.isPlaying) hoseSource.Stop();
    }


    //stops all music and background fire and hose
    public static void StopAll()
    {
        StopHose();
        StopMusic();
        StopFire();
    }

}

using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using static Unity.VisualScripting.Member;

public static class AudioManager
{
    private class CoroutineRunner : MonoBehaviour { }
    private static CoroutineRunner runner;
    private static Coroutine fadeCoroutine;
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
        RegisterClip("lvl1Music", "Audio/Lvl1BGRMusic");
        RegisterClip("onboardingMusic", "Audio/OnboardingBGRMusic");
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
        musicSource.Stop();
    }

    public static void PlayFire(string name)
    {
        if (audioClips.TryGetValue(name, out AudioClip clip))
        {
            fireSource.clip = clip;
            fireSource.Play();
            return;

        }
    }

    public static void StopFire()
    {
        fireSource.Stop();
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
        if (audioClips.TryGetValue("firingWater", out AudioClip clip))
        {
            hoseSource.clip = clip;
            hoseSource.Play();
        }
    }

    public static void StopHose()
    {
        if (hoseSource == null || !hoseSource.isPlaying) return;
        if (fadeCoroutine != null) runner.StopCoroutine(fadeCoroutine);
        fadeCoroutine = runner.StartCoroutine(FadeOutRoutine(hoseSource, .25f));
    }

    private static IEnumerator FadeOutRoutine(AudioSource source, float duration)
    {
        float startVolume = source.volume;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            source.volume = Mathf.Lerp(startVolume, 0f, elapsed / duration);
            yield return null;
        }

        source.Stop();
        source.volume = startVolume; // Reset volume for the next time it plays
        fadeCoroutine = null;
    }
}

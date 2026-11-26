using UnityEngine;

public class SoundManager : MonoSingleton<SoundManager>
{
    private AudioSource bgmSource;
    private AudioSource sfxSource;

    public void PlayBgm(AudioClip clip)
    {
        bgmSource.Play();
    }

    public void StopBgm()
    {
        bgmSource.Stop();
        bgmSource.clip = null;
    }

    public void PauseBgm()
    {
        bgmSource.Pause();
    }

    public void UnPauseBgm()
    {
        bgmSource.UnPause();
    }

    public void PlaySfx(AudioClip clip)
    {
        sfxSource.Play();
    }

    public void StopSfx()
    {
        sfxSource.Stop();
        sfxSource.clip = null;
    }

    public void PauseSfx()
    {
        sfxSource.Pause();
    }

    public void UnPauseSfx()
    {
        sfxSource.UnPause();
    }
}
using UnityEngine;

public class SfxPlayer : MonoBehaviour // this script exists because audiosource.playclipatpoint ignores the audio mixer
{
    public static SfxPlayer Instance { get; private set; }

    [SerializeField] private AudioSource source;   // this should mainly be used for sfx so put the SFX audio group here
    [SerializeField] private AudioClip clickClip;

    private void Awake() => Instance = this; // intellisense is so intelligent i can't get rid of this line

    public void Play(AudioClip clip, float volume = 1f)
    {
        if (clip != null) source.PlayOneShot(clip, volume);
    }

    public void PlayClick() => Play(clickClip);   // for button on click events (ui stuff)
}
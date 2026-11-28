using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettingsMenu : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private void Start()
    {
        Init(masterSlider, "MasterVolume"); //first time using init. go easy on me
        Init(musicSlider, "MusicVolume");
        Init(sfxSlider, "SFXVolume");
    }

    private void Init(Slider slider, string param)
    {
        slider.SetValueWithoutNotify(PlayerPrefs.GetFloat(param, 1f));
        Apply(param, slider.value);
        slider.onValueChanged.AddListener(v => Apply(param, v));
    }

    private void Apply(string param, float linear)
    {
        mixer.SetFloat(param, Mathf.Log10(Mathf.Max(linear, 0.0001f)) * 20f);
        PlayerPrefs.SetFloat(param, linear);
    }
}
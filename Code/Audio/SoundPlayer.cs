using DG.Tweening;
using ObjectPooling;
using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(AudioSource))]
public class SoundPlayer : PoolableMono
{
    [SerializeField] private AudioMixerGroup _sfxGroup, _musicGroup;

    private AudioSource _audioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    public void PlaySound(SoundSO data)
    {
        if(data.audioType == AudioType.SFX)
        {
            _audioSource.outputAudioMixerGroup = _sfxGroup;
        }
        else if(data.audioType == AudioType.Music)
        {
            _audioSource.outputAudioMixerGroup = _musicGroup;
        }

        _audioSource.volume = data.volume;
        _audioSource.pitch = data.basePitch;
        if(data.randomizePitch)
        {
            _audioSource.pitch +=
                Random.Range(-data.randomPicthModifier, data.randomPicthModifier);
        }
        _audioSource.clip = data.clip;
        _audioSource.loop = data.loop;

        if(!data.loop)
        {
            float time = _audioSource.clip.length + 0.2f;
            DOVirtual.DelayedCall(time, () => PoolManager.Instance.Push(this));
        }
        _audioSource.Play();
    }

    public void StopAndGoPool()
    {
        _audioSource.Stop();
        PoolManager.Instance.Push(this);
    }

    public override void ResetItem()
    {
        
    }
}
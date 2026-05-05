using System;
using System.Collections;
using System.Collections.Generic;
using ObjectPooling;
using UnityEngine;
using UnityEngine.Serialization;

public class GameManager : MonoSingleton<GameManager>
{
    
    [SerializeField] private SoundSO bgmData;


    private void Start()
    {
        PlayBgm();
    }

    private void PlayBgm()
    {
        SoundPlayer soundPlayer = PoolManager.Instance.Pop(PoolingType.SoundPlayer) as SoundPlayer;
        soundPlayer.PlaySound(bgmData);
    }
}

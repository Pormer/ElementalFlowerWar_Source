using System;
using System.Collections.Generic;
using System.Linq;
using ObjectPooling;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private List<EnemyStateSO> enemyStates = new List<EnemyStateSO>();
    private List<Transform> _spawnerTrms = new List<Transform>();

    private float _nextWaveTime;
    [SerializeField] private float maxSpawnTime;
    private float _currentTime;
    private float _currentSpeedTime;

    private int _minCurrentSpawnEnemy;
    private int _maxCurrentSpawnEnemy = 1;

    private bool _isWaveOver;

    #region Boss

    [SerializeField] private EnemyStateSO bossState;
    [SerializeField] private Transform bossSpawnTrm;

    #endregion

    public Action<Health> OnBossSpawned;
    
    private void OnEnable()
    {
        _spawnerTrms = GetComponentsInChildren<Transform>().ToList();
        WaveManager.Instance.OnWaveChanged += HandleNextWave;
        WaveManager.Instance.OnAllWaveEnded += HandleBossTurn;

        _nextWaveTime = maxSpawnTime;
    }

    public void HandleNextWave()
    {
        _minCurrentSpawnEnemy += 2;
        _maxCurrentSpawnEnemy++;

        maxSpawnTime = _nextWaveTime;
    }

    private void Update()
    {
        if(_isWaveOver) return;
        
        _currentTime += Time.deltaTime;
        _currentSpeedTime += Time.deltaTime;
        
        //몬스터 소환
        if (_currentTime > maxSpawnTime)
        {
            int spawnNum = Random.Range(_minCurrentSpawnEnemy, _maxCurrentSpawnEnemy * 2);
            
            //생성
            Enemy enemy = PoolManager.Instance.Pop(PoolingType.Enemy) as Enemy;
            enemy.transform.position = _spawnerTrms[Random.Range(1, _spawnerTrms.Count)].position;
            enemy.Initialize(enemyStates[spawnNum]);

            _currentTime = 0;
        }
        
        //난이도 증가
        if (maxSpawnTime > 1.5f && maxSpawnTime + 14 < _currentSpeedTime)
        {
            maxSpawnTime -= 0.8f;
            _currentSpeedTime = 0;
        }
    }

    private void HandleBossTurn()
    {
        _isWaveOver = true;
        
        Boss boss = PoolManager.Instance.Pop(PoolingType.Boss) as Boss;
        boss.transform.position = bossSpawnTrm.position;
        boss.Initialize(bossState);
        OnBossSpawned?.Invoke(boss.GetComponent<Health>());
    }
}

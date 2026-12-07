using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class WaveEntry
{
    public float startTime = 0f;       // 이 웨이브가 시작되는 시간(초)
    public float duration = 30f;       // 지속 시간(초)
    public float spawnInterval = 1f;   // 스폰 간격(초)
    public int countPerSpawn = 1;      // 한 번에 스폰할 마릿수
    public int enemyHp = 3;            // 적 체력
    public float speedMultiplier = 1f; // 적 속도 배율
}

[CreateAssetMenu(menuName = "Game/Wave Data")]
public class WaveData : ScriptableObject
{
    public List<WaveEntry> waves = new List<WaveEntry>();
}
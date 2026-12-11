using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [SerializeField] private Transform minPos;
    [SerializeField] private Transform maxPos;
    [SerializeField] private int waveNumber;
    [SerializeField] private List<Wave> waves;

    [System.Serializable]
    public class Wave
    {
        public ObjectPooler pool;
        public float spawnRate;
        public float spawnInterval;
        public int objectsPerWave;
        public int spawnObjectCount;
    }


    void Update()
    {
        waves[waveNumber].spawnRate -= GameManager.Instance.adjustedWorldSpeed;
        if (waves[waveNumber].spawnRate <= 0)
        {
            waves[waveNumber].spawnRate += waves[waveNumber].spawnInterval;
            SpawnObject();
        }

        if (waves[waveNumber].spawnObjectCount >= waves[waveNumber].objectsPerWave)
        {
            waveNumber++;
            if (waveNumber >= waves.Count)
            {
                waveNumber = 0;
            }
        }

    }

    private void SpawnObject()
    {
        GameObject spawnedObject = waves[waveNumber].pool.GetPooledObject();
        spawnedObject.transform.position = RandomSpawnPoint();
        //  spawnedObject.transform.rotation = transform.rotation;
        spawnedObject.SetActive(true);
        waves[waveNumber].spawnObjectCount++;
    }

    private Vector2 RandomSpawnPoint()
    {
        Vector2 spawnPoint;
        spawnPoint.x = minPos.position.x;
        spawnPoint.y = Random.Range(minPos.position.y, maxPos.position.y);
        return spawnPoint;

    }
}

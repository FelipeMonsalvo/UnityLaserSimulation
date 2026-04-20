using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    public GameObject targetPrefab;
    public int poolSize = 10;

    public Vector3 spawnAreaCenter;
    public Vector3 spawnAreaSize;

    private List<GameObject> pool = new List<GameObject>();
    private GameObject currentTarget;

    void Start()
    {
        CreatePool();
        SpawnTarget();
    }

    void CreatePool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(targetPrefab);
            obj.SetActive(false);
            pool.Add(obj);
        }
    }

    public void SpawnTarget()
    {
        currentTarget = GetPooledObject();

        Vector3 randomPos = spawnAreaCenter + new Vector3(
            Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2),
            Random.Range(0f, spawnAreaSize.y),
            Random.Range(-spawnAreaSize.z / 2, spawnAreaSize.z / 2)
        );

        currentTarget.transform.position = randomPos;
        currentTarget.SetActive(true);
    }

    GameObject GetPooledObject()
    {
        for (int i = 0; i < pool.Count; i++)
        {
            if (!pool[i].activeInHierarchy)
            {
                return pool[i];
            }
        }

        GameObject obj = Instantiate(targetPrefab);
        obj.SetActive(false);
        pool.Add(obj);
        return obj;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour
{
    private TargetSpawner spawner;
    private bool isHit;

    void Start()
    {
        spawner = FindFirstObjectByType<TargetSpawner>();
    }

    public void Hit()
    {
        if (isHit) return;
        isHit = true;

        gameObject.SetActive(false);

        if (spawner != null)
        {
            spawner.SpawnTarget();
        }

        isHit = false;
    }
}

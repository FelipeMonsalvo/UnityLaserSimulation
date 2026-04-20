using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserShooter : MonoBehaviour
{
    public float range = 100f;

    public LineRenderer lineRenderer;
    public float laserDuration = 0.05f;
    public Transform laserOrigin;
    public ScoreManager scoreManager;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    void Start()
    {
        if (lineRenderer == null)
        {
            lineRenderer = GetComponent<LineRenderer>();
        }
    }
void Shoot()
{
    Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
    RaycastHit hit;

    Vector3 endPoint = ray.origin + ray.direction * range;

    bool didHit = Physics.Raycast(ray, out hit, range);

    if (didHit)
    {
        endPoint = hit.point;

        if (hit.collider.TryGetComponent<Target>(out Target target))
        {
            target.Hit();
            scoreManager.RegisterHit();
        }
        else
        {
            scoreManager.RegisterMiss();
        }
    }
    else
    {
        scoreManager.RegisterMiss();
    }

    StartCoroutine(DrawLaser(laserOrigin.position, endPoint));
}

    IEnumerator DrawLaser(Vector3 start, Vector3 end)
    {
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);
        lineRenderer.enabled = true;

        yield return new WaitForSeconds(laserDuration);

        lineRenderer.enabled = false;
    }
}

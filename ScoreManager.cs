using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using static UnityEngine.GraphicsBuffer;

public class ScoreManager : MonoBehaviour
{
    public int hits = 0;
    public int misses = 0;

    public TMP_Text hitsText;
    public TMP_Text missesText;
    public TMP_Text accuracyText;

    public void RegisterMiss()
    {
        misses++;
        Debug.Log("Shot result: MISS | Hits: " + hits + " Misses: " + misses);
        UpdateUI();
    }

    public void RegisterHit()
    {
        hits++;
        Debug.Log("Shot result: HIT");
        UpdateUI();
    }

    void UpdateUI()
    {
        hitsText.text = "Hits: " + hits;
        missesText.text = "Misses: " + misses;

        float total = hits + misses;
        float accuracy = total > 0 ? (hits / total) * 100f : 0f;

        accuracyText.text = "Accuracy: " + Mathf.RoundToInt(accuracy) + "%";
    }
}

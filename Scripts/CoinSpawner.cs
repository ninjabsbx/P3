
using System.Collections;
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [Header("Coin Prefabs")]
    [SerializeField] GameObject slowCoinPrefab;
    [SerializeField] GameObject fastCoinPrefab;

    [Header("Player")]
    [SerializeField] GameObject player;

    [Header("Spawn Points")]
    [SerializeField] Transform[] spawnPoints;

    [Header("Spawn Settings")]
    [SerializeField] float interval = 2f;
    [SerializeField] float spawnCheckRadius = 1.5f;

    [Header("Spawn Chances")]
    [Range(0, 100)]
    [SerializeField] int fastCoinChance = 30;

    private void Start()
    {
        StartCoroutine(CoinTimer());
    }

    public void Disable()
    {
        StopAllCoroutines();
        gameObject.SetActive(false);
    }

    IEnumerator CoinTimer()
    {
        while (player != null && player.activeSelf)
        {
            SpawnCoin();

            yield return new WaitForSeconds(interval);
        }
    }

    void SpawnCoin()
    {
        if (spawnPoints.Length == 0) return;

        // Find available spawn points
        System.Collections.Generic.List<Transform> availablePoints =
            new System.Collections.Generic.List<Transform>();

        foreach (Transform point in spawnPoints)
        {
            if (point == null) continue;

            Collider[] colliders = Physics.OverlapSphere(
                point.position,
                spawnCheckRadius
            );

            bool occupied = false;

            foreach (Collider col in colliders)
            {
                if (col.GetComponent<Coin>() != null)
                {
                    occupied = true;
                    break;
                }
            }

            if (!occupied)
            {
                availablePoints.Add(point);
            }
        }

        // No available spawn points
        if (availablePoints.Count == 0) return;

        // Choose an available spawn point
        Transform selectedSpawn = availablePoints[
            Random.Range(0, availablePoints.Count)
        ];

        // Choose coin type
        GameObject selectedPrefab;

        if (Random.Range(0, 100) < fastCoinChance)
        {
            selectedPrefab = fastCoinPrefab;
        }
        else
        {
            selectedPrefab = slowCoinPrefab;
        }

        Instantiate(
            selectedPrefab,
            selectedSpawn.position,
            Quaternion.identity
        );
    }
}

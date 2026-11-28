using UnityEngine;
using System.Collections;

public class WaveSpawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    public int totalWaves = 5;

    private int currentWave = 1;

    public HQHealth hq;

    IEnumerator Start()
    {
        while (currentWave <= totalWaves)
        {
            int enemyCount = currentWave * 3;

            Debug.Log("Wave " + currentWave);

            for (int i = 0; i < enemyCount; i++)
            {
                Instantiate(
                    enemyPrefab,
                    transform.position,
                    Quaternion.identity
                );

                yield return new WaitForSeconds(1f);
            }

            yield return new WaitForSeconds(8f);

            currentWave++;
        }

        StartCoroutine(CheckForWin());
    }

    IEnumerator CheckForWin()
    {
        while (FindObjectsOfType<EnemyHealth>().Length > 0)
        {
            yield return null;
        }

        hq.WinGame();
    }
}

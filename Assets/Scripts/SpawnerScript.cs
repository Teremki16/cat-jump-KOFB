using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerScript : MonoBehaviour
{
    [SerializeField] GameObject platformPref;
    [SerializeField] GameObject coinPref;
    [SerializeField] int platformCount = 10;
    [SerializeField] float gap = 3;
    [SerializeField] GameObject[] bonusPlatforms;

    Vector3 nextSpawnPos;
    void GenerateLevel(Vector3 startPos)
    {
        for (int i = 0; i < platformCount; i++) {
            float posX = Random.Range(-3f, 3f);
            Vector3 pos = new Vector3(posX + startPos.x, (i * gap)+ startPos.y, 0f);
            if (Random.Range(0, 101) > 20)
            {
                Instantiate(platformPref, pos, Quaternion.identity);
            }else {
              int randomIndex = Random.Range(0, bonusPlatforms.Length);
                Instantiate(bonusPlatforms[randomIndex], pos, Quaternion.identity);
            }

            if (i % 5 == 0)
            {
                Instantiate(coinPref, pos + Vector3.up, Quaternion.identity);
            }
        }
        nextSpawnPos = startPos + Vector3.up * (platformCount * gap);
    }
    private void Start()
    {
        GenerateLevel(transform.position);
    }

    private void Update()
    {
        Vector3 playerPos = FindObjectOfType<PlayerScript>().transform.position;
        if(playerPos.y > nextSpawnPos.y - (gap * 3))
        {
            
            GenerateLevel(nextSpawnPos);
            
        }
    }
}

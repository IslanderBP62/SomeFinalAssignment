using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpawnpointScript : MonoBehaviour
{
    // This code is recycled from the spawner prefab from the midterm.
    
    // Variables
    public int SpawnTypeRandom;
    public float Countdown;
    public float SpawnTime;
    public float SpawnRate = 10.0f;
    public GameObject MonsterDefault;
    public GameObject MonsterFast;
    
    void Start()
    {
        // Randomize the spawner time from the very beginning.
        Countdown = Random.Range(0.5f, SpawnRate);
    }
    
    void Update()
    {
        Countdown -= Time.deltaTime;
        
        if (Countdown <= 0)
        {
            // Spawn monsters.
            SpawnTypeRandom = Random.Range(1, 12);
            if (SpawnTypeRandom >= 1 && SpawnTypeRandom <= 9)
            {
                Instantiate(MonsterDefault, transform.position, Quaternion.identity);
            }
            if (SpawnTypeRandom >= 10)
            {
                Instantiate(MonsterFast, transform.position, Quaternion.identity);
            }
            
            // Randomize and reset the timer.
            SpawnTime = Random.Range(0.5f, SpawnRate);
            Countdown = SpawnTime;
        }
    }
}

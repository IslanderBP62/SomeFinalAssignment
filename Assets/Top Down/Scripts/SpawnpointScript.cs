using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpawnpointScript : MonoBehaviour
{
    // This code is recycled from the spawner prefab from the midterm.
    
    // Variables
    public int SpawnTypeRandom;
    public bool SpawnerEnabled = true;
    public float Countdown;
    public float SpawnTime;
    public float SpawnRate = 10.0f;
    public GameObject MonsterDefault;
    public GameObject MonsterFast;
    public GameObject MonsterBrute;
    
    void Start()
    {
        // Randomize the spawner time from the very beginning
        Countdown = Random.Range(0.5f, SpawnRate);
    }
    
    void Update()
    {
        // If the spawner is active
        if (SpawnerEnabled == true)
        {
            Countdown -= Time.deltaTime;
            if (Countdown <= 0)
            {
                // Roll a random value to determine a monster type to spawn
                SpawnTypeRandom = Random.Range(1, 13);
                
                // Spawn a Zombie
                if (SpawnTypeRandom >= 1 && SpawnTypeRandom <= 9)
                {Instantiate(MonsterDefault, transform.position, Quaternion.identity);}
                
                // Spawn a Skeleton
                if (SpawnTypeRandom >= 10 && SpawnTypeRandom <= 11)
                {Instantiate(MonsterFast, transform.position, Quaternion.identity);}
                
                // Spawn a Brute
                if (SpawnTypeRandom == 12)
                {Instantiate(MonsterBrute, transform.position, Quaternion.identity);}
                
                // Randomize and reset the timer
                SpawnTime = Random.Range(0.5f, SpawnRate);
                Countdown = SpawnTime;
            }
        }
    }
}

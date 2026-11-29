using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpawnpointScript : MonoBehaviour
{
    // This code is recycled from the spawner prefab from the midterm.
    
    // Variables
    public float Countdown;
    public float SpawnTime;
    public float SpawnRate = 10.0f;
    public GameObject EntityToSpawn;
    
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
            // Spawn the entity.
            Instantiate(EntityToSpawn, transform.position, Quaternion.identity);
            
            // Randomize and reset the timer.
            SpawnTime = Random.Range(0.5f, SpawnRate);
            Countdown = SpawnTime;
        }
    }
}

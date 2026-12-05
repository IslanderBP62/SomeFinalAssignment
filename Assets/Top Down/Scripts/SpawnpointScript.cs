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
    public float SpawnRate;
    
    // Monster types
    public GameObject MonsterDefault;
    public GameObject MonsterFast;
    public GameObject MonsterBrute;
    public GameObject MonsterGoblin;
    public GameObject MonsterBoss;
    
    // Player & Base
    public PlayerMovement Player;
    public BaseScript Base;
    
    void Start()
    {
        // Randomize the spawner time from the very beginning
        Countdown = Random.Range(0.2f, SpawnRate);
        Player = FindFirstObjectByType<PlayerMovement>();
        Base = FindFirstObjectByType<BaseScript>();
    }
    
    void Update()
    {
        // If the spawner is active
        if (SpawnerEnabled == true)
        {
            Countdown -= Time.deltaTime;
            if (Countdown <= 0)
            {
                if (Base.ElapsedTime < 45)
                {
                    SpawnRate = 30.0f;
                    SpawnerStage1();
                }
                else if (Base.ElapsedTime < 120)
                {
                    SpawnRate = 25.0f;
                    SpawnerStage2();
                }
                else if (Base.ElapsedTime < 240)
                {
                    SpawnRate = 20.0f;
                    SpawnerStage3();
                }
                else
                {
                    SpawnRate = 15.0f;
                    SpawnerStage4();
                }
                Countdown = SpawnTime;
            }
        }
    }
    
    public void SpawnerStage1()
    {
        // Roll a random value to determine a monster type to spawn
        SpawnTypeRandom = Random.Range(1, 21);
        
        // Spawn a Zombie
        if (SpawnTypeRandom <= 19)
        {Instantiate(MonsterDefault, transform.position, Quaternion.identity);}
        
        // Spawn a Skeleton
        if (SpawnTypeRandom >= 20)
        {Instantiate(MonsterFast, transform.position, Quaternion.identity);}
        
        // Randomize and reset the timer
        SpawnTime = Random.Range(2.0f, SpawnRate);
    }
    
    public void SpawnerStage2()
    {
        // Roll a random value to determine a monster type to spawn
        SpawnTypeRandom = Random.Range(1, 21);
        
        // Spawn a Zombie
        if (SpawnTypeRandom <= 14)
        {Instantiate(MonsterDefault, transform.position, Quaternion.identity);}
        
        // Spawn a Skeleton
        if (SpawnTypeRandom >= 15)
        {Instantiate(MonsterFast, transform.position, Quaternion.identity);}
        
        // Randomize and reset the timer
        SpawnTime = Random.Range(1.0f, SpawnRate);
    }
    
    public void SpawnerStage3()
    {
        // Roll a random value to determine a monster type to spawn
        SpawnTypeRandom = Random.Range(1, 21);
        
        // Spawn a Zombie
        if (SpawnTypeRandom >= 1 && SpawnTypeRandom <= 10)
        {Instantiate(MonsterDefault, transform.position, Quaternion.identity);}
        
        // Spawn a Skeleton
        if (SpawnTypeRandom >= 11 && SpawnTypeRandom <= 15)
        {Instantiate(MonsterFast, transform.position, Quaternion.identity);}
        
        // Spawn a Brute
        if (SpawnTypeRandom >= 16 && SpawnTypeRandom <= 19)
        {Instantiate(MonsterBrute, transform.position, Quaternion.identity);}
        
        // Spawn a Goblin
        if (SpawnTypeRandom == 20)
        {Instantiate(MonsterGoblin, transform.position, Quaternion.identity);}
        
        // Randomize and reset the timer
        SpawnTime = Random.Range(0.5f, SpawnRate);
    }
    
    public void SpawnerStage4()
    {
        // Roll a random value to determine a monster type to spawn
        SpawnTypeRandom = Random.Range(1, 21);
        
        // Spawn a Zombie
        if (SpawnTypeRandom >= 1 && SpawnTypeRandom <= 5)
        {Instantiate(MonsterDefault, transform.position, Quaternion.identity);}
        
        // Spawn a Skeleton
        if (SpawnTypeRandom >= 6 && SpawnTypeRandom <= 12)
        {Instantiate(MonsterFast, transform.position, Quaternion.identity);}
        
        // Spawn a Brute
        if (SpawnTypeRandom >= 13 && SpawnTypeRandom <= 18)
        {Instantiate(MonsterBrute, transform.position, Quaternion.identity);}
        
        // Spawn a Goblin
        if (SpawnTypeRandom >= 19)
        {Instantiate(MonsterGoblin, transform.position, Quaternion.identity);}
        
        // Randomize and reset the timer
        SpawnTime = Random.Range(0.5f, SpawnRate);
    }
    
    public void SpawnerStage5()
    {
        // Roll a random value to determine a monster type to spawn
        SpawnTypeRandom = Random.Range(1, 21);
        
        // Spawn a Skeleton
        if (SpawnTypeRandom >= 1 && SpawnTypeRandom <= 9)
        {Instantiate(MonsterFast, transform.position, Quaternion.identity);}
        
        // Spawn a Brute
        if (SpawnTypeRandom >= 10 && SpawnTypeRandom <= 18)
        {Instantiate(MonsterBrute, transform.position, Quaternion.identity);}
        
        // Spawn a Goblin
        if (SpawnTypeRandom >= 19)
        {Instantiate(MonsterGoblin, transform.position, Quaternion.identity);}
        
        // Randomize and reset the timer
        SpawnTime = Random.Range(0.5f, SpawnRate);
    }
}

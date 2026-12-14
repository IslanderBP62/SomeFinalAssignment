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
    
    public int MonsterWave = 0;
    public float WaveCountdown;
    public float WaveRate;
    public int WaveCount;
    
    // Monster types
    public GameObject MonsterDefault;
    public GameObject MonsterDefault2;
    public GameObject MonsterFast;
    public GameObject MonsterBrute;
    public GameObject MonsterGoblin;
    public GameObject MonsterBaby;
    public GameObject MonsterSlime;
    public GameObject MonsterSlime2;
    public GameObject MonsterFast2;
    public GameObject MonsterGhost;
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
                else if (Base.ElapsedTime < 300)
                {
                    SpawnRate = 18.0f;
                    SpawnerStage4();
                }
                else if (Base.ElapsedTime < 390)
                {
                    SpawnRate = 16.0f;
                    SpawnerStage5();
                }
                else if (Base.ElapsedTime < 480)
                {
                    SpawnRate = 14.0f;
                    SpawnerStage6();
                }
                else if (Base.ElapsedTime < 530)
                {
                    SpawnRate = 12.0f;
                    SpawnerStage7();
                }
                else if (Base.ElapsedTime < 580)
                {
                    SpawnRate = 10.0f;
                    SpawnerStage8();
                }
                else
                {
                    SpawnRate = 30.0f;
                }
                Countdown = SpawnTime;
            }
            
            if (MonsterWave != 0 && WaveCount > 0)
            {
                WaveCountdown -= Time.deltaTime;
                if (WaveCountdown <= 0)
                {
                    if (MonsterWave == 1)
                    {Instantiate(MonsterDefault, transform.position, Quaternion.identity);}
                    if (MonsterWave == 2)
                    {Instantiate(MonsterBaby, transform.position, Quaternion.identity);}
                    if (MonsterWave == 3)
                    {Instantiate(MonsterFast2, transform.position, Quaternion.identity);}
                    WaveCountdown = WaveRate;
                    WaveCount -= 1;
                }
                if (WaveCount <= 0)
                {
                    MonsterWave = 0;
                }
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
        SpawnTime = Random.Range(1.75f, SpawnRate);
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
        
        // Spawn a Buffed Zombie
        if (SpawnTypeRandom == 16 && SpawnTypeRandom <= 17)
        {Instantiate(MonsterDefault2, transform.position, Quaternion.identity);}
        
        // Spawn a Brute
        if (SpawnTypeRandom >= 18 && SpawnTypeRandom <= 19)
        {Instantiate(MonsterBrute, transform.position, Quaternion.identity);}
        
        // Spawn a Goblin
        if (SpawnTypeRandom == 20)
        {Instantiate(MonsterGoblin, transform.position, Quaternion.identity);}
        
        // Randomize and reset the timer
        SpawnTime = Random.Range(1.5f, SpawnRate);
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
        
        // Spawn a Buffed Zombie
        if (SpawnTypeRandom == 13 && SpawnTypeRandom <= 16)
        {Instantiate(MonsterDefault2, transform.position, Quaternion.identity);}
        
        // Spawn a Brute
        if (SpawnTypeRandom >= 17 && SpawnTypeRandom <= 18)
        {Instantiate(MonsterBrute, transform.position, Quaternion.identity);}
        
        // Spawn a Goblin
        if (SpawnTypeRandom >= 19)
        {Instantiate(MonsterGoblin, transform.position, Quaternion.identity);}
        
        // Randomize and reset the timer
        SpawnTime = Random.Range(1.25f, SpawnRate);
    }
    
    public void SpawnerStage5()
    {
        // Roll a random value to determine a monster type to spawn
        SpawnTypeRandom = Random.Range(1, 21);
        
        // Spawn a Skeleton
        if (SpawnTypeRandom >= 1 && SpawnTypeRandom <= 9)
        {Instantiate(MonsterFast, transform.position, Quaternion.identity);}
        
        // Spawn a Buffed Zombie
        if (SpawnTypeRandom == 10 && SpawnTypeRandom <= 12)
        {Instantiate(MonsterDefault2, transform.position, Quaternion.identity);}
        
        // Spawn a Brute
        if (SpawnTypeRandom >= 13 && SpawnTypeRandom <= 15)
        {Instantiate(MonsterBrute, transform.position, Quaternion.identity);}
        
        // Spawn a Baby
        if (SpawnTypeRandom >= 16 && SpawnTypeRandom <= 18)
        {Instantiate(MonsterBaby, transform.position, Quaternion.identity);}
        
        // Spawn a Goblin
        if (SpawnTypeRandom >= 19)
        {Instantiate(MonsterGoblin, transform.position, Quaternion.identity);}
        
        // Randomize and reset the timer
        SpawnTime = Random.Range(1.0f, SpawnRate);
    }
    
    public void SpawnerStage6()
    {
        // Roll a random value to determine a monster type to spawn
        SpawnTypeRandom = Random.Range(1, 21);
        
        // Spawn a Skeleton
        if (SpawnTypeRandom >= 1 && SpawnTypeRandom <= 6)
        {Instantiate(MonsterFast, transform.position, Quaternion.identity);}
                        
        // Spawn a Dark Skeleton
        if (SpawnTypeRandom >= 7 && SpawnTypeRandom <= 8)
        {Instantiate(MonsterFast2, transform.position, Quaternion.identity);}
        
        // Spawn a Buffed Zombie
        if (SpawnTypeRandom == 9 && SpawnTypeRandom <= 10)
        {Instantiate(MonsterDefault2, transform.position, Quaternion.identity);}
        
        // Spawn a Brute
        if (SpawnTypeRandom >= 11 && SpawnTypeRandom <= 13)
        {Instantiate(MonsterBrute, transform.position, Quaternion.identity);}
        
        // Spawn a Baby
        if (SpawnTypeRandom >= 14 && SpawnTypeRandom <= 18)
        {Instantiate(MonsterBaby, transform.position, Quaternion.identity);}
        
        // Spawn a Goblin
        if (SpawnTypeRandom == 19)
        {Instantiate(MonsterGoblin, transform.position, Quaternion.identity);}
        
        // Spawn a Slime
        if (SpawnTypeRandom == 20)
        {Instantiate(MonsterSlime, transform.position, Quaternion.identity);}
        
        // Randomize and reset the timer
        SpawnTime = Random.Range(0.5f, SpawnRate);
    }
    
    public void SpawnerStage7()
    {
        // Roll a random value to determine a monster type to spawn
        SpawnTypeRandom = Random.Range(1, 41);
        
        // Spawn a Buffed Zombie
        if (SpawnTypeRandom == 1 && SpawnTypeRandom <= 7)
        {Instantiate(MonsterDefault2, transform.position, Quaternion.identity);}
        
        // Spawn a Brute
        if (SpawnTypeRandom >= 8 && SpawnTypeRandom <= 12)
        {Instantiate(MonsterBrute, transform.position, Quaternion.identity);}
        
        // Spawn a Baby
        if (SpawnTypeRandom >= 13 && SpawnTypeRandom <= 24)
        {Instantiate(MonsterBaby, transform.position, Quaternion.identity);}
                
        // Spawn a Dark Skeleton
        if (SpawnTypeRandom >= 25 && SpawnTypeRandom <= 33)
        {Instantiate(MonsterFast2, transform.position, Quaternion.identity);}
        
        // Spawn a Goblin
        if (SpawnTypeRandom == 34 && SpawnTypeRandom <= 35)
        {Instantiate(MonsterGoblin, transform.position, Quaternion.identity);}
        
        // Spawn a Slime
        if (SpawnTypeRandom == 36 && SpawnTypeRandom <= 37)
        {Instantiate(MonsterSlime, transform.position, Quaternion.identity);}
        
        // Spawn a Cavern Slime
        if (SpawnTypeRandom >= 38 && SpawnTypeRandom <= 39)
        {Instantiate(MonsterSlime2, transform.position, Quaternion.identity);}
        
        // Spawn a Ghost
        if (SpawnTypeRandom == 40)
        {Instantiate(MonsterGhost, transform.position, Quaternion.identity);}
        
        // Randomize and reset the timer
        SpawnTime = Random.Range(0.25f, SpawnRate);
    }
    
    public void SpawnerStage8()
    {
        // Roll a random value to determine a monster type to spawn
        SpawnTypeRandom = Random.Range(1, 41);
        
        // Spawn a Buffed Zombie
        if (SpawnTypeRandom == 1 && SpawnTypeRandom <= 4)
        {Instantiate(MonsterDefault2, transform.position, Quaternion.identity);}
        
        // Spawn a Brute
        if (SpawnTypeRandom >= 5 && SpawnTypeRandom <= 8)
        {Instantiate(MonsterBrute, transform.position, Quaternion.identity);}
        
        // Spawn a Baby
        if (SpawnTypeRandom >= 9 && SpawnTypeRandom <= 18)
        {Instantiate(MonsterBaby, transform.position, Quaternion.identity);}
                
        // Spawn a Dark Skeleton
        if (SpawnTypeRandom >= 19 && SpawnTypeRandom <= 31)
        {Instantiate(MonsterFast2, transform.position, Quaternion.identity);}
        
        // Spawn a Goblin
        if (SpawnTypeRandom >= 32 && SpawnTypeRandom <= 33)
        {Instantiate(MonsterGoblin, transform.position, Quaternion.identity);}
        
        // Spawn a Slime
        if (SpawnTypeRandom >= 34 && SpawnTypeRandom <= 36)
        {Instantiate(MonsterSlime, transform.position, Quaternion.identity);}
        
        // Spawn a Cavern Slime
        if (SpawnTypeRandom >= 37 && SpawnTypeRandom <= 38)
        {Instantiate(MonsterSlime2, transform.position, Quaternion.identity);}
        
        // Spawn a Ghost
        if (SpawnTypeRandom >= 39 && SpawnTypeRandom <= 40)
        {Instantiate(MonsterGhost, transform.position, Quaternion.identity);}
        
        // Randomize and reset the timer
        SpawnTime = Random.Range(0.25f, SpawnRate);
    }
    
    public void MonsterWave1()
    {
        WaveCountdown = 0.0f;
        WaveRate = 8.0f;
        WaveCount += 5;
        MonsterWave = 1;
    }
    
    public void MonsterWave2()
    {
        WaveCountdown = 0.5f;
        WaveRate = 6.5f;
        WaveCount += 5;
        MonsterWave = 2;
    }
    
    public void MonsterWave3()
    {
        WaveCountdown = 1.0f;
        WaveRate = 5.0f;
        WaveCount += 5;
        MonsterWave = 3;
    }
    
    
    
    public void SpawnBoss()
    {
        Instantiate(MonsterBoss, transform.position, Quaternion.identity);
    }
}

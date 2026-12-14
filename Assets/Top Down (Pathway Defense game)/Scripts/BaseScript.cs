using UnityEngine;

public class BaseScript : MonoBehaviour
{
    // Base-specific stats
    public int BaseHealth;
    public bool BaseDestroyed = false;
    public bool HordeAlerted1 = false;
    public bool HordeAlerted2 = false;
    public bool HordeAlerted3 = false;
    public bool Endgame = false;
    public int ElapsedTimeMinute;
    public int ElapsedTimeSecond;
    public int ElapsedTime;
    public float ElapsedTimeClock;
    
    // Sound effects
    public AudioSource AS;
    public AudioClip DamageSFX;
    public AudioClip DestroyedSFX;
    public AudioClip HordeSFX;
    
    public PlayerMovement Player;
    public PathwayTriggerScript PathwayTrigger;
    
    // Spawnpoints
    public SpawnpointScript Left2Spawnpoint;
    public SpawnpointScript Left1Spawnpoint;
    public SpawnpointScript CenterSpawnpoint;
    public SpawnpointScript Right1Spawnpoint;
    public SpawnpointScript Right2Spawnpoint;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ElapsedTimeClock -= Time.deltaTime;
        
        if (ElapsedTimeClock <= 0)
        {
            ElapsedTime++;
            ElapsedTimeSecond++;
            ElapsedTimeClock = 1.0f;
            if (ElapsedTimeSecond >= 60)
            {
                ElapsedTimeMinute++;
                ElapsedTimeSecond -= 60;
            }
            Player.UpdateElapsedTime();
        }
        
        if (ElapsedTime >= 600 && Endgame == false)
        {
            EnterEndgame();
        }
        
        if (ElapsedTime >= 180 && PathwayTrigger.MonsterRanPastMe == false && HordeAlerted1 == false)
        {
            AlertTheHorde1();
        }
        
        if (ElapsedTime >= 300 && PathwayTrigger.MonsterRanPastMe == false && HordeAlerted2 == false)
        {
            AlertTheHorde2();
        }
        
        if (ElapsedTime >= 500 && PathwayTrigger.MonsterRanPastMe == false && HordeAlerted3 == false)
        {
            AlertTheHorde3();
        }
    }
    
    // If a monster has reached us
    public void Attacked()
    {
        // Take damage
        if (BaseHealth > 0)
        {
            BaseHealth -= 1;
            AS.PlayOneShot(DamageSFX);
            Player.UpdateBaseHealth();
        }
        
        // If our health is depleted we lost :(
        if (BaseHealth <= 0 && BaseDestroyed == false)
        {
            AS.PlayOneShot(DestroyedSFX);
            BaseDestroyed = true;
            // Destroy(gameObject);
        }
    }
    
    // If a boss has reached us
    public void AttackedByBoss()
    {
        BaseHealth -= 999;
        AS.PlayOneShot(DamageSFX);
        AS.PlayOneShot(DestroyedSFX);
        Player.UpdateBaseHealth();
        BaseDestroyed = true;
    }
    
    // If we reached 10 minutes, spawn da boss
    public void EnterEndgame()
    {
        Endgame = true;
        CenterSpawnpoint.SpawnBoss();
        
        Left1Spawnpoint.MonsterWave3();
        Left2Spawnpoint.MonsterWave3();
        CenterSpawnpoint.MonsterWave3();
        Right1Spawnpoint.MonsterWave3();
        Right2Spawnpoint.MonsterWave3();
    }
    
    public void AlertTheHorde1()
    {
        HordeAlerted1 = true;
        AS.PlayOneShot(HordeSFX);
        
        Left1Spawnpoint.MonsterWave1();
        Left2Spawnpoint.MonsterWave1();
        CenterSpawnpoint.MonsterWave1();
        Right1Spawnpoint.MonsterWave1();
        Right2Spawnpoint.MonsterWave1();
    }
    
    public void AlertTheHorde2()
    {
        HordeAlerted2 = true;
        AS.PlayOneShot(HordeSFX);
        
        Left1Spawnpoint.MonsterWave2();
        Left2Spawnpoint.MonsterWave2();
        CenterSpawnpoint.MonsterWave2();
        Right1Spawnpoint.MonsterWave2();
        Right2Spawnpoint.MonsterWave2();
    }
    
    public void AlertTheHorde3()
    {
        HordeAlerted3 = true;
        AS.PlayOneShot(HordeSFX);
        
        Left1Spawnpoint.MonsterWave3();
        Left2Spawnpoint.MonsterWave3();
        CenterSpawnpoint.MonsterWave3();
        Right1Spawnpoint.MonsterWave3();
        Right2Spawnpoint.MonsterWave3();
    }
}

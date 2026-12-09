using UnityEngine;

public class BaseScript : MonoBehaviour
{
    // Base-specific stats
    public int BaseHealth;
    public bool BaseDestroyed = false;
    public bool Endgame = false;
    public int ElapsedTimeMinute;
    public int ElapsedTimeSecond;
    public int ElapsedTime;
    public float ElapsedTimeClock;
    
    // Sound effects
    public AudioSource AS;
    public AudioClip DamageSFX;
    public AudioClip DestroyedSFX;
    
    // Player
    public PlayerMovement Player;
    public SpawnpointScript CenterSpawnpoint;
    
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
    }
}

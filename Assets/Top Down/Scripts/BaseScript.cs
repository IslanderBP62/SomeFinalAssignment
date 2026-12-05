using UnityEngine;

public class BaseScript : MonoBehaviour
{
    // Base-specific stats
    public int BaseHealth;
    public bool BaseDestroyed = false;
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
}

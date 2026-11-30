using UnityEngine;

public class BaseScript : MonoBehaviour
{
    // Base-specific stats
    public int BaseHealth;
    public bool BaseDestroyed = false;
    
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

using UnityEngine;

public class HazardSlowScript : MonoBehaviour
{
    // public AudioSource AS;
    // public AudioClip HitSFX;
    public float Countdown;
    
    void Start()
    {
        // AS.PlayOneShot(HitSFX);
    }
    
    void Update()
    {
        Countdown -= Time.deltaTime;
        
        if (Countdown <= 0)
        {
            Destroy(gameObject);
        }
    }
}

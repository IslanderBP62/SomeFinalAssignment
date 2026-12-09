using UnityEngine;

public class HazardSlowScript : MonoBehaviour
{
    public AudioSource AS;
    public AudioClip SpawnedSFX;
    public float Countdown;
    
    void Start()
    {
        AS.PlayOneShot(SpawnedSFX);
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

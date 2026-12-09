using UnityEngine;

public class BossScript : MonoBehaviour
{
    
    // The boss is basically a moving spawner entity.
    
    // Variables
    public bool SpawnMinions = true;
    public bool BossMusicPlayed = false;
    public float Countdown;
    public float SpawnTime;
    public float SpawnRate;
    
    public MonsterController MovementScript;
    public GameObject Minion;
    
    // Game objects
    public PlayerMovement Player;
    public BaseScript Base;
    public MusicPlayerScript MusicPlayer;
     
    // Sound effects
    public AudioSource AS;
    public AudioClip SpawnedSFX;
    
    void Start()
    {
        // Randomize the spawner time from the very beginning
        Countdown = 1.0f;
        Player = FindFirstObjectByType<PlayerMovement>();
        Base = FindFirstObjectByType<BaseScript>();
        MusicPlayer = FindFirstObjectByType<MusicPlayerScript>();
        MusicPlayer = FindFirstObjectByType<MusicPlayerScript>();
        AS.PlayOneShot(SpawnedSFX);
    }

    // Update is called once per frame
    void Update()
    {
        if (SpawnMinions == true)
        {
            Countdown -= Time.deltaTime;
            if (Countdown <= 0)
            {
                // Spawn minions
                Instantiate(Minion, transform.position, Quaternion.identity);
                
                if (MovementScript.Health <= 150) // less than 150/200 HP
                {
                    SpawnRate = 8.0f;
                }
                if (MovementScript.Health <= 100) // less than 100/200 HP
                {
                    SpawnRate = 6.0f;
                }
                if (MovementScript.Health <= 50) // less than 50/200 HP
                {
                    SpawnRate = 4.0f;
                }
                
                // Randomize and reset the timer
                SpawnTime = Random.Range(2.0f, SpawnRate);
                Countdown = SpawnTime;
                
                if (BossMusicPlayed == false)
                {
                    MusicPlayer.StartBossTheme();
                    BossMusicPlayed = true;
                }
            }
        }
        
        
    }
    
    // When I am killed...
    public void Died()
    {
        Vector3 offsetVectorX = new Vector3(1.0f, 0.0f, 0.0f);
        Vector3 offsetVectorY = new Vector3(0.0f, 1.0f, 0.0f);
        Vector3 offset1 = transform.position;
        Vector3 offset2 = transform.position;
        Vector3 offset3 = transform.position;
        Vector3 offset4 = transform.position;
        
        offset1 = offset1 + offsetVectorX;
        offset2 = offset2 - offsetVectorX;
        offset3 = offset3 + offsetVectorY;
        offset4 = offset4 - offsetVectorY;
        
        // ...spawn some last-ditch minions
        Instantiate(Minion, transform.position, Quaternion.identity);
        Instantiate(Minion, offset1, Quaternion.identity);
        Instantiate(Minion, offset2, Quaternion.identity);
        Instantiate(Minion, offset3, Quaternion.identity);
        Instantiate(Minion, offset4, Quaternion.identity);
    }
}

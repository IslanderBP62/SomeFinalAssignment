using UnityEngine;

public class BossScript : MonoBehaviour
{
    
    // The boss is basically a moving spawner entity.
    
    // Variables
    public bool SpawnMinions = true;
    public bool GunEnabled = true;
    public bool BossMusicPlayed = false;
    public float Countdown;
    public float SpawnTime;
    public float SpawnRate;
    
    public float GunAccuracy = 0.65f;
    public float GunCooldownValue;
    public float GunCooldownTimer;
    public float GunCooldownMax;
    
    public MonsterController MovementScript;
    
    // Game objects
    public BossProjectileController BossBulletPrefab;
    public GameObject Minion;
    public PlayerMovement Player;
    public BaseScript Base;
    public MusicPlayerScript MusicPlayer;
     
    // Sound effects
    public AudioSource AS;
    public AudioClip SpawnedSFX;
    public AudioClip SpitSFX;
    
    void Start()
    {
        // Randomize the spawner time from the very beginning
        Countdown = 1.0f;
        GunCooldownValue = GunCooldownMax;
        GunCooldownTimer = GunCooldownMax;
        
        Player = FindFirstObjectByType<PlayerMovement>();
        Base = FindFirstObjectByType<BaseScript>();
        MusicPlayer = FindFirstObjectByType<MusicPlayerScript>();
        AS.PlayOneShot(SpawnedSFX);
    }

    // Update is called once per frame
    void Update()
    {
        if (MovementScript.Health <= 150 && MovementScript.Health > 100) // less than 150/200 HP
        {
            SpawnRate = 8.0f;
            GunCooldownMax = 10.0f;
            GunAccuracy = 0.85f;
        }
        if (MovementScript.Health <= 100 && MovementScript.Health > 50) // less than 100/200 HP
        {
            SpawnRate = 6.0f;
            GunCooldownMax = 8.0f;
            GunAccuracy = 1.0f;
        }
        if (MovementScript.Health <= 50 && MovementScript.Health > 20) // less than 50/200 HP
        {
            SpawnRate = 4.0f;
            GunCooldownMax = 4.0f;
            GunAccuracy = 1.5f;
        }
        if (MovementScript.Health <= 20) // less than 20/200 HP
        {
            SpawnRate = 4.0f;
            GunCooldownMax = 2.0f;
            GunAccuracy = 2.0f;
        }
        
        if (SpawnMinions == true)
        {
            Countdown -= Time.deltaTime;
            if (Countdown <= 0)
            {
                // Spawn minions
                Instantiate(Minion, transform.position, Quaternion.identity);
                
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
        
        if (GunEnabled == true)
        {
            GunCooldownValue -= Time.deltaTime;
            if (GunCooldownValue <= 0)
            {
                ShootBullet();
            }
        }
    }
    
    public void ShootBullet()
    {   
        // Where the player?
        Vector3 pos = Player.PlayerTransform.position;
        // Bit of math calculations that are part of the sample code.
        float angle = Mathf.Atan2(pos.y-transform.position.y, pos.x-transform.position.x) * Mathf.Rad2Deg;
        
        // Don't divide accuracy by zero!!!
        if (GunAccuracy == 0)
        {
            GunAccuracy = 0.01f;
        }
        
        // Calculate accuracy
        float accval;
        float accrange;
        accrange = 1 / GunAccuracy;
        accrange = accrange * 5;
        accval = Random.Range(-accrange, accrange);
        angle = angle + accval;
        
        // Spawn the bullet
        Instantiate(BossBulletPrefab, transform.position, Quaternion.Euler(0, 0, angle));
        
        // AS.PlayOneShot(SpitSFX);
        
        // Randomize and reset the timer
        GunCooldownTimer = Random.Range(1.0f, GunCooldownMax);
        GunCooldownValue = GunCooldownTimer;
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

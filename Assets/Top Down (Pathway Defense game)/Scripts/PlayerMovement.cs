using System;
using System.Collections;
using System.Collections.Generic;
using Random = UnityEngine.Random;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    
    public static PlayerMovement Player;
    public BaseScript Base;
    public CursorScript Cursor;
    public BossScript Boss;
    
    public Rigidbody2D RB;
    public SpriteRenderer SR;
    public Transform BodyTransform;
    public Transform PlayerTransform;
    public Transform CursorTransform;
    public ProjectileController BulletPrefab;
    public ProjectileController ShotgunBulletPrefab;
    public SlowBombController SlowBombPrefab;
        
    // Text meshes
    public TextMeshPro AmmoCounter;
    public TextMeshPro ShotgunAmmoCounter;
    public TextMeshPro BaseHealth;
    public TextMeshPro ElapsedTimeText;
    public TextMeshPro ReloadIndicator;
    public TextMeshPro BossHealth;
    
    public TextMeshPro KeyWarnText;
    public TextMeshPro KeyShootText;
    public TextMeshPro KeyShoot2Text;
    public TextMeshPro KeyMoveText;
    public TextMeshPro SlowBombText;
    public TextMeshPro UpgradeGunText;
    public TextMeshPro ReloadShotgunText;
    
    public TextMeshPro FinalElapsedTimeText;
    public TextMeshPro FinalMoneyText;
    public TextMeshPro FinalBaseHealthText;
    
    // Player-specific stats
    public int PlayerTowerPosition;
    public int Money;
    public bool GameActive;
    public bool GunEnabled = true;
    public bool TutorialTextVisible = true;
    public bool IsGunFullAuto = false;
    public float GunAccuracy;
    public float GunCooldownValue;
    public float GunCooldownTimer;
    public int GunAmmoLeft;
    public int GunAmmoMax;
    public bool IsGunReloading = false;
    public bool GunReadySFXPlayed = false;
    public float GunReloadValue;
    public float GunReloadTimer;
    public float GunAccuracyIncreaseValue;
    public float GunAccuracyIncreaseTimer;
    public float ShotgunAccuracy;
    public float ShotgunCooldownTimer = 0;
    public int ShotgunAmmo = 0;
    public bool SlowBombCooldown = false;
    public float SlowBombCooldownTimer;
    public bool IsDamaged = false;
    public float DamagedTimer = 0.0f;
    
    // Monster counter
    public List<MonsterController> ListOfMonsters;
    public int MonsterCounter;
    
    // Base-specific stats
    public int BaseHealthValue;
    public int BaseHealthMax;
    public int ElapsedTimeMinute;
    public int ElapsedTimeSecond;
    public int ElapsedTime;
    
    // Sound effects
    public AudioSource AS;
    public AudioClip SceneLoadSFX;
    public AudioClip MoveTowerSFX;
    public AudioClip PistolShotSFX;
    public AudioClip RifleShotSFX;
    public AudioClip LMGShotSFX;
    public AudioClip ShotgunShotSFX;
    public AudioClip GunEmptySFX;
    public AudioClip PistolReloadSFX;
    public AudioClip PistolReadySFX;
    public AudioClip RifleReloadSFX;
    public AudioClip RifleReadySFX;
    public AudioClip ShotgunReloadSFX;
    
    // Player sprites
    public Sprite PlayerPistol;
    public Sprite PlayerRifle;
    public Sprite PlayerMachine;
    
    // Static variables for the game over/win screens
    public static int StaticElapsedTimeMinute;
    public static int StaticElapsedTimeSecond;
    public static int StaticMoney;
    public static int StaticBaseHealth;

    private void Awake()
    {
        //The one thing I do that's a little fancy is
        // I record the player to a static variable
        // so they're easy to find
        Player = this;
    }
    
    void Start()
    {
        // Scene load sound
        AS.PlayOneShot(SceneLoadSFX);
        
        // Set base max health to the health at game start
        BaseHealthMax = Base.BaseHealth;
        UpdateBaseHealth();
    }

    void Update()
    {
        if (GameActive == true)
        {
            // Update static variables
            StaticElapsedTimeMinute = ElapsedTimeMinute;
            StaticElapsedTimeSecond = ElapsedTimeSecond;
            StaticMoney = Money;
            StaticBaseHealth = BaseHealthValue;
            
            // Update keybind text
            UpdateKeybindText();
        }
        
        // Update monster counter
        MonsterCounter = ListOfMonsters.Count;
        
        // If boss is alive...
        Boss = FindFirstObjectByType<BossScript>();
        if (Boss != null)
        { // Show it's health
            int BossHealthValue = Boss.MovementScript.Health;
            BossHealth.text = "BOSS HP " + BossHealthValue + "/200";
        }
        else
        { // If it is dead or hasn't spawn yet, text should be empty
            BossHealth.text = "";
        }
        
        // Moving in-between towers
        Vector3 teleportPosition = new Vector3(0.0f, 0.0f, 0.0f);
        if (Keyboard.current.wKey.wasPressedThisFrame && PlayerTowerPosition < 4 && GameActive == true)
        {
            AS.PlayOneShot(MoveTowerSFX);
            PlayerTowerPosition = PlayerTowerPosition + 1;
        }
        else if (Keyboard.current.sKey.wasPressedThisFrame && PlayerTowerPosition > 1 && GameActive == true)
        {
            AS.PlayOneShot(MoveTowerSFX);
            PlayerTowerPosition = PlayerTowerPosition - 1;
        }
        
        // Make the player actually go to that tower
        if (PlayerTowerPosition == 4) // Tower closest to base
        {
            teleportPosition.x = 3;
            teleportPosition.y = 11;
            PlayerTransform.position = teleportPosition;
        }
        if (PlayerTowerPosition == 3)
        {
            teleportPosition.x = -5;
            teleportPosition.y = 3;
            PlayerTransform.position = teleportPosition;
        }
        if (PlayerTowerPosition == 2)
        {
            teleportPosition.x = -1;
            teleportPosition.y = -5;
            PlayerTransform.position = teleportPosition;
        }
        if (PlayerTowerPosition == 1) // Tower furthest from base
        {
            teleportPosition.x = 5;
            teleportPosition.y = -11;
            PlayerTransform.position = teleportPosition;
        }
        
        // Check to make sure player is not in an invalid tower position
        if (PlayerTowerPosition < 1)
        {
            PlayerTowerPosition = 1;
        }
        else if (PlayerTowerPosition > 4)
        {
            PlayerTowerPosition = 4;
        }
        
        LookAround();
        UpdateAmmo();
        
        // Cooldown between firing bullets
        if (GunCooldownTimer >= 0)
        {
            GunCooldownTimer -= Time.deltaTime;
        }
        if (ShotgunCooldownTimer >= 0)
        {
            ShotgunCooldownTimer -= Time.deltaTime;
        }
        
        // Gun shooting
        if (IsGunFullAuto == false && GameActive == true && GunEnabled == true)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame && GunCooldownTimer <= 0 && ShotgunCooldownTimer <= 0 && GunAmmoLeft >= 1 && IsGunReloading == false)
            {
                ShootBullet();
                AS.PlayOneShot(PistolShotSFX);
            }
        }
        if (IsGunFullAuto == true && GameActive == true && GunEnabled == true)
        {
            if (Mouse.current.leftButton.isPressed && GunCooldownTimer <= 0 && ShotgunCooldownTimer <= 0 && GunAmmoLeft >= 1 && IsGunReloading == false)
            {
                ShootBullet();
                if (GunAmmoMax >= 50)
                {
                    AS.PlayOneShot(RifleShotSFX);
                }
                else
                {
                    AS.PlayOneShot(LMGShotSFX);
                }
            }
        }
        
        // Shotgun
        if (ShotgunCooldownTimer <= 0 && GunCooldownTimer <= 0 && ShotgunAmmo >= 1 && GameActive == true && GunEnabled == true)
        {
            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                ShootShotgun();
                AS.PlayOneShot(ShotgunShotSFX);
            }
        }
        
        // Out of ammo
        if (GunAmmoLeft <= 0 && IsGunReloading == false && GameActive == true && GunEnabled == true)
        {
            ReloadIndicator.text = "[R] RELOAD GUN";
        }
        if (Mouse.current.leftButton.wasPressedThisFrame && GunCooldownTimer <= 0 && GunAmmoLeft < 1 && IsGunReloading == false && GunEnabled == true)
        {
            AS.PlayOneShot(GunEmptySFX);
        }
        if (Mouse.current.rightButton.wasPressedThisFrame && ShotgunCooldownTimer <= 0 && ShotgunAmmo < 1 && GunEnabled == true)
        {
            AS.PlayOneShot(GunEmptySFX);
        }
        
        // Recover gun accuracy
        if (GunAccuracy <= 1.5)
        {
            
            GunAccuracyIncreaseTimer -= Time.deltaTime;
            
            if (GunAccuracyIncreaseTimer <= 0 && GunCooldownTimer <= 0) // Don't recover accuracy while shooting
            {
                GunAccuracy += 0.1f;
                GunAccuracyIncreaseTimer = GunAccuracyIncreaseValue;
            }
        }
        
        
        
        // Gun reloading
        if (IsGunReloading == false && Keyboard.current.rKey.wasPressedThisFrame && GameActive == true && GunEnabled == true)
        {
            IsGunReloading = true;
            GunReadySFXPlayed = false;
            GunReloadTimer = GunReloadValue;
            ReloadIndicator.text = "RELOADING...";
            if (IsGunFullAuto == false)
            {
                AS.PlayOneShot(PistolReloadSFX);
            }
            else
            {
                AS.PlayOneShot(RifleReloadSFX);
            }
        }
        if (IsGunReloading == true)
        {
            if (GunReloadTimer > 0)
            {
                GunReloadTimer -= Time.deltaTime;
            }
            if (IsGunFullAuto == false)
            {
                if (GunReloadTimer <= 0.5 && GunReadySFXPlayed == false)
                {
                    AS.PlayOneShot(PistolReadySFX); // Pistol ready noise
                    GunReadySFXPlayed = true;
                }
            }
            else
            {
                if (GunReloadTimer <= 0.75 && GunReadySFXPlayed == false)
                {
                    AS.PlayOneShot(RifleReadySFX); // Rifle & Machine ready noise
                    GunReadySFXPlayed = true;
                }
            }
            if (GunReloadTimer <= 0) // Gun ready to shoot again
            {
                IsGunReloading = false;
                GunReloadTimer = GunReloadValue;
                GunAmmoLeft = GunAmmoMax;
                ReloadIndicator.text = "";
            }
        }
        
        // press C to throw a slowness bomb
        if (Keyboard.current.cKey.wasPressedThisFrame && Money >= 10 && SlowBombCooldown == false && GameActive == true && GunEnabled == true)
        {
            Money -= 10;
            SlowBombCooldownTimer = 10.0f;
            
            Vector3 pos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            float angle = Mathf.Atan2(pos.y-transform.position.y, pos.x-transform.position.x) * Mathf.Rad2Deg;
            Instantiate(SlowBombPrefab, transform.position, Quaternion.Euler(0, 0, angle));
        }
        if (SlowBombCooldownTimer > 0)
        {
            SlowBombCooldown = true;
            SlowBombCooldownTimer -= Time.deltaTime;
        }
        if (SlowBombCooldownTimer <= 0 && SlowBombCooldown == true)
        {
            SlowBombCooldown = false;
        }
        
        // press Q to upgrade gun
        // Tier 1 Pistol to Tier 2 Rifle
        if (IsGunFullAuto == false && Keyboard.current.qKey.wasPressedThisFrame && Money >= 100 && GameActive == true && GunEnabled == true)
        {
            Money -= 100;
            SR.sprite = PlayerRifle;
            
            IsGunFullAuto = true;
            GunAmmoLeft = 0;
            GunAmmoMax = 30;
            
            IsGunReloading = true;
            GunReadySFXPlayed = false;
            GunReloadTimer = 0.8f;
        }
        // Tier 2 Rifle to Tier 3 Machine
        if (IsGunFullAuto == true && GunAmmoMax <= 50 && Keyboard.current.qKey.wasPressedThisFrame && Money >= 250 && GameActive == true && GunEnabled == true)
        {
            Money -= 250;
            SR.sprite = PlayerMachine;
            
            IsGunFullAuto = true;
            GunAmmoLeft = 0;
            GunAmmoMax = 100;
            
            IsGunReloading = true;
            GunReadySFXPlayed = false;
            GunReloadTimer = 0.8f;
        }
        
        // press B to reload shotgun
        if (ShotgunAmmo < 8 && GunCooldownTimer <= 0 && ShotgunCooldownTimer <= 0 && Keyboard.current.bKey.wasPressedThisFrame && Money >= 10 && GameActive == true && GunEnabled == true)
        {
            Money -= 10;
            ShotgunAmmo += 1;
            ShotgunCooldownTimer = 0.45f;
            AS.PlayOneShot(ShotgunReloadSFX);
            UpdateShotgunAmmo();
        }
        
        // If base health is fully depleted, lose the game
        if (BaseHealthValue <= 0)
        {
            SceneManager.LoadScene("TopDownGameOver");
        }
        
        // If 10 minutes have elapsed and all monsters are dead, win the game
        if (ElapsedTime >= 610 && MonsterCounter <= 0 && BaseHealthValue > 0)
        {
            SceneManager.LoadScene("TopDownGameWin");
        }
        
        // If I am damaged
        if (IsDamaged == false && DamagedTimer > 0)
        {
            IsDamaged = true;
            SR.color = Color.red;
            GunEnabled = false;
        }
        if (DamagedTimer > 0)
        {
            DamagedTimer -= Time.deltaTime;
        }
        if (IsDamaged == true && DamagedTimer <= 0)
        {
            IsDamaged = false;
            SR.color = Color.white;
            GunEnabled = true;
            DamagedTimer = 0.0f;
        }
    }
    
    public void ShootBullet()
    {   
        // Where the mouse cursor?
        Vector3 pos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        // Bit of math calculations that are part of the sample code.
        float angle = Mathf.Atan2(pos.y-transform.position.y, pos.x-transform.position.x) * Mathf.Rad2Deg;
        
        // Decrease gun accuracy the longer the player shoots
        if (IsGunFullAuto == true && GunAmmoMax >= 50) // Tier 3 Machine
        {
            if (GunAccuracy >= 1.0f)
            {
                GunAccuracy -= 0.025f;
            }
            else if (GunAccuracy >= 0.25f)
            {
                GunAccuracy *= 0.9f;
            }
        }
        if (IsGunFullAuto == true && GunAmmoMax <= 50) // Tier 2 Rifle
        {
            if (GunAccuracy >= 1.0f)
            {
                GunAccuracy -= 0.05f;
            }
            else if (GunAccuracy >= 0.25f)
            {
                GunAccuracy *= 0.75f;
            }
        }
        if (IsGunFullAuto == false) // Tier 1 Pistol
        {
            if (GunAccuracy >= 1.0f)
            {
                GunAccuracy -= 0.2f;
            }
            else if (GunAccuracy >= 0.25f)
            {
                GunAccuracy *= 0.6f;
            }
        }
        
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
        Instantiate(BulletPrefab, transform.position, Quaternion.Euler(0, 0, angle));
        
        // Reset bullet cooldown
        GunCooldownTimer = GunCooldownValue;
        
        GunAmmoLeft = GunAmmoLeft - 1;
    }
    
    public void ShootShotgun()
    {   
        for (int n = 0; n < 10; n++)
        {
            // Where the mouse cursor?
            Vector3 pos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            // Bit of math calculations that are part of the sample code.
            float angle = Mathf.Atan2(pos.y-transform.position.y, pos.x-transform.position.x) * Mathf.Rad2Deg;
            
            // Don't divide accuracy by zero!!!
            if (ShotgunAccuracy == 0)
            {
                ShotgunAccuracy = 0.01f;
            }
            
            // Calculate accuracy
            float accval;
            float accrange;
            accrange = 1 / ShotgunAccuracy;
            accrange = accrange * 5;
            accval = Random.Range(-accrange, accrange);
            angle = angle + accval;
            
            // Spawn the bullet
            Instantiate(ShotgunBulletPrefab, transform.position, Quaternion.Euler(0, 0, angle));
        }
        
        // Reset bullet cooldown
        ShotgunCooldownTimer = 1.25f;
        ShotgunAmmo = ShotgunAmmo - 1;
        UpdateShotgunAmmo();
    }
    
    public void LookAround() // Make player rotation follow mouse cursor
    {
        Vector3 pos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        float angle = Mathf.Atan2(pos.y-transform.position.y, pos.x-transform.position.x) * Mathf.Rad2Deg;
        BodyTransform.rotation = Quaternion.Euler(0, 0, angle);
        
        // pos.z = 0.0f;
        // CursorTransform.position = pos;
    }
    
    public void UpdateAmmo() // Update the ammo text
    {
        AmmoCounter.text = "AMMO " + GunAmmoLeft + "/" + GunAmmoMax;
    }
    
    public void UpdateShotgunAmmo() // Update the shotgun ammo text
    {
        ShotgunAmmoCounter.text = "SHOTGUN AMMO " + ShotgunAmmo + "/8";
    }
    
    public void UpdateBaseHealth() // Update the base health text
    {
        BaseHealthValue = Base.BaseHealth;
        BaseHealth.text = "BASE HP " + BaseHealthValue + "/" + BaseHealthMax;
    }
    
    public void UpdateElapsedTime() // Elapsed Time
    {
        ElapsedTime = Base.ElapsedTime;
        ElapsedTimeSecond = Base.ElapsedTimeSecond;
        ElapsedTimeMinute = Base.ElapsedTimeMinute;
        
        if (ElapsedTimeMinute < 10 && ElapsedTimeSecond < 10) // 0X:0X
        {
            ElapsedTimeText.text = "$" + Money + " — 0" + ElapsedTimeMinute + ":0" + ElapsedTimeSecond;
        }
        if (ElapsedTimeMinute >= 10 && ElapsedTimeSecond < 10) // XX:0X
        {
            ElapsedTimeText.text = "$" + Money + " — " + ElapsedTimeMinute + ":0" + ElapsedTimeSecond;
        }
        if (ElapsedTimeMinute < 10 && ElapsedTimeSecond >= 10) // 0X:XX
        {
            ElapsedTimeText.text = "$" + Money + " — 0" + ElapsedTimeMinute + ":" + ElapsedTimeSecond;
        }
        if (ElapsedTimeMinute >= 10 && ElapsedTimeSecond >= 10) // XX:XX
        {
            ElapsedTimeText.text = "$" + Money + " — " + ElapsedTimeMinute + ":" + ElapsedTimeSecond;
        }
        
        if (ElapsedTime >= 20 && TutorialTextVisible == true)
        {
            if (ElapsedTime < 28)
            {
                KeyWarnText.text = "You good with move & shoot controls? This text will vanish shortly... :)";
            }
            else
            {
                KeyWarnText.text = "Well then, good luck!!! :)";
            }
        }
        if (ElapsedTime >= 30 && TutorialTextVisible == true)
        {
            TutorialTextVisible = false;
            KeyWarnText.text = "";
            KeyShootText.text = "";
            KeyShoot2Text.text = "";
            KeyMoveText.text = "";
        }
    }
    
    public void UpdateKeybindText()
    {
        Color GrayText = new Color(0.5f, 0.5f, 0.55f, 1.0f);
        Color RedText = new Color(0.8f, 0.35f, 0.35f, 1.0f);
        Color GreenText = new Color(0.5f, 1.0f, 0.6f, 1.0f);
        Color BlueText = new Color(0.6f, 0.8f, 1.0f, 1.0f);
        
        if (Money < 10)
        {
            SlowBombText.color = GrayText;
        }
        if (Money >= 10 && SlowBombCooldown == true)
        {
            SlowBombText.color = RedText;
        }
        if (Money >= 10 && SlowBombCooldown == false)
        {
            SlowBombText.color = GreenText;
        }
        
        if (IsGunFullAuto == false && Money < 100)
        {
            UpgradeGunText.color = GrayText;
            UpgradeGunText.text = "[Q] Upgrade Gun (COST $100)";
        }
        if (IsGunFullAuto == false && Money >= 100)
        {
            UpgradeGunText.color = GreenText;
            UpgradeGunText.text = "[Q] Upgrade Gun (COST $100)";
        }

        if (IsGunFullAuto == true && GunAmmoMax <= 50 && Money < 250)
        {
            UpgradeGunText.color = GrayText;
            UpgradeGunText.text = "[Q] Upgrade Gun (COST $250)";
        }
        if (IsGunFullAuto == true && GunAmmoMax <= 50 && Money >= 250)
        {
            UpgradeGunText.color = GreenText;
            UpgradeGunText.text = "[Q] Upgrade Gun (COST $250)";
        }
        
        if (IsGunFullAuto == true && GunAmmoMax > 50)
        {
            UpgradeGunText.color = BlueText;
            UpgradeGunText.text = "Gun Fully Upgraded";
        }
        
        if (ShotgunAmmo >= 8)
        {
            ReloadShotgunText.color = GrayText;
        }
        if (ShotgunAmmo < 8 && Money < 10)
        {
            ReloadShotgunText.color = RedText;
        }
        if (ShotgunAmmo < 8 && Money >= 10)
        {
            ReloadShotgunText.color = GreenText;
        }
    }
    
    public void BeginGame()
    {
        SceneManager.LoadScene("TopDownShooter");
    }
    
    public void Damaged()
    {
        DamagedTimer = 1.0f;
    }
    
    public void FinalStats()
    {
        FinalMoneyText.text = "Money Leftover: $" + StaticMoney;
        FinalBaseHealthText.text = "Final Base HP: " + StaticBaseHealth + "/10";
        
        if (StaticElapsedTimeMinute < 10 && StaticElapsedTimeSecond < 10) // 0X:0X
        {
            FinalElapsedTimeText.text = "Elapsed Time: 0" + ElapsedTimeMinute + ":0" + StaticElapsedTimeSecond;
        }
        if (StaticElapsedTimeMinute >= 10 && StaticElapsedTimeSecond < 10) // XX:0X
        {
            FinalElapsedTimeText.text = "Elapsed Time: " + StaticElapsedTimeMinute + ":0" + StaticElapsedTimeSecond;
        }
        if (StaticElapsedTimeMinute < 10 && StaticElapsedTimeSecond >= 10) // 0X:XX
        {
            FinalElapsedTimeText.text = "Elapsed Time: 0" + StaticElapsedTimeMinute + ":" + StaticElapsedTimeSecond;
        }
        if (StaticElapsedTimeMinute >= 10 && StaticElapsedTimeSecond >= 10) // XX:XX
        {
            FinalElapsedTimeText.text = "Elapsed Time: " + StaticElapsedTimeMinute + ":" + StaticElapsedTimeSecond;
        }
    }
}

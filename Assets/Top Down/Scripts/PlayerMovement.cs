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
    
    public Rigidbody2D RB;
    public SpriteRenderer SR;
    public Transform BodyTransform;
    public Transform PlayerTransform;
    public ProjectileController BulletPrefab;
        
    // Text meshes
    public TextMeshPro AmmoCounter;
    public TextMeshPro ReloadIndicator;
    
    // Player-specific stats
    public int PlayerTowerPosition = 1;
    public bool IsGunFullAuto = false;
    public float GunAccuracy;
    public float GunDamage;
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
    
    // Sound effects
    public AudioSource AS;
    public AudioClip PistolShotSFX;
    public AudioClip RifleShotSFX;
    public AudioClip LMGShotSFX;
    public AudioClip GunEmptySFX;
    public AudioClip PistolReloadSFX;
    public AudioClip PistolReadySFX;
    public AudioClip RifleReloadSFX;
    public AudioClip RifleReadySFX;

    private void Awake()
    {
        //The one thing I do that's a little fancy is
          //I record the player to a static variable
          //so they're easy to find
        Player = this;
    }

    void Update()
    {
        // Moving in-between towers
        Vector3 teleportPosition = new Vector3(0.0f, 0.0f, 0.0f);
        if (Keyboard.current.wKey.wasPressedThisFrame && PlayerTowerPosition < 4)
        {
            PlayerTowerPosition = PlayerTowerPosition + 1;
        }
        else if (Keyboard.current.sKey.wasPressedThisFrame && PlayerTowerPosition > 1)
        {
            PlayerTowerPosition = PlayerTowerPosition - 1;
        }
        
        // make the player go to that tower
        if (PlayerTowerPosition == 4)
        {
            teleportPosition.x = -3;
            teleportPosition.y = 9;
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
        if (PlayerTowerPosition == 1)
        {
            teleportPosition.x = 5;
            teleportPosition.y = -11;
            PlayerTransform.position = teleportPosition;
        }
        
        // check to make sure player is not in an invalid tower position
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
        
        // Shooting
        if (IsGunFullAuto == false)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame && GunCooldownTimer <= 0 && GunAmmoLeft >= 1 && IsGunReloading == false)
            {
                ShootBullet();
                AS.PlayOneShot(PistolShotSFX);
            }
        }
        if (IsGunFullAuto == true)
        {
            if (Mouse.current.leftButton.isPressed && GunCooldownTimer <= 0 && GunAmmoLeft >= 1 && IsGunReloading == false)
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
        if (Mouse.current.leftButton.wasPressedThisFrame && GunCooldownTimer <= 0 && GunAmmoLeft < 1 && IsGunReloading == false)
        { // Out of ammo
            AS.PlayOneShot(GunEmptySFX);
        }
        
        if (GunAccuracy <= 1.5)
        {
            
            GunAccuracyIncreaseTimer -= Time.deltaTime;
            
            if (GunAccuracyIncreaseTimer <= 0 && GunCooldownTimer <= 0)
            {
                GunAccuracy += 0.1f;
                GunAccuracyIncreaseTimer = GunAccuracyIncreaseValue;
            }
        }
        
        // Reloading
        if (IsGunReloading == false && Keyboard.current.rKey.wasPressedThisFrame)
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
                    AS.PlayOneShot(PistolReadySFX);
                    GunReadySFXPlayed = true;
                }
            }
            else
            {
                if (GunReloadTimer <= 0.75 && GunReadySFXPlayed == false)
                {
                    AS.PlayOneShot(RifleReadySFX);
                    GunReadySFXPlayed = true;
                }
            }
            if (GunReloadTimer <= 0)
            {
                IsGunReloading = false;
                GunReloadTimer = GunReloadValue;
                GunAmmoLeft = GunAmmoMax;
                ReloadIndicator.text = "";
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //If I walk into the exit. . .
        if (other.gameObject.CompareTag("Exit"))
        {
            //Win the game!
            SceneManager.LoadScene("You Win");
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        //If I walk into a monster or other hazard. . .
        if (other.gameObject.CompareTag("Hazard"))
        {
            //Lose the game!
            // SceneManager.LoadScene("You Lose");
        }
    }
    
    public void ShootBullet()
    {   
        // Where the mouse cursor?
        Vector3 pos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        // Bit of math calculations that are part of the sample code.
        float angle = Mathf.Atan2(pos.y-transform.position.y, pos.x-transform.position.x) * Mathf.Rad2Deg;
        
        // Decrease gun accuracy the longer the player shoots
        if (IsGunFullAuto == true && GunAmmoMax >= 50)
        {
            if (GunAccuracy >= 1.0f)
            {
                GunAccuracy -= 0.125f;
            }
            else if (GunAccuracy >= 0.25f)
            {
                GunAccuracy *= 0.75f;
            }
        }
        if (IsGunFullAuto == true && GunAmmoMax <= 50)
        {
            if (GunAccuracy >= 1.0f)
            {
                GunAccuracy -= 0.05f;
            }
            else if (GunAccuracy >= 0.25f)
            {
                GunAccuracy *= 0.9f;
            }
        }
        if (IsGunFullAuto == false)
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
        
        // Don't divide by zero!!!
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
    
    public void LookAround()
    {
        // Copied from above
        
        Vector3 pos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        float angle = Mathf.Atan2(pos.y-transform.position.y, pos.x-transform.position.x) * Mathf.Rad2Deg;
        BodyTransform.rotation = Quaternion.Euler(0, 0, angle);
    }
    
    public void UpdateAmmo() // Updates the ammo text
    {
        AmmoCounter.text = "AMMO " + GunAmmoLeft + "/" + GunAmmoMax;
    }
}

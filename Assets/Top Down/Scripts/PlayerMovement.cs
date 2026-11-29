using System;
using System.Collections;
using System.Collections.Generic;
using Random = UnityEngine.Random;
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
    public Transform T;
    public float Speed = 5;
    public ProjectileController BulletPrefab;
    
    public bool IsGunFullAuto = false;
    public float GunAccuracy;
    public float GunDamage;
    public float GunCooldownValue;
    public float GunCooldownTimer;
    public int GunAmmoLeft;
    public int GunAmmoMax;
    public bool IsGunReloading = false;
    public float GunReloadValue;
    public float GunReloadTimer;
    
    // Text meshes
    // public TextMeshPro AmmoCounter;

    private void Awake()
    {
        //The one thing I do that's a little fancy is
          //I record the player to a static variable
          //so they're easy to find
        Player = this;
    }

    void Update()
    {
        //You've seen this movement code before
        Vector2 vel = Vector2.zero;
        if (Keyboard.current.dKey.isPressed)
            vel.x = Speed;
        else if (Keyboard.current.aKey.isPressed)
            vel.x = -Speed;
        if (Keyboard.current.wKey.isPressed)
            vel.y = Speed;
        else if (Keyboard.current.sKey.isPressed)
            vel.y = -Speed;
        RB.linearVelocity = vel;
        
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
            }
        }
        if (IsGunFullAuto == true)
        {
            if (Mouse.current.leftButton.isPressed && GunCooldownTimer <= 0 && GunAmmoLeft >= 1 && IsGunReloading == false)
            {
                ShootBullet();
            }
        }
        
        // Reloading
        if (IsGunReloading == false && Keyboard.current.rKey.isPressed)
        {
            IsGunReloading = true;
            GunReloadTimer = GunReloadValue;
        }
        if (IsGunReloading == true)
        {
            if (GunReloadTimer > 0)
            {
                GunReloadTimer -= Time.deltaTime;
            }
            if (GunReloadTimer <= 0)
            {
                IsGunReloading = false;
                GunReloadTimer = GunReloadValue;
                GunAmmoLeft = GunAmmoMax;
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
        T.rotation = Quaternion.Euler(0, 0, angle);
    }
    
    public void UpdateAmmo() // Updates the health text
    {
        // AmmoCounter.text = "AMMO " + GunAmmoLeft + "/" + GunAmmoMax;
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    public Rigidbody2D RB;
    public float Speed;
    public float ImmunityCooldown;
    
    public GameObject HitSound;

    private void Update()
    {
        // Just go flying in the direction I'm facing!
        // It's up to the gun to rotate me so that I'm facing the correct direction
        RB.linearVelocity = transform.right * Speed;
        
        if (ImmunityCooldown > 0)
        {
            ImmunityCooldown -= Time.deltaTime;
        }
    }

    // If I flew into a trigger...
    private void OnTriggerEnter2D(Collider2D other)
    {
        // ...and it has the MonsterScript in it...
        MonsterController Monster = other.gameObject.GetComponent<MonsterController>();
        if (Monster != null)
        {
            // Damage that monster and play the hit sound
            Instantiate(HitSound, transform.position, Quaternion.identity);
            Monster.Damaged();
            Destroy(gameObject);
        }
    }
    
    // If I stay in a trigger...
    private void OnTriggerStay2D(Collider2D other)
    {
        // ...and it is a wall...
        if (ImmunityCooldown <= 0.0f && other.gameObject.CompareTag("Wall"))
        {
            // Delete myself because armor-piercing ammunition doesn't exist in this game
            Destroy(gameObject);
        }
    }
    
    
}

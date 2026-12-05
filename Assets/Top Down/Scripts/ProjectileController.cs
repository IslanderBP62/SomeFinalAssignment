using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    public Rigidbody2D RB;
    public float Speed;
    
    public GameObject HitSound;

    private void Update()
    {
        // Just go flying in the direction I'm facing!
        // It's up to the gun to rotate me so that I'm facing the correct direction
        RB.linearVelocity = transform.right * Speed;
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
        }
        
        // ...and it isn't the player, a pathway, or a node...
        if (!other.gameObject.CompareTag("Player") && !other.gameObject.CompareTag("Pathway") && !other.gameObject.CompareTag("Node") && !other.gameObject.CompareTag("Cursor") && !other.gameObject.CompareTag("Defense"))
        {
            // Delete myself because armor-piercing ammunition doesn't exist in this game
            Destroy(gameObject);
        }
    }
}

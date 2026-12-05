using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlowBombController : MonoBehaviour
{
    // Fork of the ProjectileController
    public Rigidbody2D RB;
    public Transform T;
    public float Speed;
    public float DetonationTimer;
    
    public GameObject HitSound;
    public GameObject HazardSlow;

    private void Update()
    {
        RB.linearVelocity = transform.right * Speed;
        
        DetonationTimer -= Time.deltaTime;
        
        if (DetonationTimer <= 0) // If I fly for too long, explode immediately
        {
            Explode();
        }
    }

    // If I flew into a trigger...
    private void OnTriggerEnter2D(Collider2D other)
    {
        // ...and it isn't the player, a pathway, or a node...
        if (!other.gameObject.CompareTag("Player") && !other.gameObject.CompareTag("Pathway") && !other.gameObject.CompareTag("Node") && !other.gameObject.CompareTag("Cursor") && !other.gameObject.CompareTag("Defense"))
        {
            Explode();
        }
    }
    
    public void Explode()
    {
        Vector3 spawnpos = T.position + new Vector3(0, 0, 1);
        Instantiate(HazardSlow, spawnpos, Quaternion.identity);
        Destroy(gameObject);
    }
}
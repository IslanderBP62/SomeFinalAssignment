using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    public Rigidbody2D RB;
    public float Speed = 35;
    public float Damage;
    
    public GameObject HitSound;

    private void Update()
    {
        //Just go flying in the direction I'm facing!
        //It's up to the gun to rotate me so that I'm facing the correct direction
        RB.linearVelocity = transform.right * Speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //Did what I hit have a monster script on it?
        MonsterController mon = other.gameObject.GetComponent<MonsterController>();
        //If so. . .
        if (mon != null)
        {
            //Tell them they got shot!
            Instantiate(HitSound, transform.position, Quaternion.identity);
            mon.GetShot();
        }
        
        //If I bump into something that isn't the player
        if (!other.gameObject.CompareTag("Player") && !other.gameObject.CompareTag("Pathway") && !other.gameObject.CompareTag("Node"))
        {
            //then self destruct
            Destroy(gameObject);
        }
    }
}

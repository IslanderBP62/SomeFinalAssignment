using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterController : MonoBehaviour
{
    // Monster components
    public Rigidbody2D RB;
    public Transform T;
    public SpriteRenderer SR;
    public NodeScript Target;

    // Monster-specific stats
    public float Speed = 3;
    public float NodeWaitCountdown;
    public float NodeWaitTimer;
    public int Health;
    
    // Player
    public PlayerMovement Player;
    
    void Start()
    {
        NodeWaitCountdown = NodeWaitTimer;
    }

    void Update()
    {
        // Does this even work? Monsters still output nulls on rare occasions...
        if (Target == null)
        {
            return;
        }
        
        // Move towards target node
        Vector2 offset = Target.transform.position - transform.position;
        RB.linearVelocity = offset.normalized * Speed;
    }
    
    // If I touching a spawn point hitbox
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("EnemySpawnpoint"))
        {
            NodeScript node = other.gameObject.GetComponent<NodeScript>();
            
            // Get the first node to go to
            Target = node.NextNode;
            NodeWaitCountdown = NodeWaitTimer;
        }
        
        // If I'm touching my target node's hitbox
        if (Target.gameObject == other.gameObject)
        {
            // Wait for a bit because I am not exactly at the target yet
            NodeWaitCountdown -= Time.deltaTime;
            if (NodeWaitCountdown <= 0)
            {
                // Get the next node to go to
                Target = Target.NextNode;
                NodeWaitCountdown = NodeWaitTimer;
            }
        }
    }

    // If I'm hit by a bullet
    public void Damaged()
    {
        // Take damage
        Health -= 1;
        if (Health <= 0)
        {
            // If my health is depleted I'm dead
            Destroy(gameObject);
        }
    }
    
    // If I walk into a trigger...
    private void OnTriggerEnter2D(Collider2D other)
    {
        // ...and it has the BaseScript in it...
        BaseScript Base = other.gameObject.GetComponent<BaseScript>();
        if (Base != null)
        {
            // Attack da base!!!
            Base.Attacked();
            // Delete myself so that I don't do endless damage
            Destroy(gameObject);
        }
        
        // ...and it is a hazard...
            // Damage both of us and stop moving until the hazard is destroyed
    }
}

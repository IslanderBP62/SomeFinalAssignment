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
    public float InitialSpeed;
    public bool SlowDebuff = false;
    public float SlowDebuffDuration = 0;
    public float SpeedRate = 1;
    public float Speed = 0;
    public float NodeWaitCountdown;
    public float NodeWaitTimer;
    public int Health;
    public int MoneyDrop;
    
    // Player
    public PlayerMovement Player;
    
    void Start()
    {
        NodeWaitCountdown = NodeWaitTimer;
        Player = FindFirstObjectByType<PlayerMovement>();
    }

    void Update()
    {
        // Does this even work? Monsters still output nulls on rare occasions...
        if (Target == null)
        {
            return;
        }
        
        // Slow Debuff
        if (SlowDebuff == false && SlowDebuffDuration > 0)
        {
            SlowDebuff = true;
            SpeedRate -= 0.5f;
        }
        if (SlowDebuffDuration > 0)
        {
            SlowDebuffDuration -= Time.deltaTime;
        }
        if (SlowDebuff == true && SlowDebuffDuration <= 0)
        {
            SlowDebuff = false;
            SpeedRate += 0.5f;
            SlowDebuffDuration = 0.0f;
        }
        
        // Move towards target node
        Speed = InitialSpeed * SpeedRate;
        Vector2 offset = Target.transform.position - transform.position;
        RB.linearVelocity = offset.normalized * Speed;
        
        Vector3 pos = Target.transform.position;
        float angle = Mathf.Atan2(pos.y-transform.position.y, pos.x-transform.position.x) * Mathf.Rad2Deg;
        T.rotation = Quaternion.Euler(0, 0, angle);
    }
    
    // If I am inside...
    private void OnTriggerStay2D(Collider2D other)
    {
        
        // ...a spawn point hitbox
        if (other.gameObject.CompareTag("EnemySpawnpoint"))
        {
            NodeScript node = other.gameObject.GetComponent<NodeScript>();
            
            // Get the first node to go to
            Target = node.NextNode;
            NodeWaitCountdown = NodeWaitTimer;
        }
        
        // ...something with the HazardSlowScript
        HazardSlowScript HazardSlow = other.gameObject.GetComponent<HazardSlowScript>();
        if (HazardSlow != null)
        {
            SlowDebuffDuration = 5;
        }
        
        // ...my target node's hitbox
        if (Target != null && Target.gameObject == other.gameObject)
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
            Player.Money += MoneyDrop;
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

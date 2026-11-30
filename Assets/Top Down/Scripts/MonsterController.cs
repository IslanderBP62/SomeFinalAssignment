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
    
    void Start()
    {
        NodeWaitCountdown = NodeWaitTimer;
    }

    void Update()
    {
        if (Target == null)
        {
            return;
        }
        
        Vector2 offset = Target.transform.position - transform.position;
        RB.linearVelocity = offset.normalized * Speed;
    }
    
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("EnemySpawnpoint"))
        {
            NodeScript node = other.gameObject.GetComponent<NodeScript>();
            
            Target = node.NextNode;
            NodeWaitCountdown = NodeWaitTimer;
        }
        
        if (Target.gameObject == other.gameObject)
        {
            NodeWaitCountdown -= Time.deltaTime;
            
            if (NodeWaitCountdown <= 0)
            {
                Target = Target.NextNode;
                NodeWaitCountdown = NodeWaitTimer;
            }
        }
    }

    // If I'm hit by a bullet, die
    public void GetShot()
    {
        Destroy(gameObject);
    }
}

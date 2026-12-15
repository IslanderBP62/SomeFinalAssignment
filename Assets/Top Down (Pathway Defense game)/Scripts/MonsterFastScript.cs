using UnityEngine;

public class MonsterFastScript : MonoBehaviour
{
    public MonsterController MovementScript;
    public string MonsterType;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (MonsterType == "Dark Skeleton")
        {
            if (MovementScript.InitialSpeed == 2.5f && MovementScript.Health <= 2.0f){MovementScript.InitialSpeed = 3.25f;}
            if (MovementScript.InitialSpeed == 3.25f && MovementScript.Health <= 1.0f){MovementScript.InitialSpeed = 4.0f;}
        }
        
        if (MonsterType == "Cavern Slime")
        {
            if (MovementScript.InitialSpeed == 0.575f && MovementScript.Health <= 9.0f){MovementScript.InitialSpeed = 0.775f;}
            if (MovementScript.InitialSpeed == 0.775f && MovementScript.Health <= 8.0f){MovementScript.InitialSpeed = 0.975f;}
            if (MovementScript.InitialSpeed == 0.975f && MovementScript.Health <= 7.0f){MovementScript.InitialSpeed = 1.175f;}
            if (MovementScript.InitialSpeed == 1.175f && MovementScript.Health <= 6.0f){MovementScript.InitialSpeed = 1.375f;}
            if (MovementScript.InitialSpeed == 1.375f && MovementScript.Health <= 5.0f){MovementScript.InitialSpeed = 1.575f;}
            if (MovementScript.InitialSpeed == 1.575f && MovementScript.Health <= 4.0f){MovementScript.InitialSpeed = 1.775f;}
            if (MovementScript.InitialSpeed == 1.775f && MovementScript.Health <= 3.0f){MovementScript.InitialSpeed = 1.975f;}
            if (MovementScript.InitialSpeed == 1.975f && MovementScript.Health <= 2.0f){MovementScript.InitialSpeed = 2.175f;}
            if (MovementScript.InitialSpeed == 2.175f && MovementScript.Health <= 1.0f){MovementScript.InitialSpeed = 2.375f;}
        }
    }
}

using UnityEngine;

public class BossMinionScript : MonoBehaviour
{
    
    // Other object and scripts
    public PlayerMovement Player;
    public BaseScript Base;
    public BossScript Boss;
    public MonsterController MinionMovement;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = FindFirstObjectByType<PlayerMovement>();
        Base = FindFirstObjectByType<BaseScript>();
        Boss = FindFirstObjectByType<BossScript>();
        
        if (Boss != null)
        {
            MinionMovement.Target = Boss.MovementScript.Target;
        }
        else
        {
            Debug.Log("what am I doing here then?!?!");
            Destroy(gameObject);
            return;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

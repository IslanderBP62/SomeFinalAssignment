using UnityEngine;

public class ShotgunProjectileScript : MonoBehaviour
{
    
    public ProjectileController ProjectileScript;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ProjectileScript.Speed = Random.Range(18.0f, 22.0f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

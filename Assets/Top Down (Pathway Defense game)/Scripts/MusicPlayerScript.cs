using UnityEngine;

public class MusicPlayerScript : MonoBehaviour
{

    public AudioSource AS;
    public AudioClip StandardTheme;
    public AudioClip BossTheme;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AS.clip = StandardTheme;
        AS.volume = 0.5f;
        AS.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void StartBossTheme()
    {
        AS.clip = BossTheme;
        AS.volume = 0.35f;
        AS.Play();
    }
}

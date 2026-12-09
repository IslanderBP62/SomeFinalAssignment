using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class EndingScreenScript : MonoBehaviour
{
    // Sound effects
    public AudioSource AS;
    public AudioClip SceneLoadSFX;
    
    // Player
    public PlayerMovement Player;
    
    // Display game stats
    void Start()
    {
        // Scene load sound
        AS.PlayOneShot(SceneLoadSFX);
        
        // Final stats
        Player.FinalStats();
    }

    void Update()
    {
        // Hitting the space key returns to the menu screen
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("TopDownStart");
        }
    }
}

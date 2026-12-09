using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuScreenScript : MonoBehaviour
{
    // Player
    public PlayerMovement Player;
    
    void Start()
    {
        
    }
    
    void Update()
    {
        // Hitting the space key starts the game!
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Player.BeginGame();
        }
    }
}

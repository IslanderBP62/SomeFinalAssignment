using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BreakoutManager : MonoBehaviour
{
    //I use a static variable to make this accessible from anywhere
    //You can access this variable from anywhere by typing 'BreakoutManager.Me'
    //No need to capture the BreakoutManager in a variable name first, like you usually need
    public static BreakoutManager Me;
    //As a manager, I keep a link to all the major game elements
    public PaddleController Paddle;
    public BallController Ball;
    
    //The brick prefab
    public BrickController BrickPrefab;
    
    //I keep a list of all bricks that exist
    public List<BrickController> AllBricks;
    
    void Start()
    {
        //I need to register myself as 'the' BreakoutManager
        BreakoutManager.Me = this;

        //Code for spawning bricks.      
        for (float brickposy = 0.0f; brickposy < 5.0f; brickposy += 0.5f)
        {
            for (float brickposx = -7.0f; brickposx < 8.0f; brickposx += 1.0f)
            {
                Instantiate(BrickPrefab, new Vector3(brickposx, brickposy, 0), Quaternion.identity);
            }
        }
        
        // (alternate) my way of doing this:
        // while (brickposy < 5.0f)
        // {
        //     if (brickposx < 8.0f)
        //     {
        //         Instantiate(BrickPrefab, new Vector3(brickposx, brickposy, 0), Quaternion.identity);
        //         brickposx = brickposx + 1.0f;
        //     }
        //     else
        //     {
        //         brickposx = -7.0f;
        //         brickposy = brickposy + 0.5f;
        //     }
        // }
    }

    void Update()
    {
        //Check to see if all the bricks have been broken
        if (AllBricks.Count == 0)
        {
            //If so, win
            SceneManager.LoadScene("You Win");
        }
    }


    
}

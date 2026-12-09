using System;
using System.Collections;
using System.Collections.Generic;
using Random = UnityEngine.Random;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PathwayTriggerScript : MonoBehaviour
{
    public Rigidbody2D RB;
    public Transform T;
    
    public BaseScript Base;
    
    public bool MonsterRanPastMe = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Base = FindFirstObjectByType<BaseScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    // If something moved into this trigger
    private void OnTriggerEnter2D(Collider2D other)
    {
        // It is a monster
        MonsterController monster = other.gameObject.GetComponent<MonsterController>();
        if (monster != null && MonsterRanPastMe == false)
        {
            MonsterRanPastMe = true;
        }
    }
}

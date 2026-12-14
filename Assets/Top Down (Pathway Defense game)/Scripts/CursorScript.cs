using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorScript : MonoBehaviour
{
    public bool TriggerCheckPathway;
    public Transform T;
    public Vector2 cursorPos;
    // public static Collider2D OverlapPoint(Vector2 cursorPos, float minDepth = -Mathf.Infinity, float maxDepth = Mathf.Infinity);
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        cursorPos = new Vector2(T.position.x, T.position.y);
    }
    
    // private void Physics2D.OverlapPoint(Collider2D other)
    // {
    //     if (other.gameObject.CompareTag("Pathway"))
    //     {
    //         TriggerCheckPathway = true;
    //     }
    // }
    
}

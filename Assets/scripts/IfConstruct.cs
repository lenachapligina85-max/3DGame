using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IfConstruct : MonoBehaviour
{
    private Transform trPl;
    public float minDist = -10;
    public float maxDist = 15;
    public float speedMove = 25;
    
    public bool isMoveRight = true;
    private void Awake()
    {
        trPl = GetComponent<Transform>();
    }
    void Update()
    {
        if (isMoveRight)
        {
            MoveRight();        
        }
        else
        {
            MoveLeft();
        }
    }
    void MoveRight()
    {
        if (trPl.position.x<=maxDist)
        {
            trPl.position += Vector3.right * 5 * Time.deltaTime;
            
        }
        else
        {
            isMoveRight = false;
        }
    }
    void MoveLeft()
    {
        if (trPl.position.x >= minDist)
        {
            trPl.position += Vector3.left * 5 * Time.deltaTime;

        }
        else
        {
            isMoveRight = true;
        }
    }


}

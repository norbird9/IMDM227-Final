using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float accel; //fish's acceleration
    public float vel; //fish's velocity
    public float turn; //turn speed
    public float maxVel; //max velocity

    public float camRotation; //amt to turn cam by w/ arrow keys
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        BasicMovement();
        BasicTurn();
        CameraChange();
        
    }

    void BasicMovement() //similar movement to what we did in the car homework
    {
        //FORWARD
        if(Keyboard.current.wKey.isPressed)
        {
            vel = Mathf.Min(vel + (accel * Time.deltaTime), maxVel);   
        }
        
        //BACKWARD
        if(Keyboard.current.sKey.isPressed)
        {
            vel = Mathf.Max(vel - (accel * Time.deltaTime), -maxVel);
        }

        //full movement
        transform.position += vel * Time.deltaTime * transform.forward;
    }

    void BasicTurn() 
    {
        //also similar to car hw, but separate bc we want to be 
        //able to turn w/out necessarily moving at the same time
        
        float amtToTurn = 0;
        if (Keyboard.current.aKey.isPressed)
        {
            //left turn
            amtToTurn = -vel * turn * Time.deltaTime;
            if(vel < 0) amtToTurn *= -1;
        }
        if (Keyboard.current.dKey.isPressed)
        {
            //right turn
            amtToTurn = vel * turn * Time.deltaTime;
            if(vel < 0) amtToTurn *= -1;   
        }

        //full turn
        transform.Rotate(0, amtToTurn, 0, Space.World);
    }

    void CameraChange() //arrow key version
    {
        if(Keyboard.current.upArrowKey.isPressed)
        {
            transform.Rotate(-camRotation, 0, 0);
        }
        if(Keyboard.current.downArrowKey.isPressed)
        {
            transform.Rotate(camRotation, 0, 0);
        }
    }
}

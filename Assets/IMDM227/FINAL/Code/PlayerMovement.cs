using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float accel; //fish's acceleration
    public float vel; //fish's velocity
    public float turn; //turn speed
    public float maxVel; //max velocity
    public float growAmount; //how much we grow every time we eat!
    public Vector3 lowBound; //movement bounds, so we can't swim out of the map
    public Vector3 highBound;

    public float camRotation; //amt to turn cam by w/ arrow keys

    void Update()
    {
        BasicMovement();
        Decelerate();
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
        
        //bounds check!
        transform.position = new Vector3
                (Mathf.Clamp(transform.position.x, lowBound.x, highBound.x), 
                Mathf.Clamp(transform.position.y, lowBound.y, highBound.y), 
                Mathf.Clamp(transform.position.z, lowBound.z, highBound.z));
    }

    void Decelerate()
    {
        //this is just so if we're not actively moving the fish forward, the fish will slow down
        if(!(Keyboard.current.wKey.isPressed || Keyboard.current.sKey.isPressed))
        {
            //if we're currently going forward, DECREASE acceleration
            if(vel > 0)
            {
                vel = Mathf.Max(vel - (accel * Time.deltaTime), -maxVel);  
            }
            
            //if we're currently going backward, INCREASE acceleration
            if(vel < 0)
            {
                vel = Mathf.Min(vel + (accel * Time.deltaTime), maxVel); 
            }

            //the BasicMovement() method handles applying the updated velocity to the position
        }
    }

    void BasicTurn() 
    {
        //also similar to car hw, but separate bc we want to be 
        //able to turn w/out necessarily moving at the same time
        
        float amtToTurn = 0;
        if (Keyboard.current.aKey.isPressed)
        {
            //for both turns, making the Turn speed a minimum, so we can still
            //turn even if fish is stationary
            //left turn
            amtToTurn = -vel * turn * Time.deltaTime;
            if(vel < 0) amtToTurn *= -1;

            //makes sure we're turning at least 'turn' amt (so fish can still
            //turn even if stationary)
            if(Mathf.Abs(amtToTurn) < turn)
            {
                //negative or positive
                amtToTurn = amtToTurn < 0 ? -turn : turn;
            }
        }
        if (Keyboard.current.dKey.isPressed)
        {
            //right turn
            amtToTurn = vel * turn * Time.deltaTime;
            if(vel < 0) amtToTurn *= -1;   

            if(Mathf.Abs(amtToTurn) < turn)
            {
                //negative or positive
                amtToTurn = amtToTurn < 0 ? -turn : turn;
            }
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

    public void GetBigger(float newScale)
    {
        //whenever we eat a fish, the mouth's Eat class will call JustEaten(), which
        //calls this method passing in the new scale--which is where we grow the player fish obj
        //scaling by the amount we've told it to grow, multiplied by the amt of points we just got
        transform.localScale = new Vector3(newScale, newScale, newScale);
        
    }
}

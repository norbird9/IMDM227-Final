using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Eat : MonoBehaviour
{
    public float castRadius; //radius we cast the eat sphere
    public float maxDistance; //max distance raycast can go
    public RaycastHit[] allCols; //will be used during raycast to store all the colliders we hit

    public float eatScore = 0; //keeps track of the score we have!
    
    void Update()
    {
        FishEat();
        
    }

    public void FishEat()
    {
        if(Keyboard.current.spaceKey.isPressed)
        {
            //get array of all the collisions we collect from the spherecast (in the form of RaycastHits)
            //spherecast casts a sphere starting at our mouth's position, spreading out at a radius that we declare,
            //in the mouth's forward direction, for a maximum distance we specify
            allCols = Physics.SphereCastAll(transform.position, castRadius, transform.forward, maxDistance);

            //check which are fish!!
            //RaycastHit objects have a lot of information we can extract--here we're just focusing on the
            //hit's transform component
            foreach(RaycastHit hit in allCols)
            {
                //anything that we can eat will have the tag Food--this way we only call JustEaten()
                //on fish we eat
                if(hit.transform.CompareTag("Food"))
                {
                    //destroy the fish after we've eaten it it's Digested now
                    Destroy(hit.transform.gameObject);
                    
                    //every fish object has a JustEaten method that returns however many points
                    //that fish is worth; add that to our eatScore, and pass that into GetBigger()
                    float newPoints = hit.transform.gameObject.GetComponent<Fish>().JustEaten();
                    eatScore += newPoints;
                    transform.parent.transform.gameObject.GetComponent<PlayerMovement>().GetBigger(newPoints);

                    Debug.Log("food found");  
                }
            }       
        }    
    }
}

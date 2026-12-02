using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Eat : MonoBehaviour
{
    public float castRadius; //radius we cast the eat sphere
    public float maxDistance; //max distance raycast can go
    public RaycastHit[] allCols; //will be used during raycast to store all the colliders we hit

    public int eatScore = 0; //keeps track of the score we have!
    void Update()
    {
        FishEat();
        
    }

    public void FishEat()
    {
        if(Keyboard.current.eKey.isPressed)
        {
            //we go into this block if we've hit a collider by the mouth when eating
            allCols = Physics.SphereCastAll(transform.position, castRadius, transform.forward);

            //check which are fish!!
            foreach(RaycastHit hit in allCols)
            {
                if(hit.transform.CompareTag("Food"))
                {
                    //destroy the fish after we've eaten it it's Digested now
                    Destroy(hit.transform.gameObject);
                    
                    //every fish object has a JustEaten method that returns however many points
                    //that fish is worth; add that to our eatScore
                    eatScore += hit.transform.gameObject.GetComponent<Fish>().JustEaten();
                    Debug.Log("food found");  
                }
            }       
        }    
    }
}

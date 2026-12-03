using UnityEngine;

public class Fish : MonoBehaviour
{
    
    void Update()
    {
        
    }

    public virtual float JustEaten()
    {
        return 1f; //the amt a fish is going to raise your score by; default is one
        
    }
}

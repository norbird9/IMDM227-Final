using UnityEngine;

public class Fish : MonoBehaviour
{
    
    void Update()
    {
        
    }

    public virtual int JustEaten()
    {
        return 1; //the amt a fish is going to raise your score by; default is one
        
    }
}

using UnityEngine;

public class BigFish : Fish
{
    public override float JustEaten()
    {
        //bigger fish are worth more
        return 1.5f; 
        
    }
}

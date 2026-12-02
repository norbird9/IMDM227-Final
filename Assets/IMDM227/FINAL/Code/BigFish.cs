using UnityEngine;

public class BigFish : Fish
{
    public override int JustEaten()
    {
        //bigger fish are worth more
        return 2; 
        
    }
}

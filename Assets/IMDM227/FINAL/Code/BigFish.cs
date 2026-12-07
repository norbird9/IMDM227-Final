using UnityEngine;

public class BigFish : Fish  //this class is for testing purposes (for a possible point system we ended up not using)
{
    public override float JustEaten()
    {
        //bigger fish are worth more
        return 1.2f; 
        
    }
}

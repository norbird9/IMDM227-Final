using UnityEngine;
using UnityEngine.InputSystem;

public class Eat : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        FishEat();
        
    }

    public void FishEat()
    {
        if(Keyboard.current.eKey.isPressed)
        {
            
        }
        
    }
}

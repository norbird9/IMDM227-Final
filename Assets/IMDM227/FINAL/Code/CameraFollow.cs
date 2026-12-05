using System.Numerics;
using UnityEngine;
using UnityEngine.InputSystem;





/// NOTE: NO LONGER USING THIS (decided to keep this file just in case though)



public class CameraFollow : MonoBehaviour
{

    GameObject pointCameraHere;
    public GameObject player;
    public Camera cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pointCameraHere = new GameObject();
        
    }

    // Update is called once per frame
    void Update()
    {
        CameraFollowMouse();
        
    }

    void CameraFollowMouse()
    {
        //UnityEngine.Vector3 mousePos = Mouse.current.position.ReadValue();
        
        //mousePos.z = player.transform.forward.z * 600;
        
        //Debug.Log(mousePos);

        UnityEngine.Vector3 p = Mouse.current.position.ReadValue();
        p.z = transform.forward.z * 20;
        UnityEngine.Vector3 pos = Camera.main.ScreenToWorldPoint(p);
        pointCameraHere.transform.position = pos;
        transform.LookAt(pointCameraHere.transform);
        //float pointX = Mathf.Clamp(mousePos.x, player.transform.forward.x - 100, player.transform.forward.x + 2000);
        //float pointY = Mathf.Clamp(mousePos.y, player.transform.forward.y - 100, player.transform.forward.y + 100);

        /*
        float pointX = Mathf.Clamp((mousePos.x - 1000) * 4, player.transform.localPosition.x -4000, cam.transform.localPosition.x + 4000);
        float pointY = Mathf.Clamp((mousePos.y - 450) * 2, player.transform.localPosition.y - 400, cam.transform.localPosition.y + 400);
        pointCameraHere.transform.position = 
                new UnityEngine.Vector3(pointX, pointY, cam.transform.localPosition.z * 20);
        
        float x1 = Mouse.current.position.x.magnitude - 1000;
        float y1 = Mouse.current.position.y.magnitude - 500;
        UnityEngine.Vector3 maybe = new UnityEngine.Vector3(player.transform.forward.x + x1,
                            player.transform.forward.y + y1, player.transform.forward.z * 20);


        //transform.LookAt(pointCameraHere.transform);
        UnityEngine.Vector3 trythis = new UnityEngine.Vector3(Mouse.current.position.ReadValue().x,
                                Mouse.current.position.ReadValue().y, player.transform.forward.z * 600);
        
        transform.LookAt(mousePos);
        */

        /*
        float pointX = transform.rotation.x - (mousePos.x - 1000);
        float pointY = transform.rotation.y - (mousePos.y - 500);
        transform.Rotate(new UnityEngine.Vector3(pointX, pointY, transform.rotation.z));
        */

    }
}

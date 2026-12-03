using NUnit.Framework.Constraints;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] fishTypes; //types of fish prefabs we could spawn

    public Vector3 lowerBounds; //all of our lower bounds
    public Vector3 upperBounds; //all of our upper bounds

    System.Random random = new System.Random(); //so we can randomly generate Where they will spawn

    void Start()
    {
        //fishTypes = new Fish[2];
        //fishTypes[1]

    }
    void Update()
    {
        SpawnFish();
        
    }

    void SpawnFish()
    {
        //get the unique spawn position of each fish!
        float posx = lowerBounds.x + ((upperBounds.x - lowerBounds.x) * (float)random.NextDouble());
        float posy = lowerBounds.y + ((upperBounds.y - lowerBounds.y) * (float)random.NextDouble());
        float posz = lowerBounds.z + ((upperBounds.z - lowerBounds.z) * (float)random.NextDouble());

        GameObject newFish = Instantiate(fishTypes[1]);
        newFish.transform.position = new Vector3(posx, posy, posz);
        
        
    }


}

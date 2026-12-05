using NUnit.Framework.Constraints;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] fishTypes; //types of fish prefabs we could spawn

    public int maxNumSpawn; //max num of fish we want to have in the world at once
    public static int currNumFish = 0; //current number of fish that are in our world
    public Vector3 lowerBounds; //all of our lower bounds
    public Vector3 upperBounds; //all of our upper bounds

    float spawnTime = 0; //keep track of amt of time between spawning
    public const float spawnInterval = 10f; //amt of seconds between spawning

    System.Random random = new System.Random(); //so we can randomly generate Where they will spawn

    void Start()
    {
        //fishTypes = new Fish[2];
        //fishTypes[1]

    }
    void Update()
    {
        //spawnTime will constantly have the amt of time passing added to it
        //once it's >= our spawn interval, we reset the timer and spawn a Fish
        //however, we only spawn fish if we're not over the max amt we can have spawned at once
        spawnTime += Time.deltaTime;
        if(spawnTime >= spawnInterval && currNumFish < maxNumSpawn)
        {
            spawnTime = 0;
            SpawnFish();
        }
        
        
        
    }

    void SpawnFish()
    {
        //get the unique spawn position of each fish!
        float posx = lowerBounds.x + ((upperBounds.x - lowerBounds.x) * (float)random.NextDouble());
        float posy = lowerBounds.y + ((upperBounds.y - lowerBounds.y) * (float)random.NextDouble());
        float posz = lowerBounds.z + ((upperBounds.z - lowerBounds.z) * (float)random.NextDouble());

        currNumFish++;
        GameObject newFish = Instantiate(WhichFish());
        newFish.transform.position = new Vector3(posx, posy, posz);
        
        
    }

    GameObject WhichFish() //returns which type of fish to spawn
    {
        return fishTypes[0];
        
    }


}

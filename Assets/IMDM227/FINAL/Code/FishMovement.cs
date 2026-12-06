using UnityEngine;

public class FishMovement : MonoBehaviour
{
    public float minSpeed = 1f;
    public float maxSpeed = 3f;
    public float swimSpeed = 2f;
    public float turnSpeed = 90f;

    public Vector3 destination;

    public Vector3 lowerBounds = new Vector3(-10f, 1f, -10f);
    public Vector3 upperBounds = new Vector3(20f, 10f, 20f);

    void Start()
    {
        Spawner spawner = FindFirstObjectByType<Spawner>();

        if (spawner != null)
        {
            lowerBounds = spawner.lowerBounds;
            upperBounds = spawner.upperBounds;
        }

        ChooseDestination();
    }

    void Update()
    {
        Vector3 direction = destination - transform.position;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                turnSpeed * Time.deltaTime
            );
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            destination,
            swimSpeed * Time.deltaTime
        );

        if (transform.position == destination)
        {
            ChooseDestination();
        }
    }

    void ChooseDestination()
    {
        float x = Random.Range(lowerBounds.x, upperBounds.x);
        float z = Random.Range(lowerBounds.z, upperBounds.z);

        destination = new Vector3(x, transform.position.y, z);

        swimSpeed = Random.Range(minSpeed, maxSpeed);
    }
}
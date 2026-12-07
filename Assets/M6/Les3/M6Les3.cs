using UnityEngine;

public class M6Les3 : MonoBehaviour
{
    [SerializeField] private Transform rocket;

    Vector3 velocity;
    Vector3 acc;
    void Start()
    {
        velocity = new Vector3(2, 0, 0);
    }

    void Update()
    {
        float distance = Vector3.Distance(rocket.position, Vector3.zero);
        acc = -2 * rocket.position / (distance * distance);

        velocity += acc * Time.deltaTime;
        rocket.position += velocity * Time.deltaTime;
        rocket.transform.rotation = Quaternion.LookRotation(Vector3.forward, velocity);
    }
}

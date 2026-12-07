using UnityEngine;

public class M6Les4 : MonoBehaviour
{
    [SerializeField] Transform sun, earth;

    [SerializeField] float angularVelocity = -0.1f;
    [SerializeField] float angleEarth = 0f;
    [SerializeField] float REarth = 3f;
    void Start()
    {
        
    }

    void Update()
    {
        earth.position = sun.position + PolarCoordinate(REarth, angleEarth);
        angleEarth += angularVelocity * Time.deltaTime;
    }

    private Vector3 PolarCoordinate(float R, float angle)
    {
        float x = R * Mathf.Cos(angle);
        float y = R * Mathf.Sin(angle);

        return new Vector3(x,y,0);
    }
}

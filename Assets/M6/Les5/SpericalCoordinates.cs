using UnityEngine;

public class SphericalCoordinates : MonoBehaviour
{
    public float radius = 5f;
    public float azimuth = 45f;
    public float elevation = 30f;
    public float speed = 5f;
    public float elevationSpeed = 20f;
    

    void Update()
    {
        float t = azimuth * Mathf.Deg2Rad;
        float f = elevation * Mathf.Deg2Rad;

        float x = radius * Mathf.Cos(f) * Mathf.Sin(t);
        float y = radius * Mathf.Sin(f);
        float z = radius * Mathf.Cos(f) * Mathf.Cos(t);

        transform.localPosition = new Vector3(x, y, z);

        azimuth += speed * Time.deltaTime; 
        elevation += elevationSpeed * Time.deltaTime;
    }
}


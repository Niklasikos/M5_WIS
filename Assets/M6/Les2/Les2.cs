using UnityEngine;

public class Les2 : MonoBehaviour
{
    [SerializeField] Transform[] points;
    [SerializeField] GameObject Ball;
    [SerializeField] pLine pLine;
    [SerializeField] Matrix3x3 matrix;
    [SerializeField] GVector[] vectors;

    Vector3 velocity = new Vector3(4, 3, 0);

    Vector2 minScreen , maxScreen;
    void Start()
    {
        minScreen = Camera.main.ScreenToWorldPoint(Vector2.zero);
        maxScreen = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height));
    }

    // Update is called once per frame
    void Update()
    {
        Ball.transform.position += velocity * Time.deltaTime;

        if(Ball.transform.position.x < minScreen.x || Ball.transform.position.x > maxScreen.x)
        {
            velocity.x *= -1;
        }
        if(Ball.transform.position.y < minScreen.y || Ball.transform.position.y > maxScreen.y)
        {
            velocity.y *= -1;
        }

        pLine.supportVector = points[0].position;
        pLine.directionVector = points[1].position - points[0].position;
    }
}

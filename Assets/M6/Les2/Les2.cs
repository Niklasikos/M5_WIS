using UnityEngine;

public class Les2 : MonoBehaviour
{
    [SerializeField] Transform[] points;
    [SerializeField] GameObject Ball;
    [SerializeField] pLine pLine;
    [SerializeField] Matrix3x3 matrix;
    [SerializeField] GVector[] vectors;

    Vector3 velocity = new Vector3(2, 1, 0);

    Vector2 minScreen , maxScreen;

    SpriteRenderer spriteRenderer;
    void Start()
    {
        minScreen = Camera.main.ScreenToWorldPoint(Vector2.zero);
        maxScreen = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height));
        spriteRenderer = Ball.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame

void Update()
{
    Ball.transform.position += velocity * Time.deltaTime;

    if (Ball.transform.position.x < minScreen.x || Ball.transform.position.x > maxScreen.x)
    {
        velocity.x *= -1;
    }

    if (Ball.transform.position.y < minScreen.y || Ball.transform.position.y > maxScreen.y)
    {
        velocity.y *= -1;
    }

    pLine.supportVector = points[0].position;
    pLine.directionVector = points[1].position - points[0].position;

    Vector3 direction = pLine.directionVector.normalized;

    Vector3 tangent = Vector3.Dot(velocity, direction) * direction;
    Vector3 normal = velocity - tangent;

    foreach (GVector arrow in vectors)
    {
        arrow.transform.position = Ball.transform.position;
    }

    vectors[0].vector = tangent;
    vectors[1].vector = normal;
    vectors[2].vector = velocity;


    Vector3 offset = Ball.transform.position - pLine.supportVector;

    float side = direction.x * offset.y - direction.y * offset.x;

    spriteRenderer.color = side > 0 ? Color.green : Color.red;
}

}

using UnityEngine;

public class Les8 : MonoBehaviour
{
    [SerializeField] private Transform[] positions;
    [SerializeField] private pLine[] lines;
    [SerializeField] private GVector[] vectors;
    void Start()
    {
        lines[0].SetColor(Color.black);
        lines[1].SetColor(Color.black);
    }

    // Update is called once per frame
    void Update()
    {
        vectors[0].transform.position = positions[0].position;
        vectors[0].vector = positions[1].position - positions[0].position;

        lines[0].supportVector = positions[0].position;
        lines[0].directionVector = (positions[2].position - positions[0].position).normalized;

        lines[1].supportVector = positions[0].position;
        lines[1].directionVector = new Vector3(lines[0].directionVector.y, -lines[0].directionVector.x, 0);

        vectors[1].transform.position = positions[0].position;
        vectors[2].transform.position = positions[0].position;

        vectors[1].vector = lines[0].directionVector;
        vectors[2].vector = lines[1].directionVector;

        vectors[1].vector *= Vector3.Dot(vectors[0].vector, vectors[1].vector);
        vectors[2].vector *= Vector3.Dot(vectors[0].vector, vectors[2].vector);
    }
}

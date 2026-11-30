using Unity.Mathematics;
using UnityEngine;

public class Triangle : MonoBehaviour
{
    [SerializeField] private Transform CircleA;
    [SerializeField] private Transform CircleB;
    [SerializeField] private Transform CircleC;
    [SerializeField] private LineRenderer lr;
    [SerializeField] private GameObject Circle;
    private GameObject AB;
    private GameObject BC;
    private GameObject CA;
    void Awake()
    {
        AB = Instantiate(Circle, (CircleA.position + CircleB.position) * 0.5f, Quaternion.identity);
        BC = Instantiate(Circle, (CircleB.position + CircleC.position) * 0.5f, Quaternion.identity);
        CA = Instantiate(Circle, (CircleC.position + CircleA.position) * 0.5f, Quaternion.identity);
    }
    void Update()
    {
        lr.SetPosition(0, CircleA.position);
        lr.SetPosition(1, CircleB.position);
        lr.SetPosition(2, CircleC.position);
        lr.SetPosition(3, CircleA.position);

        AB.transform.position = (CircleA.position + CircleB.position) * 0.5f;
        BC.transform.position = (CircleB.position + CircleC.position) * 0.5f;
        CA.transform.position = (CircleC.position + CircleA.position) * 0.5f;
    }
}
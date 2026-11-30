using UnityEngine;

public class Les5 : MonoBehaviour
{
    [SerializeField] Transform pointA;
    [SerializeField] Transform pointB;
    [SerializeField] Transform pointC;
    [SerializeField] Transform pointD;

    [SerializeField] pLine line1;
    [SerializeField] pLine line2;

    [SerializeField] Transform intersectionPoint;
    void Start()
    {
        
    }


    void Update()
    {
        line1.supportVector = pointA.position;
        line1.directionVector = pointB.position - pointA.position;

        line2.supportVector = pointC.position;
        line2.directionVector = pointD.position - pointC.position;

        intersectionPoint.position = line1.intersectionPoint(line2);
    }
}

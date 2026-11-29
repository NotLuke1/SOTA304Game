using UnityEngine;

public class sc_monsterMovementTest : MonoBehaviour
{
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private float moveSpeed;

    private Vector3[] pathArray;
    private void Start()
    {
        pathArray = new Vector3[lineRenderer.positionCount];
        for (int i = 0; i < pathArray.Length; i++)
        {
            pathArray[i] = lineRenderer.GetPosition(i);
        }

        transform.position = pathArray[0];
    }


    private int lastPoint = 0;
    private Vector3 currLeg;
    private void Update()
    {
        currLeg = pathArray[(lastPoint + 1) % pathArray.Length] - pathArray[lastPoint];

        if (currLeg.magnitude > ((transform.position + currLeg.normalized * moveSpeed * Time.deltaTime) - pathArray[lastPoint]).magnitude)
        {
            transform.Translate(currLeg.normalized * moveSpeed * Time.deltaTime);
        }
        else
        {

            float remainingMove = moveSpeed * Time.deltaTime - (pathArray[(lastPoint + 1) % pathArray.Length] - transform.position).magnitude;
            lastPoint = (lastPoint + 1) % pathArray.Length;
            currLeg = pathArray[(lastPoint + 1) % pathArray.Length] - pathArray[lastPoint];
            transform.position = pathArray[lastPoint];
            transform.Translate(currLeg.normalized *  remainingMove);
        }

        
    }
}

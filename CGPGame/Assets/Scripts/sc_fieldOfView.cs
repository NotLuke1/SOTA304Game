using System.Linq;
using UnityEngine;

public class sc_fieldOfView : MonoBehaviour
{
    [HeaderAttribute("FOV Stats")]
    [SerializeField] private float viewFov;
    [SerializeField] private float viewDistance;
    [SerializeField] private float viewCircleSize;
    [SerializeField] private int rayCount;
    [SerializeField] private LayerMask allVisableMask;
    [SerializeField] private LayerMask visibleMaskWithMonster;
    [SerializeField] private int fullBrightLayer;
    [SerializeField] private int fullShadowLayer;


    private Mesh viewMesh;
    private float angleBetweenRays;
    public float startAngle = 0;
    private Vector3 origin = Vector3.zero;

    void Start()
    {
        viewMesh = new Mesh();
        GetComponent<MeshFilter>().mesh = viewMesh;

        //Recenters the mesh or smth??? Dont remove it or everything is fucked lmao
        transform.position -= GetComponentInParent<Transform>().position;

    }

    //Creates a mesh in runtime for the view cone. Raycasts used to block view when covered by objects. Variable rayCount is the number of raycasts used.

    public void updateFOVMesh()
    {

        //Initiates structures that are used to create the mesh
        angleBetweenRays = viewFov / rayCount;

        Vector3[] vertices = new Vector3[rayCount + 2];
        Vector2[] uvs = new Vector2[vertices.Length];
        int[] triangles = new int[rayCount * 3];
        vertices[0] = origin;

        float currAngle = startAngle;

        instMonsterCheck();

        //Each raycast sets a vertex for the mesh, either at the max distance or at a collision point.
        int vertexIndex = 1;
        int triangleIndex = 0;
        for (int i = 0; i <= rayCount; i++)
        {
            Vector3 vertex;
            RaycastHit2D hitData = Physics2D.Raycast(origin, vectorFromAngle(currAngle), viewDistance, allVisableMask);
            checkMonsterInFOV(Physics2D.Raycast(origin, vectorFromAngle(currAngle), viewDistance, visibleMaskWithMonster), i);

            if (hitData.collider == null)
            {
                //If the ray goes its full distance without a hit.
                vertex = origin + vectorFromAngle(currAngle) * viewDistance;
            }
            else if (hitData.collider.gameObject.layer == fullBrightLayer)
            {

                /*If the object hit should still be lit, the vertex is adjusted.
                 * Another ray is cast backwards from the max distance until it collides with the same object.
                 * The vertex is placed on the other side of the object.
                 */
                RaycastHit2D[] hitData2 = Physics2D.LinecastAll(origin + vectorFromAngle(currAngle).normalized * viewDistance, hitData.point, allVisableMask);
                vertex = hitData2[hitData2.Length - 1].point;

            }
            else
            {
                //If the ray hits an object that shouldn't be illuminated.
                vertex = hitData.point;
            }
            vertices[vertexIndex] = vertex;

            //Creates the mesh's triangles from the vertices
            if (i > 0)
            {
                triangles[triangleIndex] = 0;
                triangles[triangleIndex + 1] = vertexIndex - 1;
                triangles[triangleIndex + 2] = vertexIndex;

                triangleIndex += 3;
            }

            vertexIndex++;
            currAngle -= angleBetweenRays;
        }


        //Creates the mesh and updates bounds so it is always visible
        viewMesh.vertices = vertices;
        viewMesh.uv = uvs;
        viewMesh.triangles = triangles;
        viewMesh.bounds = new Bounds(origin, Vector3.one * 1000f);

        calcMonsterCheck();
    }


    //Functions for calculating the quality of a taken photo based on how many rays hit the monster.
    private float[] monsterFOVCheckArray;
    private float monsterCheckTotal = 0;
    private void instMonsterCheck()
    {
        //monsterFOVCheckArray = new float[rayCount + 1];
        monsterCheckTotal = 0;
    }
    private void checkMonsterInFOV(RaycastHit2D hitData, int currRay)
    {
        //Adds 1 to the frame's total if the ray hits the monster. If distance should be used in calculations, number added can be proportional to the distance of the ray
        if (hitData.collider != null)
        {
            if (hitData.collider.gameObject.tag == "Monster") { monsterCheckTotal += 1; }
        }
        
        
    }

    [HideInInspector] public float photoQuality = 0;
    private void calcMonsterCheck()
    {
        //Divides by ray count to give a percentage photo quality
        photoQuality = monsterCheckTotal / ((float)rayCount + 1f);

    }


    //Mathematical funtions to convert between vectors and angles.
    private Vector3 vectorFromAngle(float angle)
    {
        float angleRad = angle * (Mathf.PI / 180f);
        return new Vector3(Mathf.Cos(angleRad), Mathf.Sin(angleRad));
    }

    /*
    public void setFacingDirection(Vector3 newFacingDirection)
    {
        newFacingDirection = newFacingDirection.normalized;
        float newAngle = Mathf.Atan2(newFacingDirection.y, newFacingDirection.x) * Mathf.Rad2Deg;
        if (newAngle < 0) newAngle += 360;
        startAngle = newAngle + viewFov/2f;
    }
    */

    public void setFacingDirection(float newFacingAngle)
    {
        startAngle = newFacingAngle + viewFov / 2f;
    }

    //Getters and Setters

    public void setOrigin(Vector3 newOrigin)
    {
        origin = newOrigin;

    }

    public float getRotation()
    {
        return startAngle - viewFov/2f;
    }

    public float getFOV()
    {
        return viewFov;
    }

    public float getViewDistance()
    {
        return viewDistance;
    }

    public void setFOV(float newFOV)
    {
        viewFov = newFOV;
    }

    public void setViewDistance(float newViewDistance)
    {
        viewDistance = newViewDistance;
    }




}

using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;

enum AnimationType
{
    Walking,
    Idle,
}

public class PlayerController : MonoBehaviour
{
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Camera cam;
    [SerializeField] private NavMeshAgent defaultPlayerNav;
    [SerializeField] private float sampleRadius = 2f;
    [SerializeField] private LineRenderer line;
    [SerializeField] private float heightOffSet = 0.5f;
    
    private bool isMoving = false;
    private AnimationType currentAnimationType;
    private NavMeshPath path;
    private NavMeshAgent playerNav;

    void Awake()
    {
        line.useWorldSpace = true;
        playerNav = defaultPlayerNav;
    }
    
    void Update()
    {
        if (playerNav.hasPath && !playerNav.pathPending)
        {
            DrawPath(playerNav.path.corners);
        }
        else
        {
            line.positionCount = 0;
        }
        
        if (isMoving && playerNav.remainingDistance == 0f) 
        {
            isMoving = false;
            currentAnimationType = AnimationType.Idle;
            Debug.Log("on position");
        }

        if (Input.GetMouseButtonDown(1))
        {      
            if (TryGetNavMeshPosition(out Vector3 targetPosition))
            {
                playerNav.SetDestination(targetPosition);
                isMoving = true;
                currentAnimationType = AnimationType.Walking;
                Debug.Log("im on ma way");
            }
            else
            {
                Debug.Log("cannot go there");
            }
        }
    }

    void DrawPath(Vector3[] corners)
    {
        line.positionCount = corners.Length;
        for (int i = 0; i < corners.Length; i++)
        {
            line.SetPosition(i, corners[i] + Vector3.up * heightOffSet);
        }
    }

    bool TryGetNavMeshPosition(out Vector3 navMeshPoint)
    {
        Debug.Log("TryGetNavMeshPosition");
        navMeshPoint = Vector3.zero;
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, math.INFINITY, groundLayer))
        {
            if (NavMesh.SamplePosition(hit.point, out NavMeshHit navHit, sampleRadius, NavMesh.AllAreas))
            {
                navMeshPoint = hit.point;
                return true;
            }
        }
        return false;
    }

    public void SetPlayer(NavMeshAgent agent)
    {
        playerNav = agent;
    }
}

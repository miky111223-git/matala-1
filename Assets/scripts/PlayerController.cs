using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;

public class PlayerController : MonoBehaviour
{
    const string RUN_ANIM_TRIGGER = "IsRun";
    
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Camera cam;
    [SerializeField] private GameObject defaultPlayer;
    [SerializeField] private float sampleRadius = 2f;
    [SerializeField] private LineRenderer line;
    [SerializeField] private float heightOffSet = 0.5f;

    private bool isMoving = false;
    private NavMeshPath path;
    private NavMeshAgent playerNav;
    private Animator playerAnimator;

    void Awake()
    {
        line.useWorldSpace = true;
        playerNav = defaultPlayer.GetComponent<NavMeshAgent>();
        playerAnimator = defaultPlayer.GetComponent<Animator>();
    }

    void Update()
    {
        if (!playerNav)
        {
            Debug.Log("no player selected");
            return;
        }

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
            playerAnimator.SetBool(RUN_ANIM_TRIGGER, false);
        }

        if (Input.GetMouseButtonDown(1))
        {      
            if (TryGetNavMeshPosition(out Vector3 targetPosition))
            {
                playerNav.SetDestination(targetPosition);
                isMoving = true;
                playerAnimator.SetBool(RUN_ANIM_TRIGGER, true);
                Debug.Log($"omw to {targetPosition}");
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
        navMeshPoint = Vector3.zero;
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);

        bool raycastSuccess = Physics.Raycast(ray, out RaycastHit hit, math.INFINITY, groundLayer);

        if (raycastSuccess && NavMesh.SamplePosition(hit.point, out NavMeshHit meshHit, sampleRadius, NavMesh.AllAreas))
        {
            navMeshPoint = meshHit.position;
            return true;
        }

        return false;
    }

    public void SetPlayer(GameObject player)
    {
        playerNav = player.GetComponent<NavMeshAgent>();
        playerAnimator = player.GetComponent<Animator>();
    }
}

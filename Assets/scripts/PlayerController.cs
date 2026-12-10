using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;

public class PlayerController : MonoBehaviour
{
    const string RUN_ANIM_TRIGGER = "IsRun";
    
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private GameObject defaultPlayer;
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private float sampleRadius = 2f;
    [SerializeField] private float heightOffSet = 0.5f;

    private bool isMoving = false;
    private NavMeshPath path;
    private NavMeshAgent playerNav;
    private Animator playerAnimator;

    void Awake()
    {
        lineRenderer.enabled = true;
        
        if (defaultPlayer)
        {
            playerNav = defaultPlayer.GetComponent<NavMeshAgent>();
            playerAnimator = defaultPlayer.GetComponent<Animator>();
        }
    }

    void Update()
    {
        if (!playerNav)
        {
            // no player selected (in case defaultPlayer == null)
            return;
        }

        if (playerNav.hasPath && !playerNav.pathPending)
        {
            DrawPath(playerNav.path.corners);
        }
        else
        {
            lineRenderer.positionCount = 0;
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
            }
        }
    }

    void DrawPath(Vector3[] corners)
    {
        lineRenderer.positionCount = corners.Length;
        for (int i = 0; i < corners.Length; i++)
        {
            lineRenderer.SetPosition(i, corners[i] + Vector3.up * heightOffSet);
        }
    }

    bool TryGetNavMeshPosition(out Vector3 navMeshPoint)
    {
        navMeshPoint = Vector3.zero;
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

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

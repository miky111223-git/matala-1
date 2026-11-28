using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour
{
    
    [SerializeField] LayerMask groundLayer;
    [SerializeField] NavMeshAgent PlayerNav;
    [SerializeField] private Camera cam;
    [SerializeField] private float sampleRadius = 2f;
    [SerializeField] private LineRenderer line;

    [SerializeField] private float heightOffSet = 0.5f;
    
    NavMeshPath path;

    void Awake()
    {
        line.useWorldSpace = true;
    }
    
    void Update()
    {

        if (PlayerNav.hasPath && !PlayerNav.pathPending)
        {
            DrawPath(PlayerNav.path.corners);
        }
        else
        {
            line.positionCount = 0;
        }
        
        if (Input.GetMouseButton(1))
        {      
            if (TryGetNavMeshPosition(out Vector3 targetPosition))
            { 
                
                PlayerNav.SetDestination(targetPosition);
               
                if (!PlayerNav.isStopped && PlayerNav.remainingDistance <= 0.5f)
                {
                    Debug.Log("on position");
                }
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

    bool TryGetNavMeshPosition(out Vector3 NavMeshPoint)
    {
        NavMeshPoint = Vector3.zero;
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, math.INFINITY, groundLayer))
        {
            if (NavMesh.SamplePosition(hit.point, out NavMeshHit navHit, sampleRadius, NavMesh.AllAreas))
            {
                NavMeshPoint = hit.point;
                return true;
            }
        }
        return false;
    }
}

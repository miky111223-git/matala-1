using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Rendering;



public class PlayerSelectionManager : MonoBehaviour
{
    [SerializeField] LayerMask playerLayer;
    [SerializeField] private Camera cam;
    private NavMeshAgent correntPlayer;
    PlayerController _PC;

    void Awake()
    {
        _PC = GetComponent<PlayerController>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            correntPlayer = GetPlayer();
            if (correntPlayer != null)
            { 
                _PC.SetPlayer(correntPlayer);
            }
        }
    }
    
    NavMeshAgent GetPlayer()
    { 
        
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, math.INFINITY, playerLayer))
        {
            correntPlayer = hit.collider.GetComponentInParent<NavMeshAgent>();
            return correntPlayer;
        }
        
        return null;
    }
}

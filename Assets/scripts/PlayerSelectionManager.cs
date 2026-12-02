using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Rendering;



public class PlayerSelectionManager : MonoBehaviour
{
    [SerializeField] LayerMask playerLayer; //pick player layer for the playable character 
    [SerializeField] private Camera cam; //pick the main camera from where the game will be play
    private NavMeshAgent correntPlayer; //this will mark what character will be control 
    PlayerController playerController; //

    void Awake()
    {
        playerController = GetComponent<PlayerController>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            correntPlayer = GetPlayer();
            if (correntPlayer != null)
            { 
                playerController.SetPlayer(correntPlayer);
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

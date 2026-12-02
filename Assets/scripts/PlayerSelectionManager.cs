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
    [SerializeField] PlayerController playerController;
    
    void Update()
    {
        if (Input.GetMouseButtonDown(0)) //left click on a playable character 
        {
            correntPlayer = GetPlayer(); //put what you get on the control player
            if (correntPlayer != null) //to check if you didnt click on playable character nothing will happen
            { 
                playerController.SetPlayer(correntPlayer);
            }
        }
    }
    
    /// <summary>
    /// send a ray from the camera to check on what you click
    /// if this have the player layer it will put the character you clicked on
    /// </summary>
    /// <returns></returns>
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

using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

public class PlayerSelectionManager : MonoBehaviour
{
    [SerializeField] LayerMask playerLayer; //pick player layer for the playable character 
    [FormerlySerializedAs("cam")] [SerializeField] private Camera mainCamera; //pick the main camera from where the game will be play
    [SerializeField] PlayerController playerController;
    
    void Update()
    {
        if (Input.GetMouseButtonDown(0)) //left click on a playable character 
        {
            GameObject currentPlayer = GetPlayer(); //put what you get on the control player
            if (currentPlayer) //to check if you didnt click on playable character nothing will happen
            { 
                playerController.SetPlayer(currentPlayer);
            }
        }
    }
    
    /// <summary>
    /// send a ray from the camera to check on what you click
    /// if this have the player layer it will return the character you clicked on
    /// </summary>
    /// <returns></returns>
    GameObject GetPlayer()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, math.INFINITY, playerLayer))
        {
            return hit.collider.gameObject;
        }
        
        return null;
    }
}

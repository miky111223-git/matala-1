using System;
using UnityEngine;
using UnityEngine.Events;

public class GameClear : MonoBehaviour
{
    const string PLAYER_TAG = "Player";

    [SerializeField] private UnityEvent<string> onGameClear;
    
    private bool isGameClear = false;
    
    private void OnTriggerEnter(Collider other)
    {
        if (!isGameClear && other.CompareTag(PLAYER_TAG))
        {
            isGameClear = true;
            onGameClear.Invoke(other.name);
        }
    }
}

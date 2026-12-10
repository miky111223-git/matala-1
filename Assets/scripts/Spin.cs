using UnityEngine;

public class Spin : MonoBehaviour
{
    [SerializeField] private Vector3 spinSpeed = new Vector3(0, -20, 0);

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(spinSpeed * Time.deltaTime);   
    }
}

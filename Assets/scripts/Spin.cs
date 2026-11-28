using UnityEngine;

public class Spin : MonoBehaviour
{
    [SerializeField]
    Vector3 SpinSpeed = new Vector3(0, -20, 0);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
     this.transform.Rotate(SpinSpeed * Time.deltaTime);   
    }
}

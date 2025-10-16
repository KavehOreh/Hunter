using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyAnimals : MonoBehaviour

{
    private void Start()
    {
        
    }

    // Start is called before the first frame update
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Q"))
        {
            Destroy(other.gameObject);
            Destroy(gameObject);
            Debug.Log("консоль");

        }

        
    }
    
}

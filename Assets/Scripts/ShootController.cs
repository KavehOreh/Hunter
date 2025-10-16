using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ShootController : MonoBehaviour
{
    public GameObject bullet;
    public Transform barrel;
    private Quaternion bulletRotation;
    // Start is called before the first frame update
    void Update()
    {

        bulletRotation = Quaternion.Euler(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, -90);
        if (Input.GetMouseButtonDown(0))
        {
            Instantiate(bullet, barrel.position ,bulletRotation);
        }


    }
}

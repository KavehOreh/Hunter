using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimalsController : MonoBehaviour
{

    public GameObject[] Animals;
    private int index;
    private Vector3 position;
    private int spawnCount;


    private void Start()
    {
        InvokeRepeating("Spawn", 2, 3);
    }
    void Spawn()
    {
        for (int i = 0; i < spawnCount; i++)
        {
            position = new Vector3(Random.Range(-1, -73), 0, Random.Range(42, 64));
            index = Random.Range(0, Animals.Length);
            Instantiate(Animals[index], position, Animals[index].transform.rotation);
        }
        spawnCount++;
    }
    


        

  
        
    }

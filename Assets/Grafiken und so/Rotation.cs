using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotation : MonoBehaviour
{
    public float speed = 4;

    void Update()
    {
        transform.Rotate(new Vector3(0,1,0)*speed * Time.deltaTime);
       
    }
}

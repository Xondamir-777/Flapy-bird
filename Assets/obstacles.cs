
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class obstacles : MonoBehaviour
{
    public float speed = 0.3f;
    private void FixedUpdate()
    {
        transform.position += ((Vector3.left * speed) * Time.deltaTime);
    }

}

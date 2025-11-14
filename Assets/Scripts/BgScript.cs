using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BgScript : MonoBehaviour
{
    Camera camera;
    float shiftDist;
    void Start()
    {
        camera = FindObjectOfType<Camera>();
        shiftDist = GetComponentInChildren<SpriteRenderer>().bounds.size.y;
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.y - camera.transform.position.y < -shiftDist)
        {
            Vector3 newPos = new Vector3(
                transform.position.x,
                camera.transform.position.y,
                transform.position.z
                );
            transform.position = newPos;
        }
    }
}

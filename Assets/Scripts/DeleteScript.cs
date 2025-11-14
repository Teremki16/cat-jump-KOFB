using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeleteScript : MonoBehaviour
{
    Camera camera;
    float DIEzone = 10f;
    void Start()
    {
        camera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        if (camera.transform.position.y - transform.position.y > DIEzone)
        {
            Destroy(gameObject);
        }
    }
}

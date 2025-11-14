using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollowScript : MonoBehaviour
{
    [SerializeField] float speed = 100f;
    Transform target;
    void Start()
    {
        target = FindObjectOfType<PlayerScript>().transform;
    }

    // Update is called once per frame
    void Update()
    {
        if(target.position.y - 3f > transform.position.y)
        {
            Vector3 newPos = new Vector3(transform.position.x, target.position.y - 3f,
                transform.position.z);
            transform.position = Vector3.Lerp(transform.position, newPos , speed);
        }
    }
}

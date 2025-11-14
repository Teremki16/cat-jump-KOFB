using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    [SerializeField] float speed = 5f;
    float dir;
    Rigidbody2D rb;

    [SerializeField] GameObject particles;

    public void SpawnParticles(Sprite sprite)
    {
        GameObject p = Instantiate(particles, transform.position + Vector3.down * 0.75f, Quaternion.identity);
        p.GetComponent<ParticleSystem>().textureSheetAnimation.RemoveSprite(0);
        p.GetComponent<ParticleSystem>().textureSheetAnimation.AddSprite(sprite);
    }


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        dir = Input.GetAxis("Horizontal");
        FindObjectOfType<GameController>().UpdateScore(transform.position);
        GetComponent<Animator>().SetFloat("speed", rb.velocity.y);

        if (transform.position.x > 2.5f)
        {
            transform.position = new Vector3(-2.5f, transform.position.y, transform.position.z);
        }
        if (transform.position.x < -2.5f)
        {
            transform.position = new Vector3(2.5f, transform.position.y, transform.position.z);
        }

        if(Camera.main.transform.position.y - transform.position.y > 15f)
        {
            FindObjectOfType<GameController>().enableGameOverPanel();
        }
    }
    private void FixedUpdate()
    {
        Vector2 velocity = rb.velocity;
        velocity.x = dir * speed;
        rb.velocity = velocity;
    }
}

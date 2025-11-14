using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformScript : MonoBehaviour
{
    [SerializeField] float jumpForce = 10f;
    [SerializeField] bool isCrach = false;
    [SerializeField] bool isFake = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (collision.gameObject.GetComponent<Rigidbody2D>().velocity.y > 0f) return;
            SpriteRenderer[] r = GetComponentsInChildren<SpriteRenderer>();
            for (int i = 0; i < r.Length; i++)
            {
                r[i].color = new Color(1f, 1f, 1f, 0.5f);
            }
            Destroy(gameObject, 0.5f);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.relativeVelocity.y <= 0f)
        {
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
            if(rb != null)
            {
               rb.velocity = Vector2.up * jumpForce;
                Sprite sprite = GetComponentInChildren<SpriteRenderer>().sprite;
                collision.gameObject.GetComponent<PlayerScript>().SpawnParticles(sprite);
                if (isCrach)
                {
                    SpriteRenderer[] r = GetComponentsInChildren<SpriteRenderer>();
                    for (int i = 0;i < r.Length; i++)
                    {
                        r[i].color = new Color(1f, 1f, 1f, 0.5f);
                    }
                    Destroy(gameObject, 0.5f);
                }
            }
        }
    }
}

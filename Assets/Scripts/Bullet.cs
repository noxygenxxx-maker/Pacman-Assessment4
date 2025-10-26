using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField]private float speed=0.4f;
    Vector2 dir;
    bool begin=false;
    public void SetDir(Vector2 Dir) { 
        dir = Dir;
        begin = true;
        this.gameObject.SetActive(true);
    }
    private void FixedUpdate()
    {
        if (begin) { 
            transform.Translate(dir*speed);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Wall")) {
            DestroyThisBullet();
        }
    }
    public void DestroyThisBullet() {
        Destroy(this.gameObject);
    }
}

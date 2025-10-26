using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PacmanMove : MonoBehaviour
{
	public float speed = 0.4f;
	public Transform arrows;
	public GameObject bullet;

    private UIController controller;
    Vector2 dest = Vector2.zero;
	int lastDir = 0;
	bool faceRight;

    void Start()
	{
		dest = transform.position;
        controller = GameObject.FindGameObjectWithTag("GameController").GetComponent<UIController>();
    }
    private void Update()
    {
        if (!Call.Call_GameState()) return;
		if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)) {
			Shot();
		}
    }
    void FixedUpdate()
	{
        if (!Call.Call_GameState()) return;
        // Move closer to Destination
        Vector2 p = Vector2.MoveTowards(transform.position, dest, speed);
		GetComponent<Rigidbody2D>().MovePosition(p);

		// Check for Input if not moving
		if ((Vector2)transform.position == dest)
		{
			if ((Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) && Valid(Vector2.up))
			{
				dest = (Vector2)transform.position + Vector2.up;
				lastDir = 1;
			}
			if ((Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) && Valid(Vector2.right))
			{
				dest = (Vector2)transform.position + Vector2.right;
				lastDir = 0;
			}
			if ((Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) && Valid(-Vector2.up))
			{
				dest = (Vector2)transform.position - Vector2.up;
				lastDir = 3;
			}
			if ((Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) && Valid(-Vector2.right))
			{
				dest = (Vector2)transform.position - Vector2.right;
				lastDir = 2;
			}
			arrows.transform.localEulerAngles = new Vector3(0, 0, lastDir * 90);
			faceRight = false;
		}

		if (faceRight)
		{
			GetComponent<Animator>().SetFloat("DirX", 1);
			GetComponent<Animator>().SetFloat("DirY", 0);
		}
		else {
            // Animation Parameters
            Vector2 dir = dest - (Vector2)transform.position;
            GetComponent<Animator>().SetFloat("DirX", dir.x);
            GetComponent<Animator>().SetFloat("DirY", dir.y);
        }
	}
	void Shot() {
		if (controller.FireBullet()) {
            var bullet_script = Instantiate(bullet).GetComponent<Bullet>();
            bullet_script.SetDir(GetDirection(lastDir));
            bullet_script.transform.position = transform.position;
        }
	}
    Vector2 GetDirection(int index) => index switch
    {
        0 => new Vector2(1, 0),
        1 => new Vector2(0, 1),
        2 => new Vector2(-1, 0),
        3 => new Vector2(0, -1),
        _ => Vector2.zero 
    };
    bool Valid(Vector2 dir)
	{
		// Cast Line from 'next to Pac-Man' to 'Pac-Man'
		Vector2 pos = transform.position;
		RaycastHit2D hit = Physics2D.Linecast(pos + dir, pos);
		return (hit.collider == GetComponent<Collider2D>());
	}
	public bool GetLastDir(int dir)
	{
		return lastDir==dir;
	}

    public void Resurgence(Vector3 startPos) {
        dest =startPos;

		lastDir = 0;
		arrows.transform.localEulerAngles = new Vector3(0, 0, 0);
		faceRight = true;
    }
}

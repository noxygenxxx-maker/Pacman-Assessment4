using UnityEngine;

public class GhostMove : MonoBehaviour
{
	public AudioSource source;
	public AudioClip sound;
	public Transform[] waypoints;

	private int cur = 0;
	private int lastCur = -1;

	private Vector3 startPos;
	private bool isDead=false;
	private bool isResurgence=false;
	private SpriteRenderer spriteRenderer;
	private UIController controller;

	public float speed = 0.3f;

	void Start()
	{
		source.clip = sound;
		startPos = transform.position;
		spriteRenderer = GetComponent<SpriteRenderer>();
		controller = GameObject.FindGameObjectWithTag("GameController").GetComponent<UIController>();
	}

	void FixedUpdate()
	{
        if (!Call.Call_GameState()) return;
        if (isDead)
		{ 
			Destroy();
			return;
		}
		if (isResurgence)
		{
			Resurgence();
			return;
		}
		// Waypoint not reached yet? then move closer
		if (transform.position != waypoints[cur].position)
		{
			if (lastCur == cur && lastCur!=1) {
                GetComponent<CircleCollider2D>().enabled = true;
				lastCur = -1;
            }
			Vector2 p = Vector2.MoveTowards(transform.position,
				waypoints[cur].position,
				speed);
			GetComponent<Rigidbody2D>().MovePosition(p);
		}
		// Waypoint reached, select next one
		else cur = (cur + 1) % waypoints.Length;

		// Animation
		Vector2 dir = waypoints[cur].position - transform.position;
		GetComponent<Animator>().SetFloat("DirX", dir.x);
		GetComponent<Animator>().SetFloat("DirY", dir.y);
	}

	void OnTriggerEnter2D(Collider2D co)
	{
		if (co.CompareTag("Bullet")) {
			co.GetComponent<Bullet>().DestroyThisBullet();
			DestroyThisGhost();
		}
		else if (co.name == "pacman")
		{
			int dir = 0;
			if (transform.position.x > co.transform.position.x) dir = 0;
			else if (transform.position.x < co.transform.position.x) dir = 2;
			else if (transform.position.y > co.transform.position.y) dir = 1;
			else if (transform.position.y < co.transform.position.y) dir = 3;
			bool isLastDir = co.GetComponent<PacmanMove>().GetLastDir(dir);
			if (isLastDir)
				DestroyThisGhost();
			else
			{
				//Destroy(co.gameObject);
				Messenger.Broadcast(GameEvent.PACMAN_HIT);
				source.Play();
			}

		}
	}
	public void DestroyThisGhost() {
        isDead = true;
        lastCur = cur + 1;
        GetComponent<CircleCollider2D>().enabled = false;
        spriteRenderer.color = new Color(1, 1, 1, 0.3f);
    }

    private void Destroy()
	{
		transform.position = Vector2.MoveTowards(transform.position, startPos, speed);
		if (transform.position == startPos)
		{
			isResurgence = true;
			isDead = false;
		}
	}
	private void Resurgence()
	{
		spriteRenderer.color = new Color(1, 1, 1, Mathf.MoveTowards(spriteRenderer.color.a, 1, 0.01f));
		if (spriteRenderer.color.a == 1)
		{
			isResurgence = false;
		}
	}
}

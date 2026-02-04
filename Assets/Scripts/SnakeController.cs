using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SnakeController : Entity
{
    [SerializeField] Vector3 velocity = Vector3.zero;
    Rigidbody rb;

    Vector3 mousePosPrev = Vector3.zero;
    [SerializeField]
    float invincibilityTime = 0.5f;
    bool isInvincible = false;

    Vector3 offset = Vector3.zero;

    [SerializeField]
    GameObject BodyPartPrefab;

    [SerializeField]
    GameObject BodypartParent;

    List<MoveBodyPart> snakeBody = new List<MoveBodyPart>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        for (int i = 0; i < life; i++)
        {
            CreateNewBodyPart();
        }

        if (lifeText)
        {
            lifeText.text = life.ToString();
        }
    }

    private void Start()
    {
        onDeath += EndGame;
    }

    void EndGame()
    {
        GameManager.PlayerLose();
        gameObject.SetActive(false);
    }

    private void CreateNewBodyPart()
    {
        GameObject newBodyPart = Instantiate(BodyPartPrefab, transform.position, Quaternion.identity);

        MoveBodyPart move = newBodyPart.GetComponent<MoveBodyPart>();

        if (snakeBody.Count > 0)
        {
            move.target = snakeBody[snakeBody.Count - 1].transform;
        }
        else
        {
            move.target = transform;
            move.distanceRatio = 0;
        }

        snakeBody.Add(move);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            mousePosPrev = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }

        if (Input.GetMouseButton(0))
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            offset += mousePos - mousePosPrev;
            mousePosPrev = mousePos;
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Time.timeScale==0)
        {
            return;
        }
        velocity.x = offset.x / Time.fixedDeltaTime;

        offset = Vector3.zero;

        rb.linearVelocity = velocity;
    }

    private void OnCollisionEnter(Collision collision)
    {
        bool flowControl = ManageCollision(collision);
        if (!flowControl)
        {
            return;
        }
    }
    private void OnCollisionStay(Collision collision)
    {
        ManageCollision(collision);
    }

    private bool ManageCollision(Collision collision)
    {
        if (isInvincible)
        {
            return false;
        }

        Entity otherEntity = collision.gameObject.GetComponent<Entity>();

        if (otherEntity && (collision.transform.position.y - collision.collider.bounds.extents.y) > transform.position.y)
        {
            StartCoroutine(InvincibilityCoroutine());
            TakeDamage();

            snakeBody.RemoveAt(0);
            if (snakeBody.Count > 0)
            {
                snakeBody[0].target = transform;
                snakeBody[0].distanceRatio = 0;
            }

            otherEntity.TakeDamage();

            GameManager.AddScore(1);

        }

        return true;
    }

    IEnumerator InvincibilityCoroutine()
    {
        isInvincible = true;

        yield return new WaitForSeconds(invincibilityTime);

        isInvincible = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        ExtraLife extraLife = other.gameObject.GetComponent<ExtraLife>();

        if (extraLife != null)
        {
            AddLife(extraLife.extraLife);

            for(int i = 0; i < extraLife.extraLife; i++)
            {
                CreateNewBodyPart();
            }

            Destroy(extraLife.gameObject);
        }
    }
}

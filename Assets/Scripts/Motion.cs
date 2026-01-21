using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Motion : MonoBehaviour
{
    enum Direction { Right, Left };
    [SerializeField] Direction moveDirection;
    float initialSpeed;
    [SerializeField][Range(0f, 5f)] float moveSpeed;
    GameObject currentTarget;
    void Start() { initialSpeed = moveSpeed; }
    void Update() { Move(); }

    void Move()
    {
        float delta = moveSpeed * Time.deltaTime;
        if (moveDirection == Direction.Left)
            transform.Translate(Vector2.left * delta);
        else if (moveDirection == Direction.Right)
            transform.Translate(Vector2.right * delta);
    }

    public void SetMoveSpeed(float speed)
    {
        moveSpeed = Mathf.Clamp(speed, 0f, 5f);
    }
}

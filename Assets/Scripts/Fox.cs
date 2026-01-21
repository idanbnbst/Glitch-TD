using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fox : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        JumpOver(other);
    }

    void JumpOver(Collider2D other)
    {
        if (other.tag == "Obstacle")
            GetComponent<Animator>().SetTrigger("doJump");
    }
}

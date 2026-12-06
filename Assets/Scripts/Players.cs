using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Players : MonoBehaviour
{

    public bool player1;
    public float speed=3;
    public Rigidbody2D rb;
    private float move;
    private Vector2 startPosition;

    // Start is called before the first frame update
    void Start()
    {
        startPosition=transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (player1)
        {
            move=Input.GetAxisRaw("Vertical1");
        }
        else
        {
            move=Input.GetAxisRaw("Vertical2");

        }

        rb.velocity=new Vector2(rb.velocity.x,move*speed);
    }

    public void Reset()
    {
        transform.position=startPosition;
        rb.velocity=Vector2.zero;
    }
}

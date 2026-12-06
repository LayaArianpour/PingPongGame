using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AI : MonoBehaviour
{

    public float speed=3;
    public GameObject ball;
    public Vector2 ballPosition;
    

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    public void Move()
    {
        ballPosition=ball.transform.position;
        if (transform.position.y>ballPosition.y)
        {
            transform.position+=new Vector3(0,-speed*Time.deltaTime);
            // x=0  , y=-speed*Time.deltaTime
        }
        if (transform.position.y<ballPosition.y)
        {
            transform.position+=new Vector3(0,speed*Time.deltaTime);
        }
    }
}

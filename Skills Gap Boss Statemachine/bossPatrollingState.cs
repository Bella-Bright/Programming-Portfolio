using System.Collections.Generic;
using UnityEngine;

public class bossPatrollingState : bossBaseState
{

    public List<Vector3> patrollPoints = new List<Vector3>();
    public Vector3 currentPoint;

    public Vector3 currentPos;
    public Rigidbody2D rb;

    public GameObject player;
    public float playerDistance;

    public float direction;

    public float patrollSpeed;

    public override void enterState(boss_Statemachine state) 
    {
        findPoints(state.gameObject.transform.position);
        currentPoint = patrollPoints[0];
        direction = 1;
        player = state.player;

        //direction = new Vector3(currentPoint.x - currentPos.x, direction.y, direction.z);
        patrollSpeed = 5f;

        rb = state.gameObject.GetComponent<Rigidbody2D>();
    }

    public override void updateState(boss_Statemachine state) 
    {
        currentPos = state.transform.position;
        //Debug.Log(direction);
        //Debug.Log(currentPoint.x);
        //Debug.Log(currentPos.x);

        rb.velocity = new Vector3(direction * patrollSpeed, rb.velocity.y);

        playerDistance = Vector3.Distance(currentPos, player.transform.position);

        if(playerDistance < 5) 
        {
            // Stops boss before changing state
            rb.velocity = new Vector3(0, 0, 0);

            // Switches to aggro state
            state.switchState(state.aggro);
        }

        if(direction == 1) 
        {
            if (currentPos.x >= currentPoint.x)
            {
                switchPoint();
            }
        }
        else
        {
            if (currentPos.x <= currentPoint.x)
            {
                switchPoint();
            }
        }
    }

    public override void OnTriggerEnter2D(boss_Statemachine state, Collider2D other) 
    {

    }

    public void findPoints(Vector3 pos) 
    {
        float value = 10;

        // finds position 20f to the right
        pos.x += value;
        patrollPoints.Add(pos);

        // finds position 20f to the left
        pos.x -= value * 2;
        patrollPoints.Add(pos);
    }

    public void switchPoint() 
    {
        if(currentPoint == patrollPoints[0]) 
        {
            currentPoint = patrollPoints[1];
            direction = -1;
        }
        else 
        {
            currentPoint = patrollPoints[0];
            direction = 1;
        }

        //direction = new Vector3(currentPoint.x - currentPos.x,direction.y, direction.z);
    }

}

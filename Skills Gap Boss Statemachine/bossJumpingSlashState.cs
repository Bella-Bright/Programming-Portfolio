using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class bossJumpingSlashState : bossBaseState
{

    public float dir;
    public float xDist;
    public bool isJumping;
    public bool isFalling;

    public float jumpSpeed = 5f;
    public float moveSpeed = 10f;
    public float maxHeight;

    public Rigidbody2D rb;

    public override void enterState(boss_Statemachine state)
    {

        // Grabs reference for stateMachine
        rb = state.GetComponent<Rigidbody2D>();

        // Sets bools to show the boss is jumping
        isFalling = false;
        isJumping = true;

        // finds max height by finding 4 above the bosses position
        maxHeight = state.transform.position.y + 4f;

        // checks if player is left or right from the boss
        if(state.player.transform.position.x > state.transform.position.x) 
        {
            dir = 1;
        }
        else 
        {
            dir = -1;
        }

        state.warning(1f);

        // sets current state as last state
        state.lastState = this;
    }

    public override void updateState(boss_Statemachine state)
    {
        // finds distance from player on x axis
        xDist = Mathf.Abs(state.player.transform.position.x - state.transform.position.x);

        // only executes if player is jumping and not falling
        if(isFalling != true && isJumping == true) 
        {
            // moves towards player on the move speed
            rb.velocity = new Vector3(dir * moveSpeed, rb.velocity.y);

            // if boss reaches the max heigh, activates slam
            if (state.transform.position.y >= maxHeight)
            {
                Slam();
                state.warning(5f);
                state.hazardColl.enabled = true;
            }

            // Keeps moving player up if below max height
            if (state.transform.position.y < maxHeight)
            {
                rb.velocity = new Vector3(rb.velocity.x, jumpSpeed);
            }
        }

        // finds direction on x axis by subtracting player position from bosses
        // if greater it is right, if less it is left.
        if (state.player.transform.position.x > state.transform.position.x)
        {
            dir = 1;
        }
        else
        {
            dir = -1;
        }

        // checks if player is falling
        if(isFalling == true) 
        {
            // if player hits ground whilst falling
            // start cooldown for attack and set falling to false
            if (state.grounded) 
            {
                state.cooldownStart(1.5f);
                isFalling = false;
                state.hazardColl.enabled = false;
            }
        }

        // Not sure if going to add
        //if (xDist < 3f && Mathf.Abs(maxHeight - state.transform.position.y) <= 2)
        //{
            //Slam();
        //}
    }

    public override void OnTriggerEnter2D(boss_Statemachine state, Collider2D other)
    {

    }

    public void Slam() 
    {
        Debug.Log("Start Slam");
        isFalling = true;
        isJumping = false;

        // resets x velocity
        // sets y velocity to - 15 to slam down quickly
        rb.velocity = new Vector3(0f, -15);
    }


}


using UnityEngine;

public class bossPursuingState : bossBaseState
{

    // Distance and Direction Variables
    public float distance;
    public float currentDistance;
    public float dir;

    // References from boss object
    public bossBaseState nextState;
    public boss_Statemachine statemachine;
    public Rigidbody2D rb;

    public override void enterState(boss_Statemachine state)
    {
        // Assigns references
        statemachine = state;
        rb = state.GetComponent<Rigidbody2D>();
    }

    public override void updateState(boss_Statemachine state)
    {
        // Finds direction towards player
        findDir();

        // Moves in the set direction
        rb.velocity  = new Vector3(dir * 8f, rb.velocity.y);

        // Finds the distance between the boss and the player
        currentDistance = Vector3.Distance(state.transform.position, state.player.transform.position);

        if (currentDistance <= distance) 
        {
            // Stops state from affecting player movement
            rb.velocity = new Vector3(0f, 0f, 0f);

            Debug.Log("Found Player");
            // Changes to new state
            state.switchState(nextState);
        }
    }

    public override void OnTriggerEnter2D(boss_Statemachine state, Collider2D other)
    {

    }

    public void setDist(float dist, bossBaseState state) 
    {
        distance = dist;
        nextState = state;
    }

    public void findDir() 
    {
        // Finds direction towards player
        if (statemachine.player.transform.position.x > statemachine.transform.position.x)
        {
            dir = 1;
        }
        else
        {
            dir = -1;
        }
    }

    // Has been moved to update function
    public void findDist() 
    {
        //currentDistance = Vector3.Distance(statemachine.player.transform.position, statemachine.transform.position);
    }
}


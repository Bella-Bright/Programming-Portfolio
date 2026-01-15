using UnityEngine;

public class bossSlashState : bossBaseState
{
    // References from boss
    public Collider2D slashColl;
    public boss_Statemachine stateMachine;

    // Direction / Distance 
    Vector3 direction;
    float xDir;
    public float playerDist;

    public Vector3 scale;

    public override void enterState(boss_Statemachine state)
    {
        playerDist = Vector3.Distance(state.transform.position, state.player.transform.position);
        
        // stops attack if player is too far away
        if(playerDist > 5) 
        {
            Debug.Log("Player too far away");
            state.pursue(5, this);
        }
        else 
        {
            // Ensures boss is facing player before attacking
            stateMachine = state;
            scale = state.gameObject.transform.localScale;
            getDirection(xDir);
            Debug.Log("X direction" + xDir);
            setDir(xDir);
            startSlash();
        }
        state.lastState = this;
    }

    public override void updateState(boss_Statemachine state)
    {

    }

    public override void OnTriggerEnter2D(boss_Statemachine state, Collider2D other)
    {

    }

    // Slash end was moved to the statemachine script
    public void slashEnd() 
    {
        //slashColl.enabled = false;
        //statemachine.switchState(statemachine.patrolling);
    }

    public void startSlash() 
    {
        // Activates hitboxes and starts slash animation
        slashColl = stateMachine.slashCollider;
        slashColl.enabled = true;
        stateMachine.slashAnim.SetTrigger("Heavy Slash");
    }

    public void getDirection(float dir) 
    {
        // Finds directions from the player
        direction = stateMachine.player.transform.position;
        direction -= stateMachine.transform.position;
        xDir = direction.x;
        Debug.Log("direction" + direction);
    }

    public void setDir(float dir) 
    {
        // Rotates boss to face the player depending on the direction found.

        if(dir <=0) 
        {
            stateMachine.transform.localScale = new Vector3(-2.445233f, scale.y, scale.z);
        }
        else 
        {
            stateMachine.transform.localScale = new Vector3(2.445233f, scale.y, scale.z);
        }
    }
}
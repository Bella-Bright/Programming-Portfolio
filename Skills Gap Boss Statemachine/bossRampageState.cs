using Unity.VisualScripting;
using UnityEngine;

public class bossRampageState : bossBaseState
{

    // Attack Related Variables
    public float attackNum = 6;
    public float cooldown;

    // Flip Variables
    public float flipValue;
    public bool flip;

    // References from boss object
    public Collider2D slashColl;
    public boss_Statemachine stateMachine;


    public override void enterState(boss_Statemachine state)
    {
        // Resets number of attacks and starts a small cooldown
        cooldown = 0.5f;
        attackNum = 6;
        
        // Assigns variables
        flipValue = state.transform.localScale.x;
        stateMachine = state;
        slashColl = state.slashCollider;
        
        flip = true;
        state.lastState = this;
    }

    public override void updateState(boss_Statemachine state)
    {
        // Ticks down cooldown
        cooldown -= Time.deltaTime;

        if (cooldown <= 0f)
        {
            // Starts slash when off cooldown
            startSlash();
        }
    }

    public override void OnTriggerEnter2D(boss_Statemachine state, Collider2D other)
    {

    }

    public void startSlash()
    {
        if (attackNum > 0)
        {
            flipBoss();

            // Enables slash hitbox and starts animation
            slashColl.enabled = true;
            stateMachine.slashAnim.SetTrigger("Light Slash");

            // Adds a small cooldown between slashes
            cooldown = 0.7f;
            Debug.Log(attackNum);
            attackNum--;
        }
        else
        {
            if(stateMachine.onCooldown != true) 
            {
                // Starts Cooldown if attacks are all completed
                stateMachine.cooldownStart(3f);
            }
        }

    }

    public void flipBoss()
    {
        // Flips bosses direction to opposite
        if (stateMachine.transform.localScale.x != flipValue)
        {
            stateMachine.transform.localScale = new Vector3(flipValue, stateMachine.transform.localScale.y, stateMachine.transform.localScale.z);
        }
        else
        {
            stateMachine.transform.localScale = new Vector3(-flipValue, stateMachine.transform.localScale.y, stateMachine.transform.localScale.z);
        }
    }
}



using UnityEngine;

public class bossAggroState : bossBaseState
{

    public float cooldown;
    public boss_Statemachine stateMachine;

    public override void enterState(boss_Statemachine state)
    {
        // Changes boss colour to black to indicate it has noticed the player.
        state.gameObject.GetComponent<SpriteRenderer>().color = Color.black;
        stateMachine = state;

        cooldown = 1;

        // Makes boss invulnerable whilst it has just started the fight.
        invulnerable();
    }

    public override void updateState(boss_Statemachine state)
    {
        // Waits for a cooldown before switching to combat state and starting battle.
        cooldown -= Time.deltaTime;

        if(cooldown <= 0 ) 
        {
            stateMachine.health.enabled = true;
            state.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
            state.switchState(state.combat);
        }
    }

    public override void OnTriggerEnter2D(boss_Statemachine state, Collider2D other)
    {

    }

    // Makes boss invulnerable and starts cooldown for switching state
    public void invulnerable() 
    {
        stateMachine.health.enabled = false;
        cooldown = 5;
    }
}


using UnityEngine;

public class bossCombatState : bossBaseState
{

    public attackRange[] attackRanges;
    public float maxRange;

    public enum phase1 
    {
        slash = 20,
        spinning_slash = 10,
        impale = 5,
        summon_lightning = 5
    }

    public float atkCounter;

    public override void enterState(boss_Statemachine state)
    {
        Debug.Log("Started Combat");

        //attackRanges = state.attackRanges;

        //maxRange = attackRanges[attackRanges.Length].upperRange;

        state.chooseAttack(1);

        //state.switchState(state.slash);
    }

    public override void updateState(boss_Statemachine state)
    {

    }

    public override void OnTriggerEnter2D(boss_Statemachine state, Collider2D other)
    {

    }
}


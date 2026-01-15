using UnityEngine;

[System.Serializable]
public abstract class bossBaseState
{

    public abstract void enterState(boss_Statemachine state);

    public abstract void updateState(boss_Statemachine state);

    public abstract void OnTriggerEnter2D(boss_Statemachine state, Collider2D other);

}

using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
//using UnityEngine.UIElements;
using UnityEngine.UI;

public class boss_Statemachine : MonoBehaviour
{

    // STATES HERE

    [Header ("States")]
    [SerializeField]
    public bossBaseState currentState;
    public List<bossBaseState> attackStates = new List<bossBaseState>();

    public bossPatrollingState patrolling = new bossPatrollingState();
    public bossAggroState aggro = new bossAggroState();
    public bossCombatState combat = new bossCombatState();
    public bossSlashState slash = new bossSlashState();
    public bossRampageState rampage = new bossRampageState();
    public bossPursuingState pursuing = new bossPursuingState();
    public bossJumpingSlashState jumpingSlash = new bossJumpingSlashState();

    // REFERENCES
    [Header ("References")]
    public GameObject player;
    public bossHealth health;
    public Animator slashAnim;
    public Collider2D slashCollider;
    public bossBaseState lastState;
    public GameObject summonLightning;
    public Collider2D hazardColl;

    // Variables
    [Header ("Variables")]
    public float cooldown;
    public bool onCooldown;
    public List<Attack> attacks = new List<Attack>();
    public List<Attack> phase2Attacks = new List<Attack>();
    public List<attackRange> attackRanges = new List<attackRange>();
    public float maxRange;
    public float xDist;

    // Groundcheck variables
    [Header ("GroundCheck Variables")]
    public GameObject groundCheck;
    public bool grounded;
    public LayerMask groundMask;
    RaycastHit2D hit;

    // Warning Variables
    [Header ("Warning Variables")] 
    public GameObject warningEffect;
    public Animator warnAnim;

    // Start is called before the first frame update
    void Start()
    {

        attackStates.Add(slash);

        setAttacks();

        currentState = patrolling;
        currentState.enterState(this);

        warning(2f);
    }

    // Update is called once per frame
    void Update()
    {

        grounded = Physics2D.Raycast(groundCheck.transform.position, -transform.up, 0.5f, groundMask);
        Debug.DrawRay(groundCheck.transform.position, -transform.up, Color.red, 0.5f);

        currentState.updateState(this);

        if(cooldown > 0 && onCooldown) 
        {
            cooldown -= Time.deltaTime;
        }
        else if(cooldown <= 0 && onCooldown)
        {
            onCooldown = false;
            cooldown = 0;

            switchState(combat);
        }

        xDist = Mathf.Abs(player.transform.position.x - transform.position.x);
    }

    public void switchState(bossBaseState state) 
    {
        // Enters the new state
        Debug.Log("Switched state to " + state);

        currentState = state;
        currentState.enterState(this);
    }

    public void slashEnd(bool attackEnd, float clDwn) 
    {
        // Is activated by animation events on the slash animation.

        // Ensures colliders are disables before starting a cooldown.
        slashCollider.enabled = false;

        if (attackEnd) 
        {
            cooldownStart(clDwn);
        }
    }

    // Handles cooldowns
    public void cooldownStart(float length) 
    {
        onCooldown = true;
        cooldown = length;  
    }

    public void setAttacks() 
    {
        maxRange = 0;

        foreach(Attack atk in attacks) 
        {
            attackRange range = atk.range;
            attackRanges.Add(range);
            maxRange += (range.upperRange - range.lowerRange);
            if(attackRanges.Count > 1) 
            {
                //Checks to make sure it doesn't increase the ranges if not needed
                if (attackRanges[attackRanges.Count() - 1].lowerRange != attackRanges[attackRanges.Count() - 2].upperRange) 
                {
                    // makes the upper range of the last range the lower range of the current one
                    attackRanges[attackRanges.Count() - 1].lowerRange = attackRanges[attackRanges.Count() - 2].upperRange;
                    attackRanges[attackRanges.Count() - 1].upperRange = maxRange;
                }
                //Debug.Log(attackRanges.Count - 2);
            }

            // Switch to the designated attack state
            switch(atk.type) 
            {
                case bossAttackType.Slash:
                    range.state = slash;
                    break;

                case bossAttackType.Rampage:
                    range.state = rampage;
                    break;

                case bossAttackType.jumpingSlash:
                    range.state = jumpingSlash;
                    break;
            }

            Debug.Log(maxRange);

        }

        maxRange = attackRanges[attackRanges.Count() - 1].upperRange;
    }

    public void chooseAttack(float f) 
    {
        // Chooses a random value below the max range, then selects the attack
        // that the value is in the range of.
        f = Random.Range(0, maxRange);
        Debug.Log(f);
        foreach(attackRange range in attackRanges) 
        {
            if (f >= range.lowerRange && f <= range.upperRange) 
            {
                //attackCooldown(1, range);
                if(range.state != lastState) 
                {
                    switchState(range.state);
                    break;
                }
                else 
                {
                    chooseAttack(f);
                    break;
                }
            }
        }
    }

    public void attackCooldown(float time, attackRange range) 
    {
        while(time > 0) 
        {
            time -= Time.deltaTime;
        }
        if(time <= 0) 
        {

        }
    }

    public void pursue(float dist, bossBaseState state) 
    {
        // takes the reference for distance and state
        
        // switches to pursuing state
        switchState(pursuing);

        // Sets the distance and next state of the pursuing state
        // to the assigned variables
        pursuing.setDist(dist, state);
    }

    public void warning(float warnSpeed) 
    {
        // Displays a short warning animation
        // Before slash attacks

        bool warn = true;
        warnAnim.speed = warnSpeed;
        warnAnim.SetTrigger("Warn");
        return;
    }

    public void phase2() 
    {
        // Phase 2 start refreshes health 
        // and starts lightning strikes

        summonLightning.SetActive(true);
        health.maxHealth *= 1.5f;
        health.health = health.maxHealth;
    }
}

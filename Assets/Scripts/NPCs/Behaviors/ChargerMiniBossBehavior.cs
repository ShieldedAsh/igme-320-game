using UnityEngine;

enum ChargerMiniBossState
{
    Spawn,
    Alive,
    Dead,
}

public class ChargerMiniBossBehavior : NPCBaseBehavior
{
    ChargerMiniBossState state;
    Vector2[] arenaMarkers;
    Vector2 currentTarget;


    protected override void Start()
    {
        base.Start();
        state = ChargerMiniBossState.Spawn;
        moveSettings.Add(new MoveSettings(0.0f, 8.5f, 0.75f, 0.0f, false, true, EaseType.EaseOut)); // Default/Charge Settings
        moveSettings.Add(new MoveSettings(0.0f, 25.0f, 1.0f, 0.0f, true, false, EaseType.EaseOut)); // Jump Settings
        moveSettings.Add(new MoveSettings(0.0f, 8.5f, 1.0f, 1.0f, false, false, EaseType.EaseOut)); // First Boost Settings
        moveSettings.Add(new MoveSettings(0.0f, 20.0f, 0.5f, 0.0f, false, false, EaseType.EaseOut)); // Second Boost Settings
        actions.Add(new Move(this.gameObject.transform, OverwriteActionCooldown, moveSettings[0]));
        arenaMarkers = new Vector2[3];
        arenaMarkers[0] = new Vector2(-7.75f, -2.2f);
        arenaMarkers[1] = new Vector2(7.75f, -2.2f);
        arenaMarkers[2] = new Vector2(0, -2.2f);
    }

    protected override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
        sr.color = new Color(1f, 0.7f, 0.7f, 1f);
    }

    protected override float Act()
    {
        // Pick Action
        switch (state)
        {
            case ChargerMiniBossState.Spawn:
                SpawnAct();
                break;
            case ChargerMiniBossState.Alive:
                AliveAct();
                break;
            case ChargerMiniBossState.Dead:
                DeadAct();
                break;
        }

        // Wait for...
        if (currentAction != null)
        {
            return currentAction.Duration;
        }
        return 1.0f;
    }

    private void SpawnAct()
    {
        currentAction = actions[0];
        currentAction.SetDelayTime(1.0f);
        currentHealth = maxHealth;
        phaseEvents = 5;
        currentPhaseEvent = 4;
        this.transform.position = arenaMarkers[1];
        state = ChargerMiniBossState.Alive;
    }

    private void AliveAct()
    {
        currentAction.SetActionDuration(99.0f);
        if (currentPhaseEvent == 0)
        {
            animator.SetTrigger("StartWalk");
        }
        if (currentPhaseEvent == 1)
        {
            animator.SetTrigger("StartWalk");
        }
        if (currentPhaseEvent == 2)
        {
            JumpUp();
        }
        if (currentPhaseEvent == 3)
        {
            animator.SetTrigger("StartBoost");
        }
        if (currentPhaseEvent == 4)
        {
            animator.SetTrigger("StartBoost");
        }
        if (currentHealth <= 0)
        {
            state = ChargerMiniBossState.Dead;
        }
    }

    private void DeadAct()
    {
        AddAugment(2);
        Destroy(this.gameObject);
    }

    public void PickCrouchAction()
    {
        if (currentPhaseEvent == 0 || currentPhaseEvent == 1)
        {
            Charge();
        }
        else if (currentPhaseEvent == 3 || currentPhaseEvent == 4)
        {
            Boost();
        }
    }

    private void Charge()
    {
        currentTarget = Vector2.zero;
        if (Mathf.Abs(arenaMarkers[0].x - this.gameObject.transform.position.x) > Mathf.Abs(arenaMarkers[1].x - this.gameObject.transform.position.x))
        {
            currentTarget = arenaMarkers[0];
        }
        else
        {
            currentTarget = arenaMarkers[1];
        }
        currentCoroutine = ConvertActionTo<Move>(currentAction).ChargeTo<Vector2>(currentTarget, new System.Tuple<Animator, string>(animator, "IsWalking"));
        TurnTowards(currentTarget);
        StartCoroutine(currentCoroutine);
    }

    private void Boost()
    {
        if (currentPhaseEvent == 3)
        {
            currentAction.SetDelayTime(1.0f);
            if (player != null)
            {
                currentCoroutine = ConvertActionTo<Move>(currentAction).ChargeTo<GameObject>(player, moveSettings[2], new System.Tuple<Animator, string>(animator, "IsBoosting"));
                TurnTowards(player.transform.position);
            }
            else
            {
                currentTarget = arenaMarkers[2];
                currentCoroutine = ConvertActionTo<Move>(currentAction).ChargeTo<Vector2>(currentTarget, moveSettings[2], new System.Tuple<Animator, string>(animator, "IsBoosting"));
                TurnTowards(currentTarget);
            }
        }
        else
        {
            if (Mathf.Abs(arenaMarkers[0].x - this.gameObject.transform.position.x) > Mathf.Abs(arenaMarkers[1].x - this.gameObject.transform.position.x))
            {
                currentTarget = arenaMarkers[1];
            }
            else
            {
                currentTarget = arenaMarkers[0];
            }
            currentCoroutine = ConvertActionTo<Move>(currentAction).ChargeTo<Vector2>(currentTarget, moveSettings[3], new System.Tuple<Animator, string>(animator, "IsBoosting"));
            TurnTowards(currentTarget);
        }
        StartCoroutine(currentCoroutine);
    }   

    private void JumpUp()
    {
        currentAction.SetDelayTime(0.5f);
        currentTarget = new Vector2(this.transform.position.x, 2);
        currentCoroutine = ConvertActionTo<Move>(currentAction).ChargeTo<Vector2>(currentTarget, moveSettings[1], new System.Tuple<Animator, string>(animator, "StartJump"));
        TurnTowards(currentTarget);
        StartCoroutine(currentCoroutine);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.purple;
        Gizmos.DrawWireSphere(this.transform.position, 0.5f);
        Gizmos.color = Color.yellow;
        if (actions != null && actions.Count > 0)
        {
            if (currentPhaseEvent == 3 && player != null)
            {
                Gizmos.DrawWireSphere(player.transform.position, 0.5f);
            }
            else
            {
                Gizmos.DrawWireSphere(currentTarget, 0.5f);
            } 
        }
    }
}

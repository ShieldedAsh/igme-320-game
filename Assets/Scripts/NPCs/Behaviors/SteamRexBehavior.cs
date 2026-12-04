using NUnit.Framework;
using System;
using UnityEngine;

enum SteamRexState
{
    Spawn,
    Phase1,
    Phase2,
    Phase3,
    Dead
}

public class SteamRexBehavior : NPCBaseBehavior
{
    [SerializeField]
    SteamRexState state;
    bool hasUsedMelee;
    Vector2[] arenaMarkers;
    Vector2 currentLocationTarget;
    Vector2 currentTarget;

    protected override void Start()
    {
        base.Start();
        moveSettings.Add(new MoveSettings(0.0f, 6.5f, 1.0f, 0.0f, false, true, EaseType.EaseOut)); // Phase 1 ChargeTo Settings
        moveSettings.Add(new MoveSettings(0.0f, 7.0f, 0.90f, 0.0f, false, true, EaseType.EaseOut)); // Phase 2 ChargeTo Settings
        moveSettings.Add(new MoveSettings(0.0f, 7.5f, 0.80f, 0.0f, false, true, EaseType.EaseOut)); // Phase 3 ChargeTo Settings
        moveSettings.Add(new MoveSettings(0.0f, 6.0f, 0.85f, 0.0f, false, false, EaseType.EaseOut)); // Phase 3 ChargeInto Settings
        moveSettings.Add(new MoveSettings(0.0f, 10.0f, 1.0f, 0.0f, true, false, EaseType.EaseOut)); // Jump Up Settings
        moveSettings.Add(new MoveSettings(0.0f, 15.0f, 0.75f, 0.0f, true, false, EaseType.EaseOut)); // Slam Settings
        moveSettings.Add(new MoveSettings(1.5f, 0.0f, 1.0f, 0.0f, false, false, EaseType.FunctionDefault)); // Leap Settings
        actions.Add(new Move(this.transform, OverwriteActionCooldown, moveSettings[0]));
        projectileSettings.Add(new ProjectileSettings(2.0f, 7.0f, 6.0f, transform.GetChild(0).gameObject)); // Phase 1 Fireball Settings
        projectileSettings.Add(new ProjectileSettings(1.25f, 6.75f, 6.0f, transform.GetChild(0).gameObject)); // Phase 2 Fireball Settings
        projectileSettings.Add(new ProjectileSettings(0.9f, 6.5f, 6.0f, transform.GetChild(0).gameObject)); // Phase 3 Fireball Settings
        projectileSettings.Add(new ProjectileSettings(2.5f, 9.0f, 6.0f)); // Shockwave Settings
        actions.Add(new FireProjectiles(projectilePrefabs[0], this.transform, OverwriteActionCooldown));

        arenaMarkers = new Vector2[6];
        arenaMarkers[0] = new Vector2(0.0f, -2.3f); // bottom middle
        arenaMarkers[1] = new Vector2(-8.75f, -2.3f); // bottom left
        arenaMarkers[2] = new Vector2(8.75f, -2.3f); // bottom right
        arenaMarkers[3] = new Vector2(0.0f, 3.0f); // top middle

        arenaMarkers[4] = new Vector2(-6.0f, 1.55f); // left platform
        arenaMarkers[5] = new Vector2(5.0f, 1.55f); // right platform
    }

    protected override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
        sr.color = new Color(1f, 0.7f, 0.7f, 1f);
    }

    //Going to need to time everything to make sure it looks correct
    protected override float Act()
    {
        // Pick Action
        Debug.Log("Acting");
        switch (state)
        {
            case SteamRexState.Spawn:
                SpawnAct();
                break;
            case SteamRexState.Phase1:
                Phase1Act();
                break;
            case SteamRexState.Phase2:
                Phase2Act();
                break;
            case SteamRexState.Phase3:
                Phase3Act();
                break;
            case SteamRexState.Dead:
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
        Debug.Log("Spawning In");
        currentAction = actions[0];
        currentAction.SetDelayTime(1.0f);
        currentHealth = maxHealth;
        phaseEvents = 5;
        currentPhaseEvent = 4;
        this.transform.position = arenaMarkers[2];
        state = SteamRexState.Phase1;
    }

    private void Phase1Act()
    {
        currentAction.SetActionDuration(99.0f);
        switch (currentPhaseEvent)
        {
            case 0: // Charge 1
                animator.SetTrigger("StartWalkPhase1");
                break;
            case 1: // Charge 2
                animator.SetTrigger("StartWalkPhase1");
                break;
            case 2: // Fire
                animator.SetTrigger("StartFirePhase1");
                break;
            case 3: // MoveTo middle
                animator.SetTrigger("StartWalkPhase1");
                break;
            /*
            case 4: // JumpUp
                animator.SetTrigger("StartJumpPhase1");
                break;
            case 5: // Slam
                Slam();
                break;
            case 6: // Shockwave
                Shockwave();
                currentAction.SetActionDuration(1.0f);
                break;
            */
            case 4: // MoveTo Side
                animator.SetTrigger("StartWalkPhase1");
                break;
        }
        if (currentHealth <= maxHealth * 0.60)
        {
            state = SteamRexState.Phase2;
            //Charge to side
            phaseEvents = 8;
            currentPhaseEvent = 7;
            StopAllCoroutines();
            currentAction.SetActionDuration(0.25f);
        }
    }
    private void Phase2Act()
    {
        currentAction.SetActionDuration(99.0f);
        switch (currentPhaseEvent)
        {
            case 0: // Charge 1
                animator.SetTrigger("StartWalkPhase2");
                break;
            case 1: // Charge 2
                animator.SetTrigger("StartWalkPhase2");
                break;
            case 2: // JumpTo Platform
                animator.SetTrigger("StartJumpPhase2");
                break;
            case 3: // Fire
                animator.SetTrigger("StartFirePhase2");
                break;
            case 4: // JumpTo Middle
                animator.SetTrigger("StartJumpPhase2");
                break;
            case 5: // Slam
                Slam();
                break;
            case 6: // Shockwave
                Shockwave();
                currentAction.SetActionDuration(1.0f);
                break;
            case 7: // MoveTo Side
                animator.SetTrigger("StartWalkPhase2");
                break;
        }
        if (currentHealth <= maxHealth * 0.25)
        {
            state = SteamRexState.Phase3;
            //Charge to side
            phaseEvents = 9;
            currentPhaseEvent = 8;
            StopAllCoroutines();
            currentAction.SetActionDuration(0.25f);
        }
    }
    private void Phase3Act()
    {
        currentAction.SetActionDuration(99.0f);
        switch (currentPhaseEvent)
        {
            case 0: // Charge 1
                animator.SetTrigger("StartWalkPhase3");
                break;
            case 1: // Charge 2
                animator.SetTrigger("StartWalkPhase3");
                break;
            case 2: // JumpTo Platform
                animator.SetTrigger("StartJumpPhase3");
                break;
            case 3: // Fire
                animator.SetTrigger("StartFirePhase3");
                break;
            case 4: // ChargeTo Player
                animator.SetTrigger("StartWalkPhase3");
                break;
            case 5: // JumpTo Center
                animator.SetTrigger("StartJumpPhase3");
                break;
            case 6: // Slam
                Slam();
                break;
            case 7: // Shockwave
                Shockwave();
                currentAction.SetActionDuration(1.0f);
                break;
            case 8: // MoveTo Side
                animator.SetTrigger("StartWalkPhase3");
                break;
        }
        if (currentHealth <= 0.0f)
        {
            state = SteamRexState.Dead;
        }
    }

    private void DeadAct()
    {
        AddAugment(3);
        Destroy(this.gameObject);
    }

    public void ChooseCharge()
    {
        if (state == SteamRexState.Phase3 && currentPhaseEvent == 4)
        {
            ChargeInto();
        }
        else
        {
            ChargeTo();
        }
    }

    public void ChooseCrouch()
    {
        if (state == SteamRexState.Phase1)
        {
            JumpUp();
        }
        else
        {
            JumpTo();
        }

    }

    private void ChargeTo()
    {
        currentAction = actions[0];
        currentAction.SetDelayTime(1.25f);
        currentTarget = Vector2.zero;
        if (state == SteamRexState.Phase1 && currentPhaseEvent == 3)
        {
            currentTarget = arenaMarkers[0];
            Debug.Log("ChargeTo Bottom Center");
        }
        else if (state == SteamRexState.Phase2 && currentPhaseEvent == 4)
        {
            currentTarget = arenaMarkers[0];
            Debug.Log("ChargeTo Bottom Center");
        }
        else if (currentPhaseEvent == phaseEvents - 1)
        {
            if (player != null)
            {
                if (Mathf.Abs(arenaMarkers[1].x - player.transform.position.x) > Mathf.Abs(arenaMarkers[2].x - player.transform.position.x))
                {
                    currentTarget = arenaMarkers[1];
                    Debug.Log("ChargeTo Left");
                }
                else
                {
                    currentTarget = arenaMarkers[2];
                    Debug.Log("ChargeTo Right");
                }
            }
            else
            {
                currentTarget = arenaMarkers[UnityEngine.Random.Range(1, 2 + 1)];
            }
                
        }
        else
        {
            if (Mathf.Abs(arenaMarkers[1].x - this.gameObject.transform.position.x) > Mathf.Abs(arenaMarkers[2].x - this.gameObject.transform.position.x))
            {
                currentTarget = arenaMarkers[1];
                Debug.Log("ChargeTo Left");
            }
            else
            {
                currentTarget = arenaMarkers[2];
                Debug.Log("ChargeTo Right");
            }
        }
        MoveSettings setting = moveSettings[0];
        string animationVariable = "IsWalkingPhase1";
        switch (state)
        {
            case SteamRexState.Phase1:
                setting = moveSettings[0];
                animationVariable = "IsWalkingPhase1";
                break;
            case SteamRexState.Phase2:
                setting = moveSettings[1];
                animationVariable = "IsWalkingPhase2";
                break;
            case SteamRexState.Phase3:
                setting = moveSettings[2];
                animationVariable = "IsWalkingPhase3";
                break;

        }
        currentCoroutine = ConvertActionTo<Move>(currentAction).ChargeTo<Vector2>(currentTarget, setting, new System.Tuple<Animator, string>(animator, animationVariable));
        TurnTowards(currentTarget);
        StartCoroutine(currentCoroutine);
    }

    public void Fire()
    {
        currentAction = actions[1];
        currentAction.SetDelayTime(1.0f);
        ConvertActionTo<FireProjectiles>(currentAction).SetProjectile(projectilePrefabs[0]);
        if (state == SteamRexState.Phase1)
        {
            Debug.Log("Fire 1");
            if (player != null)
            {
                TurnTowards(player.transform.position);
                projectiles.Add(ConvertActionTo<FireProjectiles>(currentAction).EmitProjectile(projectileSettings[0], AngleMath.GetVectorDirection(player.transform.position - projectileSettings[0].LocationObject.transform.position)));
            }
            else
            {
                TurnTowards(Vector2.zero);
                projectiles.Add(ConvertActionTo<FireProjectiles>(currentAction).EmitProjectile(projectileSettings[0], AngleMath.GetVectorDirection((Vector3)Vector2.zero - projectileSettings[0].LocationObject.transform.position)));
            }
        }
        else if (state == SteamRexState.Phase2)
        {
            Debug.Log("Fire 5");
            if (player != null)
            {
                TurnTowards(player.transform.position);
                projectiles.AddRange(ConvertActionTo<FireProjectiles>(currentAction).EmitArc(90, projectileSettings[1], AngleMath.GetVectorDirection(player.transform.position - projectileSettings[1].LocationObject.transform.position), 5));
            }
            else
            {
                TurnTowards(Vector2.zero);
                projectiles.AddRange(ConvertActionTo<FireProjectiles>(currentAction).EmitArc(90, projectileSettings[1], AngleMath.GetVectorDirection((Vector3)Vector2.zero - projectileSettings[1].LocationObject.transform.position), 5));
            }
        }
        else if (state == SteamRexState.Phase3)
        {
            Debug.Log("Fire 9");
            if (player != null)
            {
                TurnTowards(player.transform.position);
                projectiles.AddRange(ConvertActionTo<FireProjectiles>(currentAction).EmitArc(120, projectileSettings[2], AngleMath.GetVectorDirection(player.transform.position - projectileSettings[2].LocationObject.transform.position), 9));
            }
            else
            {
                TurnTowards(Vector2.zero);
                projectiles.AddRange(ConvertActionTo<FireProjectiles>(currentAction).EmitArc(120, projectileSettings[2], AngleMath.GetVectorDirection((Vector3)Vector2.zero - projectileSettings[2].LocationObject.transform.position), 9));
            }
        }
    }

    private void JumpUp()
    {
        Debug.Log("JumpUp");
        currentAction = actions[0];
        currentAction.SetDelayTime(1.0f);
        currentTarget = new Vector2(this.transform.position.x, 3);
        currentCoroutine = ConvertActionTo<Move>(currentAction).ChargeTo<Vector2>(currentTarget, moveSettings[4], new System.Tuple<Animator, string>(animator, "IsJumpingPhase1"));
        TurnTowards(currentTarget);
        StartCoroutine(currentCoroutine);
    }

    private void JumpTo()
    {
        currentAction = actions[0];
        currentAction.SetDelayTime(1.0f);
        if (state == SteamRexState.Phase2)
        {
            if (currentPhaseEvent == 2)
            {
                if (Mathf.Abs(arenaMarkers[4].x - this.gameObject.transform.position.x) > Mathf.Abs(arenaMarkers[5].x - this.gameObject.transform.position.x))
                {
                    currentTarget = arenaMarkers[4];
                    Debug.Log("JumpTo Left Platform");
                }
                else
                {
                    currentTarget = arenaMarkers[5];
                    Debug.Log("JumpTo Right Platform");
                }
            }
            else if (currentPhaseEvent == 4)
            {
                currentTarget = arenaMarkers[3];
                Debug.Log("JumpTo Top Center");
            }
        }
        else if (state == SteamRexState.Phase3)
        {
            if (currentPhaseEvent == 2)
            {
                if (Mathf.Abs(arenaMarkers[4].x - this.gameObject.transform.position.x) > Mathf.Abs(arenaMarkers[5].x - this.gameObject.transform.position.x))
                {
                    currentTarget = arenaMarkers[4];
                    Debug.Log("JumpTo Left Platform");
                }
                else
                {
                    currentTarget = arenaMarkers[5];
                    Debug.Log("JumpTo Right Platform");
                }
            }
            else if (currentPhaseEvent == 5)
            {
                currentTarget = arenaMarkers[3];
                Debug.Log("JumpTo Top Center");
            }
        }
        string animationVariable = "IsJumpingPhase2";
        if (state == SteamRexState.Phase3)
        {
            animationVariable = "IsJumpingPhase3";
        }
        currentCoroutine = ConvertActionTo<Move>(currentAction).JumpTo<Vector2>(currentTarget, moveSettings[6], new System.Tuple<Animator, string>(animator, animationVariable));
        TurnTowards(currentTarget);
        StartCoroutine(currentCoroutine);
    }

    private void Slam()
    {
        Debug.Log("Slam");
        currentAction = actions[0];
        currentAction.SetDelayTime(0.1f);
        currentCoroutine = ConvertActionTo<Move>(currentAction).MoveTo<Vector2>(arenaMarkers[0], moveSettings[5]);
        TurnTowards(arenaMarkers[0]);
        StartCoroutine(currentCoroutine);
    }

    private void Shockwave()
    {
        Debug.Log("Shockwave");
        currentAction = actions[1];
        currentAction.SetDelayTime(1.0f);
        ConvertActionTo<FireProjectiles>(currentAction).SetProjectile(projectilePrefabs[1]);
        ConvertActionTo<FireProjectiles>(currentAction).EmitCircle(projectileSettings[3], 0, 2);
    }

    private void ChargeInto()
    {
        
        currentAction = actions[0];
        currentAction.SetDelayTime(1.0f);
        if (player != null)
        {
            currentCoroutine = ConvertActionTo<Move>(currentAction).ChargeTo<GameObject>(player, moveSettings[3], new System.Tuple<Animator, string>(animator, "IsWalkingPhase3"));
            TurnTowards(player.transform.position);
            Debug.Log("ChargeInto Center");
        }
        else
        {
            currentTarget = arenaMarkers[0];
            currentCoroutine = ConvertActionTo<Move>(currentAction).ChargeTo<Vector2>(currentTarget, moveSettings[3], new System.Tuple<Animator, string>(animator, "IsWalkingPhase3"));
            TurnTowards(currentTarget);
            Debug.Log("ChargeInto Player");
        }
        StartCoroutine(currentCoroutine);
    }
}

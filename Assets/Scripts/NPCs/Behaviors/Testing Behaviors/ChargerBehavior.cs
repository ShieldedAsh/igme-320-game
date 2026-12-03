using System;
using UnityEngine;

public class ChargerBehavior : NPCBaseBehavior
{
    [SerializeField]
    GameObject target;

    protected override void Start()
    {
        base.Start();
        actions.Add(new Move(this.transform, OverwriteActionCooldown));
        actions[0].SetDelayTime(0.0f);
        currentAction = actions[0];
    }

    protected override float Act()
    {
        try
        {
            StartCoroutine(ConvertActionTo<Move>(currentAction).ChargeTo<GameObject>(target));
        }
        catch (TypeAccessException e)
        {
            Debug.Log(e);
        }
        return currentAction.Duration;
    }
}

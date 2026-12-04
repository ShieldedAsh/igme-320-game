using System;
using System.Collections;
using UnityEngine;

public enum EaseType {
    None,
    EaseOut,
    EaseIn,
    SmoothStep,
    SmootherStep,
    FunctionDefault
}

public class Move : NPCBaseAction
{
    #region Setup and Construction

    MoveSettings defaultSettings;

    public string CurrentSettings
    {
        get
        {
            return CurrentSettings.ToString();
        }
    }

    public Move(Transform _parent, Action<float> _incrementAndDelayFunction, float _actionDuration = 1.0f) : base(_parent, _incrementAndDelayFunction, _actionDuration) { defaultSettings = new MoveSettings(1.0f, 1.0f, 1.0f); }
    public Move(Transform _parent, Action<float> _incrementAndDelayFunction, MoveSettings _settings, float _actionDuration = 1.0f) : base(_parent, _incrementAndDelayFunction, _actionDuration) { defaultSettings = _settings; }

    public void SetSettings(MoveSettings _settings)
    {
        defaultSettings = _settings;
    }

    #endregion


    #region Helper Functions

    /// <summary>
    /// Adds the specified easing into movement
    /// </summary>
    /// <param name="_t">The base iteration value</param>
    /// <param name="_easeType">The type of easing to use</param>
    /// <returns>The new iteration value</returns>
    private float AddEase(float _t, EaseType _default, EaseType _easeType)
    {
        EaseType ease = _default;
        if (_easeType != EaseType.FunctionDefault)
        {
            ease = _easeType;
        }
        switch (ease)
        {
            case EaseType.None:
                break;
            case EaseType.EaseOut:
                _t = Mathf.Sin(_t * Mathf.PI * 0.5f);
                break;
            case EaseType.EaseIn:
                _t = 1.0f - Mathf.Cos(_t * Mathf.PI * 0.5f);
                break;
            case EaseType.SmoothStep:
                _t = _t * _t * _t;
                break;
            case EaseType.SmootherStep:
                _t = _t * _t * _t * (_t * (6.0f * _t - 15.0f) + 10.0f);
                break;
            default:
                break;
        }
        return _t;
    }

    /// <summary>
    /// Verifies that _destination is an expected type to get a location from
    /// </summary>
    /// <typeparam name="T">The type of destination to check</typeparam>
    /// <param name="_location">The destination to check</param>
    /// <returns>A point in 2D space</returns>
    private Vector2 GetDestination<T>(T _location, MoveSettings _settings)
    {
        Vector2 endDestination = parent.position;
        Vector2 convertedLocation = parent.position;
        if (typeof(GameObject).IsAssignableFrom(typeof(T)))
        {
            GameObject _target = (GameObject)Convert.ChangeType(_location, typeof(T));
            convertedLocation = _target.transform.position;
        }
        else if (typeof(Transform).IsAssignableFrom(typeof(T)))
        {
            Transform _target = (Transform)Convert.ChangeType(_location, typeof(T));
            convertedLocation = _target.position;
        }
        else if (typeof(Vector2).IsAssignableFrom(typeof(T)))
        {
            convertedLocation = (Vector2)Convert.ChangeType(_location, typeof(T));
        }
        else if (typeof(Vector3).IsAssignableFrom(typeof(T))) 
        {
            convertedLocation = (Vector2)((Vector3)Convert.ChangeType(_location, typeof(T)));
        }
        endDestination = convertedLocation;

        if (_settings.lockX)
        {
            endDestination.x = parent.position.x;
        }
        if (_settings.lockY)
        {
            endDestination.y = parent.position.y;
        }
        if (endDestination != (Vector2)parent.position)
        {
            endDestination += AngleMath.GetOvershoot(convertedLocation, endDestination, _settings.overshootDistance);
        }
        return endDestination;
    }

    /// <summary>
    /// Triggers a given animation variable
    /// </summary>
    /// <param name="animator">The animator being used</param>
    /// <param name="variableName">The name of the variable to trigger</param>
    /// <param name="value">The value to use, trigger variables won't be called on false</param>
    private void TriggerAnimationVariable(Tuple<Animator, string> _params, bool value = true)
    {
        // Check if animation variable is a Bool or Trigger
        if (_params?.Item1 != null && _params?.Item2 != null)
        {
            if (_params.Item2.Substring(0, 2) == "Is")
            {
                _params.Item1.SetBool(_params.Item2, value);
            }
            else
            {
                if (value)
                {
                    _params.Item1.SetTrigger(_params.Item2);
                }
            }
        }
    }

    #endregion

    #region MoveTo() - (Linear Movement)

    /// <summary>
    /// Moves the NPC to a destination over time. Uses saved settings
    /// </summary>
    /// <typeparam name="T">The type used for the destination</typeparam>
    /// <param name="_location">The place to move to</param>
    /// <returns>An IEnumerator to run in StartCoroutine()</returns>
    public IEnumerator MoveTo<T>(T _location, Tuple<Animator, string> _animations = null)
    {
        return MoveTo<T>(_location, defaultSettings, _animations);
    }

    /// <summary>
    /// Moves the NPC to a destination over time
    /// </summary>
    /// <typeparam name="T">The type used for the destination</typeparam>
    /// <param name="_location">The place to move to</param>
    /// <param name="_settings">The settings to use</param>
    /// <returns>An IEnumerator to run in StartCoroutine()</returns>
    public IEnumerator MoveTo<T>(T _location, MoveSettings _settings, Tuple<Animator, string> _animations = null) 
    {
        //Setup
        Vector2 startPos = parent.position;
        float elapsedTime = 0;
        float moveTime = _settings.moveTime;

        if (_settings.speed != 0)
        {
            moveTime = ((Vector3)GetDestination<T>(_location, _settings) - parent.position).magnitude / Mathf.Abs(_settings.speed);
        }

        SetActionDuration(moveTime);

        //Start Animations
        TriggerAnimationVariable(_animations, true);
        
        // Main Coroutine Loop
        while (elapsedTime < moveTime)
        {
            //Updates the current time and adds an easing effect
            float t = (elapsedTime / moveTime);

            t = AddEase(t, EaseType.None, _settings.easeType);

            //Updates location and time
            parent.position = Vector2.Lerp(startPos, GetDestination<T>(_location, _settings), t);
            elapsedTime += Time.deltaTime;

            yield return null;
        }

        // Makes sure that the end destination is reached
        parent.position = GetDestination<T>(_location, _settings);
        
        //Adds a pause to the end of an action
        delayFunction(delayTime);

        //Stops animations if they are boolean types
        TriggerAnimationVariable(_animations, false);

        Debug.Log("Finished Moving");

        yield return null;
    }

    #endregion

    #region ChargeTo() - (Delayed Linear Movement)

    /// <summary>
    /// Moves the NPC to a destination over time after _waitTime seconds. Uses saved settings
    /// </summary>
    /// <typeparam name="T">The type used for the destination</typeparam>
    /// <param name="_location">The place to move to</param>
    /// <returns>An IEnumerator to run in StartCoroutine()</returns>
    public IEnumerator ChargeTo<T>(T _location, Tuple<Animator, string> _animations = null)
    {
        return ChargeTo<T>(_location, defaultSettings, _animations);
    }

    /// <summary>
    /// Moves the NPC to a destination over time after _waitTime seconds
    /// </summary>
    /// <typeparam name="T">The type used for the destination</typeparam>
    /// <param name="_location">The place to move to</param>
    /// <param name="_settings">The settings to use</param>
    /// <returns>An IEnumerator to run in StartCoroutine()</returns>
    public IEnumerator ChargeTo<T>(T _location, MoveSettings _settings, Tuple<Animator, string> _animations = null)
    {
        float waitTime = Mathf.Max(_settings.waitTime, 0);
        float chargeTime = Mathf.Max(_settings.moveTime, 0);
        if (_settings.speed != 0)
        {
            chargeTime = ((Vector3)GetDestination<T>(_location, _settings) - parent.position).magnitude / Mathf.Abs(_settings.speed);
        }

        SetActionDuration(Math.Max(waitTime + chargeTime + 0.1f, 0.0f));
        Debug.Log(Math.Max(waitTime + chargeTime + 0.1f, 0.0f));

        if (waitTime > 0)
        {
            Debug.Log("Waiting for " + waitTime + " seconds");
            yield return new WaitForSeconds(waitTime);
            Debug.Log("Finished waiting");
        }

        if (chargeTime > 0)
        {
            yield return MoveTo<Vector2>(GetDestination<T>(_location, _settings), _settings, _animations);
        }
        else
        {
            parent.position = GetDestination<T>(_location, _settings);
            delayFunction(delayTime);
            yield return null;
        }
    }

    #endregion

    #region JumpTo() - (Non-Linear Movement)

    /// <summary>
    /// Moves to the destination in an arc over time. Uses saved settings
    /// </summary>
    /// <typeparam name="T">The type used for the destination</typeparam>
    /// <param name="_location">The place to move to</param>
    /// <returns>An IEnumerator to run in StartCoroutine()</returns>
    public IEnumerator JumpTo<T>(T _location, Tuple<Animator, string> _animations = null)
    {
        return JumpTo<T>(_location, defaultSettings, _animations);
    }

    /// <summary>
    /// Moves to the destination in an arc over time
    /// </summary>
    /// <typeparam name="T">The type used for the destination</typeparam>
    /// <param name="_location">The place to move to</param>
    /// <param name="_settings">The settings to use</param>
    /// <returns>An IEnumerator to run in StartCoroutine()</returns>
    public IEnumerator JumpTo<T>(T _location, MoveSettings _settings, Tuple<Animator, string> _animations = null)
    {
        Vector2 start = parent.transform.position;
        Vector2 target = GetDestination<T>(_location, _settings);
        float xDist = target.x - start.x;
        if (Mathf.Abs(xDist) <= 0.05f)
        {
            yield return null;
        }
        else
        {
            //Not actual height, will see if I can make that work
            float height = 1;

            // look into always starting at 0,0 and having end be relative to start, then transforming to original positions
            float midY = Mathf.Max(start.y, target.y) + height;
            float a = (2.0f * (start.y + target.y - (2.0f * midY))) / (xDist * xDist);
            float b = -1.0f * (((start.x * (start.y + (3.0f * target.y))) + (target.x * (target.y + (3.0f * start.y))) - ((4.0f * midY) * (target.x + start.x))) / (xDist * xDist));
            float c = start.y - ((start.x * (start.x * (start.y - target.y) - (target.x * ((3.0f * start.y) + target.y - (4.0f * midY))))) / (xDist * xDist));

            float elapsedTime = 0;

            SetActionDuration(Math.Max(_settings.moveTime, 0));

            TriggerAnimationVariable(_animations, true);

            while (elapsedTime < _settings.moveTime)
            {
                float t = (elapsedTime / _settings.moveTime);
                if (start.y <= target.y)
                {
                    t = AddEase(t, EaseType.SmootherStep, _settings.easeType);
                }
                else if (start.y > target.y)
                {
                    t = AddEase(t, EaseType.SmoothStep, _settings.easeType);
                }
                float x = (t * (target.x - start.x)) + start.x;

                // y = ax^2 + bx + c
                float y = (a * (x * x)) + (b * x) + c;
                parent.position = new Vector2(x, y);
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            parent.position = target;
            delayFunction(delayTime);
            TriggerAnimationVariable(_animations, false);
            yield return null;
        }
    }

    /// <summary>
    /// Moves in an arc toward the location. The end position will be the first location it will land on the ground. Otherwise, it will land at _location
    /// </summary>
    /// <typeparam name="T">The type used for the destination</typeparam>
    /// <param name="_location">The place to move towards</param>
    /// <returns>An IEnumerator to run in StartCoroutine()</returns>
    public IEnumerator JumpToSafe<T>(T _location, Tuple<Animator, string> _animations = null)
    {
        return JumpToSafe<T>(_location, defaultSettings, _animations);
    }

    //I might make an even safer version that check all positions from start but that will take more work so I won't do that right now
    //Also I should make it so i don't repeat all this code (I dont feel like it)
    /// <summary>
    /// Moves in an arc toward the location. The end position will be the first location it will land on the ground. Otherwise, it will land at _location
    /// </summary>
    /// <typeparam name="T">The type used for the destination</typeparam>
    /// <param name="_location">The place to move towards</param>
    /// <param name="_settings">The settings to use</param>
    /// <returns>An IEnumerator to run in StartCoroutine()</returns>
    public IEnumerator JumpToSafe<T>(T _location, MoveSettings _settings, Tuple<Animator, string> _animations = null)
    {
        Vector2 start = parent.transform.position;
        Vector2 target = GetDestination<T>(_location, _settings);
        float xDist = target.x - start.x;
        if (Mathf.Abs(xDist) <= 0.05f)
        {
            yield return null;
        }
        else
        {
            //Not actual height, will see if I can make that work
            float height = 1;

            // look into always starting at 0,0 and having end be relative to start, then transforming to original positions
            float midY = Mathf.Max(start.y, target.y) + height;
            float a = (2.0f * (start.y + target.y - (2.0f * midY))) / (xDist * xDist);
            float b = -1.0f * (((start.x * (start.y + (3.0f * target.y))) + (target.x * (target.y + (3.0f * start.y))) - ((4.0f * midY) * (target.x + start.x))) / (xDist * xDist));
            float c = start.y - ((start.x * (start.x * (start.y - target.y) - (target.x * ((3.0f * start.y) + target.y - (4.0f * midY))))) / (xDist * xDist));

            //Checks to see if the NPC would land on the ground when landing. If it isn't able to find a spot, it will stop at the original position
            bool foundLandingPosition = false;
            float checkingX = target.x;
            while (!foundLandingPosition)
            {
                Vector2 checking = new Vector2(checkingX, (a * (checkingX * checkingX)) + (b * checkingX) + c);
                RaycastHit2D hit = Physics2D.Raycast(checking, Vector2.down, Mathf.Infinity, LayerMask.GetMask("Ground"));
                if (hit)
                {
                    //has to be touching the ground
                    float dist = hit.distance - (parent.GetComponent<SpriteRenderer>().bounds.size.y / 2);
                    if (dist <= 0)
                    {
                        target = new Vector2(checking.x, checking.y + dist);
                        foundLandingPosition = true;
                    }
                    checkingX += Time.deltaTime;
                }
                else
                {
                    //if nothing is hit then the NPC has left the arena, it should just return the original position.
                    foundLandingPosition = true;
                }
            }
            float endX = target.x;

            float elapsedTime = 0;
            SetActionDuration(Math.Max(_settings.moveTime, 0));

            TriggerAnimationVariable(_animations, true);

            while (elapsedTime < _settings.moveTime)
            {
                float t = (elapsedTime / _settings.moveTime);
                if (start.y <= target.y)
                {
                    t = AddEase(t, EaseType.SmootherStep, _settings.easeType);
                }
                else if (start.y > target.y)
                {
                    t = AddEase(t, EaseType.SmoothStep, _settings.easeType);
                }
                float x = (t * (target.x - start.x)) + start.x;

                // y = ax^2 + bx + c
                float y = (a * (x * x)) + (b * x) + c;
                parent.position = new Vector2(x, y);
                elapsedTime += Time.deltaTime;

                yield return null;
            }
            parent.position = target;
            delayFunction(delayTime);
            TriggerAnimationVariable(_animations, false);
            yield return null;
        }
    }

    #endregion
}
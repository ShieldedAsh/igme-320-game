using System;

public struct MoveSettings
{
    public float moveTime;
    public float speed;
    public float waitTime;
    public float overshootDistance;
    public bool lockX;
    public bool lockY;
    public EaseType easeType;
    public Tuple<bool,bool> Locking { get { return new Tuple<bool, bool>(lockX, lockY); }}

    public MoveSettings (float _moveTime, float _speed, float _waitTime, float _overshootDistance = 0.0f, bool _lockX = false, bool _lockY = false, EaseType _easeType = EaseType.FunctionDefault)
    {
        moveTime = _moveTime;
        speed = _speed;
        waitTime = _waitTime;
        overshootDistance = _overshootDistance;
        lockX = _lockX;
        lockY = _lockY;
        easeType = _easeType;
    }

    public void Lock(Tuple<bool, bool> _value)
    {
        lockX = _value.Item1;
        lockY = _value.Item2;
    }

    public override string ToString()
    {
        return $"Move Time: {moveTime}\n" +
                $"Speed: {speed}\n" +
                $"Wait Time: {waitTime}\n" +
                $"Overshoot Distance: {overshootDistance}\n" +
                $"Locking (X,Y): {Locking}\n" +
                $"Ease Type: {easeType}";
    }
}

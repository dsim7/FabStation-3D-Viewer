using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct SnapResult
{
    public Vector3 Position;
    public SnapType Type;

    public SnapResult(Vector3 position, SnapType type)
    {
        Position = position;
        Type = type;
    }
}

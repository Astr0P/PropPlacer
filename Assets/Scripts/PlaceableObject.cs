using System;
using UnityEngine;

public class PlaceableObject : MonoBehaviour
{
    public static implicit operator GameObject(PlaceableObject v)
    {
        throw new NotImplementedException();
    }
}

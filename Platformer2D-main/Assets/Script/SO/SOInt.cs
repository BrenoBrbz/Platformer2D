using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/SO Int")]
public class SOInt : ScriptableObject
{
    public int value;
    public event Action<int> OnChanged;

    public void Set(int newValue)
    {
        value = newValue;
        OnChanged?.Invoke(value);
    }

    public void Add(int amount) => Set(value + amount);
}
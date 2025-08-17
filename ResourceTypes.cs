using System;
using UnityEngine;

[Flags]
public enum ResourceType
{
    None = 0,
    Farm = 1,
    Mine = 2,
    Forest = 4,
    // You can add more resource types here.
    // Ensure each new type is a power of 2 (8, 16, 32, etc.)
}

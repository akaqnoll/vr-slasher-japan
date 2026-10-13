using System;

[Flags]
public enum MovementSurface
{
    None    = 0,
    Floor   = 1 << 0,
    Wall    = 1 << 1,
    Ceiling = 1 << 2  
}
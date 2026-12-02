using System;

[Flags]
public enum HitboxSlot
{
    None = 0,
    LeftHand = 1 << 0,
    RightHand = 1 << 1,
    LeftFoot = 1 << 2,
    RightFoot = 1 << 3,
    Weapon = 1 << 4,
    Body = 1 << 5
}
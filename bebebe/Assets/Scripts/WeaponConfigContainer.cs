using System;
using System.Collections.Generic;

[Serializable]
public class WeaponConfigContainer
{
    public List<WeaponConfg> Weapons { get; private set; }

    public WeaponConfigContainer(List<WeaponConfg> weapons)
    {
        Weapons = weapons;
    }
}
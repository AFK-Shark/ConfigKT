using System;
using UnityEngine;

[Serializable]
public class WeaponConfg
{
    public string Id { get; private set; }
    public int Damage { get; private set; }
    public float Cooldown { get; private set; }

    public WeaponConfg(string id, int damage, float cooldown)
    {
        Id = id;
        Damage = damage;
        Cooldown = cooldown;
    }
    public void LogStats()
    {
        Debug.Log($"Weapon создан: ID={Id}, Damage={Damage}, Cooldown={Cooldown}");
    }
}

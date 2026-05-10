using JetBrains.Annotations;
using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    public float health =100;
    public void Damage(float damageAmount)
    {
        health-=damageAmount;
    }

    public void Heal(float healAmount)
    {
     health+=healAmount; 
    }
    public HealthSystem(float Health)
    {
        health = Health;
    }
}

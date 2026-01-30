using UnityEngine;

// Toto není MonoBehaviour, je to jen "smlouva"
public interface IDamageable
{
    // Kdokoliv má tuto nálepku, MUSÍ mít funkci TakeDamage, která přijímá float
    void TakeDamage(float damageAmount);
}
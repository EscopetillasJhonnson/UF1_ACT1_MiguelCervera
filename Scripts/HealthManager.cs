using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class HealthManager : MonoBehaviour
{
    private int health = 100;
    private bool isAlive = true;

    public int GetHealth() => health;
    public bool IsAlive() => isAlive;

    public void TakeDamage(int amount)
    {
        if (!isAlive) return;
        health -= amount;
        if (health <= 0) Kill();
    }

    public void Heal(int amount)
    {
        if (!isAlive) return;
        health = Mathf.Min(health + amount, 100);
    }

    public void Kill()
    {
        health = 0;
        isAlive = false;
    }

    public void Revive()
    {
        if (isAlive) return;
        health = 100;
        isAlive = true;
    }
}
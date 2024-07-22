using System;
using UnityEngine;

public class HitTrigger : MonoBehaviour
{
    public Action OnDead;
    private void OnTriggerEnter2D(Collider2D other)
    {
        OnDead?.Invoke();
    }
}

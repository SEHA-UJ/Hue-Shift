using System;
using UnityEngine;

public interface IDamageable
{
   event Action OnDamaged;
   bool TakeDamage(int amount, ColorType attackColor);
}

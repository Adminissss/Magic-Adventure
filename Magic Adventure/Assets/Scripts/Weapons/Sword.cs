using System;
using UnityEngine;

public class Sword : MonoBehaviour
{

    public event EventHandler OnPlayerSwing;

    public void Attack()
    {
        OnPlayerSwing?.Invoke(this, EventArgs.Empty);
    }

}

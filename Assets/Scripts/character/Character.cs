using System;
using UnityEngine;
[RequireComponent(typeof(CharaStatus))]
public class Character : MonoBehaviour,IDamage
{
    public Action<Enemy> _Return = null;

    public Action <float,float> UIEvent = null;

    protected CharaStatus _CharaStatus = null;

    protected float _CurrentHp;

    protected const int DAMAGE = 10;

    public float CurrentHp
    {
        get => _CurrentHp;

        set
        {
            _CurrentHp = Mathf.Clamp(value, 0.0f, 100.0f);

            UIEvent?.Invoke(_CurrentHp, MaxHp);
        }
    }

    public float MaxHp => _CharaStatus._MaxHp;

    protected virtual void Awake()
    {
        _CharaStatus = GetComponent<CharaStatus>();
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        IDamage damage = other.GetComponent<IDamage>();

        IKnockBack knockBack = other.GetComponent<IKnockBack>();

        if(damage != null)
        {
            damage.CurrentHp -= DAMAGE;
        }

        if(knockBack != null)
        {
            knockBack.KnockBack(transform.position);
        }
    }
}

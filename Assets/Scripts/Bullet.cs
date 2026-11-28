using UnityEngine;
using System;
using System.Collections;
using static TimeUtility;

[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    Coroutine _hideCoroutine = null;

    Action<Bullet> _return;

    Rigidbody _rb;

    CharaStatus _status;

    const int DAMAGE = 1;//ãÖÇ™ìñÇΩÇ¡ÇΩëŒè€Ç…â¡Ç¶ÇÈÉ_ÉÅÅ[ÉW

    [SerializeField]
    float _activeTime = 5f;

    const float SERCH_RANGE = 10;
    void Awake()
    {
        _rb = GetComponent<Rigidbody>();

        _status = GetComponent<CharaStatus>();
    }

    void Start()
    {
        _hideCoroutine = StartCoroutine(DerayHide());
    }

    void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        Character chara = StaticCharacterMove.SerchTarget<Enemy>(transform.position,SERCH_RANGE);

        if (chara != null)
        {
            _rb.linearVelocity = StaticCharacterMove.AttackDir(chara.transform.position, this.transform, _status._Speed);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(transform.position,SERCH_RANGE);
    }

    public void Attack(Vector3 direction,Action<Bullet> poolReturn)
    {
        _return = poolReturn;

        transform.forward = direction.normalized;

        var move = direction.normalized * _status._Speed * GameTime.FixedDeltaTime;

        _rb.linearVelocity = move;
    }

    IEnumerator DerayHide()
    {
        yield return new WaitForSeconds(_activeTime);

        _return?.Invoke(this);
    }

    private void OnTriggerEnter(Collider other)
    {
        IDamage damage = other.GetComponent<IDamage>();

        if (damage != null)
        {
            damage.CurrentHp -= DAMAGE;
        }

        if(_hideCoroutine != null)
        {
            StopCoroutine(_hideCoroutine);
            _hideCoroutine = null;
        }

        _return?.Invoke(this);
    }
}

using System.Collections;
using UnityEngine;
using static TimeUtility;

public class Player : Character ,IKnockBack
{
    Rigidbody _rb = null;

    InputControlManager _inputManager = null;

    Transform _body = null;

    Character _chara = null;

    [SerializeField]
    float _searchRange = 5.0f;

    [SerializeField]
    float _knockBackSpeed = 5.0f;

    public Character Chara => _chara;
    bool _isBack = false;

    protected override void Awake()
    {
        _inputManager = GetComponent<InputControlManager>();
        _CharaStatus = GetComponent<CharaStatus>();
        _body = GameObject.Find("Player").transform.GetChild(0);
        _rb = GameObject.Find("Player").GetComponent<Rigidbody>();
    }

    void Start()
    {
        _CurrentHp = _CharaStatus._MaxHp;
    }
    void FixedUpdate()
    {
        _chara = StaticCharacterMove.SerchTarget<Enemy>(transform.position, _searchRange);

        if (_isBack) return;
        Move(_inputManager.GetInputVer);
    }

    void Move(Vector2 input)
    {
        //à⁄ìÆ
        var move = CalculateMove(input);

        if(_rb != null)
        {
            _rb.linearVelocity = move;
        }

        if(move != Vector3.zero&& _body != null)
        {
            _body.rotation = CalculateRotation(input);
        }
    }
    Vector3 CalculateMove(Vector2 input)
    {
        return new Vector3(input.x, 0, input.y) * _CharaStatus._Speed * GameTime.FixedDeltaTime;
    }

    Quaternion CalculateRotation(Vector2 input)
    {
        //Vector3Ç…ïœä∑
        var dir = new Vector3(input.x, 0, input.y);

        //åàÇﬂÇΩâÒì]ï˚å¸ÇtargetRotationÇ…ë„ì¸ÇµÇƒÇ¢ÇÈ
        var targetRotation = Quaternion.LookRotation(dir, Vector3.up);

        //âÒì]
        return Quaternion.Slerp(_body.rotation, targetRotation, _CharaStatus._RotSpeed * GameTime.FixedDeltaTime);
    }

    public void KnockBack(Vector3 pos)
    {
        StartCoroutine(BackCoroutine(pos));
    }

    IEnumerator BackCoroutine(Vector3 fromPos)
    {
        _isBack = true;

        Debug.Log("É_ÉÅÅ[ÉWÇéÛÇØÇΩ");

        Vector3 dir = transform.position - fromPos;

        dir = dir.normalized;

        dir.y = 1.0f;

        Vector3 force = dir * _knockBackSpeed;

        if(_rb != null)
        {
            _rb.linearVelocity = Vector3.zero;

            _rb.AddForce(force, ForceMode.Impulse);
        }

        yield return new WaitForSeconds(2f);

        _isBack = false;
    }
}

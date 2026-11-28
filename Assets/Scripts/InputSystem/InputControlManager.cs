using UnityEngine;
using UnityEngine.InputSystem;

public class InputControlManager : MonoBehaviour
{
    //入力値の取得
    [SerializeField]
    Vector2 _inputVer = new Vector2();

    /// <summary>
    /// 外部から入力値を取得するためのプロパティ変数
    /// </summary>
    public Vector2 GetInputVer => _inputVer;

    //InputAction
    private InputAction _moveAction = null;

    private InputAction _attackAction = null;
    //Component取得
    AttackInput _attackInput = null;
    void Awake()
    {
        //InputActionの取得
        _moveAction = StaticInputManager.Instance_.GetInputAction(
                          MapName.Player, "Move");
        _attackAction = StaticInputManager.Instance_.GetInputAction(
                          MapName.Player, "Attack");

        _attackInput = GetComponent<AttackInput>();
    }

    void OnEnable()
    {
        _attackAction.performed += _ => _attackInput.Attack();
    }

    void OnDisable()
    {
        _attackAction.performed -= _ => _attackInput.Attack();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //移動入力取得
        if (_moveAction != null)
        {
            _inputVer = _moveAction.ReadValue<Vector2>();
        }
    }
}

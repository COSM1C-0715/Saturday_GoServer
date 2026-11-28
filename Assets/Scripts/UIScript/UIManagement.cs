using UnityEngine;
/// <summary>
/// それぞれのUIの操作をするクラス
/// </summary>
public class UIManagement : MonoBehaviour
{
    CharaStatusImage[] _image = new CharaStatusImage[2];

    CharaStatusText _text = null;

    CharaStatusUIPos _uiPos = null;

    Player _player = null;

    [SerializeField]
    float _distance = 1.0f;

    void Awake()
    {
        _image[0] = GameObject.Find("PlayerStatusUI").transform.GetChild(1).GetComponent<CharaStatusImage>();
        _image[1] = GameObject.Find("EnemyStatus").transform.GetChild(1).GetComponent<CharaStatusImage>();
        _text = GameObject.Find("PlayerStatusUI").transform.GetChild(2).GetComponent<CharaStatusText>();
        _player = GameObject.Find("Player").transform.GetChild(0).GetComponent<Player>();
        _uiPos = GameObject.Find("EnemyStatus").GetComponent<CharaStatusUIPos>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (_player != null)
        {
            _player.UIEvent = UIUpdate<Player>;
        }
        if (_image[0] != null && _text != null)
        {
            UIUpdate<Player>(_player.CurrentHp,_player.MaxHp);
        }
    }

    void FixedUpdate()
    {
        if(_player.Chara != null)
        {
            _uiPos.UISetActive(true);
            _uiPos.UpdateRectTransform(_player.Chara.transform.position);
            UIUpdate<Enemy>(_player.Chara.CurrentHp,_player.Chara.MaxHp);
        }
        else
        {
            _uiPos.UISetActive(false);
        }
    }
    /// <summary>
    /// HPのUIの更新
    /// </summary>
    /// <typeparam name="T">Characterを継承しているクラス</typeparam>
    /// <param name="current">現在体力</param>
    /// <param name="max">最大体力</param>
    void UIUpdate<T>(float current,float max)
    {
        if(typeof(T) == typeof(Player))
        {
            _image[0].UpdateHpGauge(current, max);
            _text.UpdateHpText(current, max);
        }
        else if(typeof(T) == typeof(Enemy))
        {
            _image[1].UpdateHpGauge(current, max);
        }
    }
}

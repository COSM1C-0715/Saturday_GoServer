using UnityEngine;
using UnityEngine.UIElements;

public class CameraPos : MonoBehaviour
{
    [SerializeField]
    Vector3 _offSet = new Vector3(0.0f,2.0f,-2.0f);

    Player player = null;

    Transform _playerPos = null;

    void Awake()
    {
        player = GameObject.Find("Player").transform.GetChild(0).GetComponent<Player>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _playerPos = player.transform;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = _playerPos.position + _offSet;
    }
}

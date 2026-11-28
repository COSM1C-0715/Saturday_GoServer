using System.Collections.Generic;
using UnityEngine;
public static class PrefabName
{
    public const string BULLET = "Bullet";
    public const string ENEMY = "Enemy";
}

public class SpawnManagement : MonoBehaviour
{
    [SerializeField]
    private LayerMask _playerMask;

    private Bullet _bulletPrefab = null;

    private Enemy _enemyPrefab = null;

    private GenericSpawnSystem<Bullet> _bullets = null;

    private GenericSpawnSystem<Enemy> _enemies = null;

    public GenericSpawnSystem<Bullet> Bullets => _bullets;

    [SerializeField,Tooltip("ê∂ê¨Ç≥ÇπÇÈêî")]
    int _spawnCount = 0;

    private int _activeEnemyNum = 0;

    [SerializeField]
    float _checkRadius = 1.0f;

    private const int TRY_SPAWN_COUNT = 1000;
    void Awake()
    {
        _bulletPrefab = Resources.Load<Bullet>(PrefabName.BULLET);
        _enemyPrefab = Resources.Load<Enemy>(PrefabName.ENEMY);
        _bullets = new GenericSpawnSystem<Bullet> (_bulletPrefab,_spawnCount);
        _enemies = new GenericSpawnSystem<Enemy>(_enemyPrefab, _spawnCount);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AnyOneSpawn();
    }

    // Update is called once per frame
    void Update()
    {
        AnyOneSpawn();
    }

    void AnyOneSpawn()
    {
        int subSpawnCount  = _enemies.ObjNum - _activeEnemyNum;

        if (subSpawnCount <= 0) return;

        _activeEnemyNum = 0;

        for (int i = 0; i < subSpawnCount; i++)
        {
            int count = 0;

            Vector3 initPos = InitPos();

            while (count < TRY_SPAWN_COUNT && Physics.CheckSphere(initPos, _checkRadius, _playerMask))
            {
                count++;
                
                initPos = InitPos();
            }

            if (Physics.CheckSphere(initPos, _checkRadius, _playerMask)) continue;

            Enemy obj = _enemies.Get();

            obj.transform.position = initPos;

            obj._Return = _enemies.Return;

            _activeEnemyNum++;
        }
    }

    Vector3 InitPos()
    {
        float posX = Random.Range(-46, 46);

        float posZ = Random.Range(-46, 46);

        return new Vector3(posX, 1.0f, posZ);
    }
}

using System.Collections.Generic;
using UnityEngine;

public class GenericSpawnSystem<T> where T : MonoBehaviour
{
    T _prefab;

    Queue<T> _spawnObj = new Queue<T>();

    public int ObjNum => _spawnObj.Count;

    public GenericSpawnSystem(T prefab,int spawnNum)
    {
        Debug.Log($"[GenericSpawnSystem] å^: {typeof(T).Name} / Prefab: {prefab} / å¬êî: {spawnNum}");
        _prefab = prefab;

        for(int i = 0;i < spawnNum;i++)
        {
            T obj = Object.Instantiate(_prefab);

            obj.gameObject.SetActive(false);

            _spawnObj.Enqueue(obj);
        }
    }

    public T Get()
    {
        if(_spawnObj.Count > 0)
        {
            T obj = _spawnObj.Dequeue();

            obj.gameObject.SetActive(true);

            return obj;
        }
        else
        {
            T obj = Object.Instantiate(_prefab);

            obj.gameObject.SetActive(true);

            return obj;
        }
    }

    public void Return(T obj)
    {
        obj.gameObject.SetActive(false);

        _spawnObj.Enqueue(obj);
    }
}

using System.Collections.Generic;
using UnityEngine;

// Liquid 관리 용 오브젝트 풀
public class LiquidPool : MonoBehaviour
{
    // singleton 패턴
    public static LiquidPool Instance;
    [SerializeField] private GameObject[] _liquidPrefabs;
    [SerializeField] private Transform _lquidPool;
    private Dictionary<int, Queue<GameObject>> _pools = new Dictionary<int, Queue<GameObject>>();

    // 인스턴스 생성 및 오브젝트 풀 딕셔너리에 큐추가
    private void Awake()
    {
        Instance = this;

        for (int i = 0; i < _liquidPrefabs.Length; i++)
        {
            _pools.Add(i, new Queue<GameObject>());
        }
    }

    // 오브젝트 풀에서 프리팹 꺼내는 함수
    public GameObject Get(int type)
    {
        if (_pools[type].Count > 0)
        {
            GameObject obj = _pools[type].Dequeue();
            obj.SetActive(true);
            return obj;
        }
        return Instantiate(_liquidPrefabs[type], _lquidPool);
    }

    // 오브젝트 풀에 다시 집어넣는 함수
    public void Return(int type, GameObject obj)
    {
        obj.SetActive(false);
        _pools[type].Enqueue(obj);
    }
}

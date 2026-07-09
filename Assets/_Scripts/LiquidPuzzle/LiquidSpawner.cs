using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LiquidSpawner : MonoBehaviour, IInteractable
{
    [SerializeField] private float _spawnInterval = 0.5f;
    [SerializeField] private bool _isSpawning = true;

    [SerializeField] private List<int> _spawnPattern = new List<int>();
    [SerializeField] private bool _loopPattern = true; // 패턴 반복 여부

    private int _patternIndex = 0;
    private bool _isPermanentlyStopped = false; // 퍼즐 완료 시 차단용
    private Coroutine _spawnCoroutine;

    private void Start()
    {
        if(_isSpawning && _spawnPattern.Count > 0)
        {
            _spawnCoroutine = StartCoroutine(SpawnRoutine());
        }
    }

    // 스폰 코루틴 시작
    public void SetSpawning(bool active)
    {
        if (_isPermanentlyStopped || _isSpawning == active) return;

        _isSpawning = active;

        if (_isSpawning)
        {
            if (_spawnCoroutine == null)
                _spawnCoroutine = StartCoroutine(SpawnRoutine());
        }
        else
        {
            if (_spawnCoroutine != null)
            {
                StopCoroutine(_spawnCoroutine);
                _spawnCoroutine = null;
            }
        }
    }

    // 스폰 중지
    public void StopPermanently()
    {
        _isPermanentlyStopped = true;
        _isSpawning = false;
        if(_spawnCoroutine != null)
        {
            StopCoroutine(_spawnCoroutine);
            _spawnCoroutine = null;
        }
        Debug.Log("스폰 중지");
    }

    // 인덱스에 따라서 다른 프리팹 스폰
    IEnumerator SpawnRoutine()
    {
        while(_isSpawning)
        {
            int currentType = _spawnPattern[_patternIndex];

            GameObject liquid = LiquidPool.Instance.Get(currentType);
            if (liquid != null)
            {
                liquid.transform.position = transform.position;
            }

            _patternIndex++;

            if(_patternIndex >= _spawnPattern.Count)
            {
                if (_loopPattern)
                    _patternIndex = 0;
                else
                {
                    _isSpawning = false;
                    _spawnCoroutine = null;
                    break;
                }    
            }

            yield return new WaitForSeconds(_spawnInterval);
        }
    }

    public void ResetSpawner()
    {
        _patternIndex = 0;
        _isSpawning = true;
        StopAllCoroutines();
        StartCoroutine(SpawnRoutine());
    }

    // IInteractable 인터페이스
    public void Interact()
    {
        SetSpawning(true);
    }
    
    public void OnHoverStart()
    {
    }

    public void OnHoverEnd()
    {
    }

    // 패턴리스트에 따라서 인덱스 변환
    public void SetPattern(List<int> newPattern, bool restart = true)
    {
        if (newPattern == null || newPattern.Count == 0) return;

        _spawnPattern = new List<int>(newPattern);
        _patternIndex = 0;

        if(restart && _isSpawning && !_isPermanentlyStopped)
        {
            if(_spawnCoroutine != null) StopCoroutine(_spawnCoroutine);
            _spawnCoroutine = StartCoroutine(SpawnRoutine());
        }
    }
}

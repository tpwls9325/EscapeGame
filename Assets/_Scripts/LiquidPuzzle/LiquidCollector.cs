using UnityEngine;

// liquid 받는 항아리 스크립트
public class LiquidCollector : MonoBehaviour
{
    [SerializeField] private int _tartgetType;
    [SerializeField] private int _requiredCount = 4;
    private int _currentCount = 0;
    [SerializeField] Outline[] _outlines;

    public bool IsFull => _currentCount >= _requiredCount;

    // 시작 시 아웃라인 넓이 0 초기화
    private void Start()
    {
        foreach (var outline in _outlines)
        {
            outline.OutlineWidth = 0f;
        }
    }

    // 액체가 닿았을 때 처리
    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent<Liquid>(out var liquid))
        {
            if(liquid.Type == _tartgetType)
            {
                _currentCount++;
                if(_currentCount == _requiredCount)
                {
                    Debug.Log($"{_tartgetType + 1}번 항아리 수집 완료");
                    foreach (var outline in _outlines)
                    {
                        outline.OutlineWidth = 2f;
                    }
                }
            }
            liquid.ReturnToPool();

            GetComponentInParent<LiquidPuzzleController>()?.CheckAllConditions();
        }
    }

    
}

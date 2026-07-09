using UnityEngine;
using System.Collections.Generic;

// 저울 퍼즐 관리용(게임매니저관련)
public class MyScaleController : MonoBehaviour, IPuzzle
{
    [SerializeField] private PuzzleID _puzzleID = PuzzleID.PuzzleScale;
    public PuzzleID ID => _puzzleID;

    private PuzzleState _currentState = PuzzleState.IDLE;
    public PuzzleState CurrentState => _currentState;

    public bool IsSolved => _currentState == PuzzleState.SOLVED;

    //좌우 접시
    [SerializeField] private MyTriggerScale leftScale;
    [SerializeField] private MyTriggerScale rightScale;

    // 최대 기울기
    public float _maxWeightDiff = 10f;
    // 무게 차이
    private float _weightDifference = 0f;

    // 비율 정규화 값
    public float balanceValue;

    // 성공 조건
    [SerializeField] private int _totalRequiredItems = 5;
    [SerializeField] private float _balanceTolerance = 0.1f;

    [SerializeField] private float _checkDelay = 2.0f;
    private float _timer = 0f;

    private Outline[] _outLines;

    private void Update()
    {
        CalculateBalance();

        if (IsSolved) return;
        
        // 평행 최솟값 보다 작으면 평행
        bool isBalanced = Mathf.Abs(_weightDifference) < _balanceTolerance;

        // 물건이 올라와 있는지
        bool hasItems = leftScale.GetTotalWeight() > 0 || rightScale.GetTotalWeight() > 0;

        // 모든 물건이 올라와 있을때 정답 확인
        int currentTotalCount = leftScale.GetItemCount() + rightScale.GetItemCount();
        bool isCountCorrect = currentTotalCount == _totalRequiredItems;

        if (isBalanced && hasItems && isCountCorrect)
        {
            _timer += Time.deltaTime;

            if(_timer >= _checkDelay)
            {
                _currentState = PuzzleState.SOLVED;

                SetSolvedOutLine();

                Debug.Log(ID + ": 평형 달성");
                GameManager.Instance.OnPuzzleSolved(ID);
            }
        }
        else
        {
            _timer = 0f;
        }
    }

    void CalculateBalance()
    {
        if (leftScale == null || rightScale == null) return;

        _weightDifference = rightScale.GetTotalWeight() - leftScale.GetTotalWeight();
        balanceValue = Mathf.Clamp(_weightDifference / _maxWeightDiff, -1f, 1f);
    }

    void SetSolvedOutLine()
    {
        _outLines = GetComponentsInChildren<Outline>();

        if (_outLines != null && _outLines.Length > 0)
        {
            foreach (var outline in _outLines)
            {
                outline.enabled = true;
                outline.OutlineColor = Color.green;
            }
        }
    }

}

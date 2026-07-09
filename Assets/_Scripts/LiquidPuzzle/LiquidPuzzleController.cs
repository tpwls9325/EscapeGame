using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

// Liquid 퍼즐 관리용 컨트롤러
public class LiquidPuzzleController : MonoBehaviour, IPuzzle
{
    // IPuzzle 인터페이스
    [SerializeField] private PuzzleID _puzzleID = PuzzleID.PuzzlePool;
    public PuzzleID ID => _puzzleID;
    public PuzzleState CurrentState => _currentState;
    public bool IsSolved => _currentState == PuzzleState.SOLVED;

    private PuzzleState _currentState = PuzzleState.IDLE;
    [SerializeField] private LiquidCollector[] _collectors;

    [SerializeField] private LiquidSpawner _relatedSpawner;

    //private PuzzleElement _puzzleElement;
    //private bool _isInFocusPosition = false; // 현재 카메라가 위치에 있는지 추적

    [SerializeField] private AudioSource boilSound;

    private void Awake()
    {
        _collectors = GetComponentsInChildren<LiquidCollector>();
        //_puzzleElement = GetComponent<PuzzleElement>();
    }
    
    // 패턴 리스트 생성
    private void Start()
    {
        List<int> Pattern = new List<int> { 0, 0, 1, 1, 2, 2, 3, 3, 3, 3, 2, 2, 1, 1, 0, 0 };

        if(_relatedSpawner != null)
        {
            _relatedSpawner.SetPattern(Pattern);
        }
    }

    // LiquidCollector의 IsFull 검사
    public void CheckAllConditions()
    {
        if (IsSolved) return;

        bool allFilled = true;
        foreach (var collector in _collectors)
        {
            if(!collector.IsFull)
            {
                allFilled = false;
                break;
            }
        }

        // 퍼즐 완료
        if(allFilled)
        {
            _currentState = PuzzleState.SOLVED;
            GetComponent<PuzzleElement>()?.SetSolved(true);

            // 해결시 스폰 중지
            if(_relatedSpawner != null)
                _relatedSpawner.StopPermanently();

            GameManager.Instance.OnPuzzleSolved(ID);
            boilSound.Stop();
            Debug.Log("모든 시약 수집 완료");

        }
    }

    // 집중모드에 따라 스폰 조절
    public void OnFocus(bool isFocus)
    {
        if (IsSolved || _relatedSpawner == null) return;

        if (isFocus)
        {
            _relatedSpawner.SetSpawning(true);
        }
        else
        {
            _relatedSpawner.SetSpawning(false);
            //if (boilSound != null) boilSound.Stop();
        }
    }
}

using UnityEngine;

// 조각상 퍼즐 관리용(게임매니저 관련)
public class RotationPuzzleController : MonoBehaviour, IPuzzle
{
    [SerializeField] private PuzzleID _puzzleID = PuzzleID.PuzzleRotation;
    public PuzzleID ID => _puzzleID;

    public PuzzleState CurrentState => _currentState;
    public bool IsSolved => _currentState == PuzzleState.SOLVED;

    private PuzzleState _currentState = PuzzleState.IDLE;

    [SerializeField] private PuzzleElement[] _element;

    private void Update()
    {
        if (IsSolved) return;

        if(CheckAllStatuesSolved())
        {
            _currentState = PuzzleState.SOLVED;
            Debug.Log(ID + ": 모든 석상 정답");
            GameManager.Instance.OnPuzzleSolved(ID);
        }
    }

    private bool CheckAllStatuesSolved()
    {
        if (_element == null || _element.Length == 0) return false;

        foreach (var element in _element)
        {
            if (element == null || !element.IsSolved) return false;
        }

        return true;
    }
    
}

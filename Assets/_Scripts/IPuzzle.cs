using UnityEngine;

// 퍼즐인지 확인하는 인터페이스
public interface IPuzzle
{
    PuzzleID ID { get; }
    PuzzleState CurrentState { get; }
    bool IsSolved { get; }
}

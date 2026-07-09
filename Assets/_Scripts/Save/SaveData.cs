using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class SaveData
{
    // 플레이어 위치
    public Vector3 playerPos;
    // 퍼즐 상태
    public List<PuzzleProgress> puzzleProgresses = new List<PuzzleProgress>();

}

[System.Serializable]
public class PuzzleProgress
{
    public string puzzleID;
    public bool isSolved;

    public Vector3 pos;
    public Vector3 rot;
}
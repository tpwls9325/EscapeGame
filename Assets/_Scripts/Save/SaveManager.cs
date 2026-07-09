using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;
    private string _savePath;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 씬이 바뀌어도 유지
            _savePath = Path.Combine(Application.persistentDataPath, "saveData.json");
        }
        else { Destroy(gameObject); }
    }

    private IEnumerator Start()
    {
        // 다른 스크립트들의 Start()가 모두 실행될 때까지 한 프레임 대기
        yield return new WaitForEndOfFrame();
        LoadAndApplyData();
    }

    // SaveManager.cs
    [ContextMenu("Force Manual Save")] // 인스펙터 우클릭 메뉴 추가
    public void SaveCurrentStatus()
    {
        // 1. 함수 진입 자체를 확인하는 로그 (가장 먼저 확인)
        //Debug.Log("<color=yellow>↓↓↓ 세이브 시스템 가동 시작 ↓↓↓</color>");

        SaveData data = new SaveData();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            data.playerPos = player.transform.position;
            //Debug.Log($"[플레이어 위치 수집]: {data.playerPos}");
        }

        // 2. 검색 옵션을 가장 넓게 설정
        PuzzleElement[] allPuzzles = Object.FindObjectsByType<PuzzleElement>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        // 이 숫자가 0인지 아닌지가 핵심입니다.
        //Debug.Log($"[데이터 수집] 발견된 퍼즐 총 개수: {allPuzzles.Length}");

        foreach (var puzzle in allPuzzles)
        {
            // 3. 루프 내부 진입 확인
            //Debug.Log($"[루프 진입] 현재 처리 중인 오브젝트: {puzzle.gameObject.name}");

            data.puzzleProgresses.Add(new PuzzleProgress
            {
                puzzleID = puzzle.uniqueID,
                isSolved = puzzle.IsSolved,
                pos = puzzle.transform.localPosition,
                rot = puzzle.transform.localEulerAngles
            });
        }

        Save(data);
        //Debug.Log("<color=yellow>↑↑↑ 세이브 시스템 종료 ↑↑↑</color>");
    }

    public void Save(SaveData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(_savePath, json);
        //Debug.Log($"저장 완료: {_savePath}");
    }

    public SaveData Load()
    {
        if (!File.Exists(_savePath)) return null;
        string json = File.ReadAllText(_savePath);
        return JsonUtility.FromJson<SaveData>(json);
    }

    public void LoadAndApplyData()
    {
        SaveData data = Load();
        if (data == null)
        {
            Debug.LogWarning("저장된 데이터 파일을 찾을 수 없습니다.");
            return;
        }

        // 1. 플레이어 위치 복구
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) player.transform.position = data.playerPos;

        // 2. 퍼즐 상태 및 Transform 복구 (검색 옵션을 Include로 강화)
        PuzzleElement[] allPuzzles = FindObjectsByType<PuzzleElement>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (var puzzle in allPuzzles)
        {
            var saved = data.puzzleProgresses.Find(p => p.puzzleID == puzzle.uniqueID);
            if (saved != null)
            {
                Debug.Log($"<color=green>[SaveManager] ID: {puzzle.uniqueID} 로드 성공. Solved 상태: {saved.isSolved}</color>");
                puzzle.enabled = true;

                if (puzzle.TryGetComponent<GrabableItem>(out var grabable))
                {
                    Destroy(grabable);
                }

                puzzle.SetSolved(saved.isSolved);
                puzzle.transform.localPosition = saved.pos;
                puzzle.transform.localEulerAngles = saved.rot;

                var rotator = puzzle.GetComponent<PuzzleRotator>();
                if (rotator != null)
                {
                    rotator.SyncRotation(Quaternion.Euler(saved.rot));
                }
            }
            else
            {
                Debug.LogWarning($"[로드 실패] ID: {puzzle.uniqueID}에 해당하는 저장 데이터가 없습니다.");
            }
        }
    }
}

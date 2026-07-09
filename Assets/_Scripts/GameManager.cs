using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine.SceneManagement;

// 퍼즐 구분 위한 아이디
public enum PuzzleID { PuzzleScale, PuzzleRotation, PuzzlePool }

public class GameManager : MonoBehaviour
{
    // Singleton 구조
    public static GameManager Instance { get; private set; }

    // 아이디에 따라서 딕셔너리에 저장
    private Dictionary<PuzzleID, IPuzzle> _puzzleDictionary = new Dictionary<PuzzleID, IPuzzle>();

    // 전체 퍼즐,해결된 퍼즐
    public int totalPuzzles;
    public int solvedCount;

    // 모든 퍼즐 완료시 문 열림
    [SerializeField] private GameObject _finalExitWall;
    [SerializeField] float _fadeDuration = 2.0f;
    private Material[] _wallMaterials;

    //private Camera _mainCam;
    //[SerializeField] Transform _exitViewPoint;
    private bool _isSequencePlaying = false; // 연출 중 중복 실행 방지
    public bool IsSequencePlaying => _isSequencePlaying;

    // 시네머신 전환 시간
    [SerializeField] float _camMoveDuration = 1.5f;

    [SerializeField] private CinemachineCamera _playerVCam;       // 플레이어 1인칭 카메라
    [SerializeField] private CinemachineCamera _liquidStatueVCam; // 액체 조각상 연출 카메라
    [SerializeField] private CinemachineCamera _scaleStatueVCam;  // 저울 조각상 연출 카메라
    [SerializeField] private CinemachineCamera _exitVCam;         // 탈출구 연출 카메라

    [SerializeField] private StatueSolidifier _liquidStatue;
    [SerializeField] private StatueSolidifier _scaleStatue;

    private void Awake()
    {
        // Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }

    private void Start()
    {
        RegisterAllPuzzles();

        // 시네머신 카메라 설정
        //_mainCam = Camera.main;
        if (_playerVCam != null) _playerVCam.Priority = 10;

        if (_finalExitWall != null)
        {
            _wallMaterials = _finalExitWall.GetComponent<Renderer>().materials;
            SetWallAlpha(1f);
        }
    }

    // 시작 시 맵에 존재하는 퍼즐 딕셔너리에 등록
    private void RegisterAllPuzzles()
    {
        var puzzles = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).OfType<IPuzzle>();

        foreach (var puzzle in puzzles)
        {
            if(!_puzzleDictionary.ContainsKey(puzzle.ID))
            {
                _puzzleDictionary.Add(puzzle.ID, puzzle);
                //Debug.Log("퍼즐 등록: " + puzzle.ID);
            }
        }
        totalPuzzles = _puzzleDictionary.Count;
    }

    // 퍼즐이 하나 해결할 때마다 저장,로그 출력
    public void OnPuzzleSolved(PuzzleID id)
    {
        if (_isSequencePlaying) return;
        solvedCount++;
        //Debug.Log("진행 상황: " +  solvedCount + " / " + totalPuzzles);

        // 퍼즐 종류에 따른 보상
        if (id == PuzzleID.PuzzlePool && _liquidStatue != null)
        {
            SoundManager.Instance.PlaySFX(SoundName.MagicAnswer);
            StartCoroutine(StatueSolidifySequence(_liquidStatue, _liquidStatueVCam));
        }
        else if (id == PuzzleID.PuzzleScale && _scaleStatue != null)
        {
            SoundManager.Instance.PlaySFX(SoundName.MagicAnswer);
            StartCoroutine(StatueSolidifySequence(_scaleStatue, _scaleStatueVCam));
        }

        // 모든 퍼즐 해결 시
        if (solvedCount >= totalPuzzles)
        {
            SoundManager.Instance.PlaySFX(SoundName.MagicAnswer);

            Invoke(nameof(StartFinalSequence), 2f);
        }

        //if (SaveManager.Instance != null)
        //{
        //    SaveManager.Instance.SaveCurrentStatus();
        //    Debug.Log("퍼즐 해결로 인한 자동 저장");
        //}
        //else
        //{
        //    Debug.LogWarning("SaveManager 인스턴스를 찾을 수 없습니다!");
        //}
    }

    private IEnumerator StatueSolidifySequence(StatueSolidifier statue, CinemachineCamera targetVCam)
    {
        _isSequencePlaying = true;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        //Vector3 originalCamPos = _mainCam.transform.position;
        //Quaternion originalCamRot = _mainCam.transform.rotation;

        // 1.시작 전의 상태를 저장
        bool wasControllerEnabled = true;
        if (player.TryGetComponent<CharacterController>(out var cc))
            wasControllerEnabled = cc.enabled;

        bool prevCursorVisible = Cursor.visible;
        CursorLockMode prevLockState = Cursor.lockState;

        // 2.조작 비활성화
        SetPlayerControl(player, false);
        SetCursorState(false);

        // 3. 카메라 전환
        //yield return StartCoroutine(MoveCamera(viewPoint.position, viewPoint.rotation, _camMoveDuration));
        //statue.StartSolidify();
        //yield return new WaitForSeconds(2.5f);
        targetVCam.Priority = 20;
        yield return new WaitForSeconds(_camMoveDuration);

        // 4. 조각상 연출
        //yield return StartCoroutine(MoveCamera(originalCamPos, originalCamRot, _camMoveDuration));
        statue.StartSolidify();
        SoundManager.Instance.PlaySFX(SoundName.Magic);

        yield return new WaitForSeconds(2.5f);

        // 5. 원래 카메라로 복구
        targetVCam.Priority = 5;
        yield return new WaitForSeconds(_camMoveDuration);

        // 6. 조작 및 마우스 상태 복구
        if (wasControllerEnabled)
        {
            // 돌아다니던 중이었다면 모든 컨트롤 복구
            SetPlayerControl(player, true);
        }
        else
        {
            // 집중 모드 중이었다면 인터랙션 기능만 복구
            if (player.TryGetComponent<PlayerInteraction>(out var pi)) pi.enabled = true;
        }

        Cursor.visible = prevCursorVisible;
        Cursor.lockState = prevLockState;

        _isSequencePlaying = false;
    }


    private void StartFinalSequence() => StartCoroutine(FinalEscapeSequence());

    private IEnumerator FinalEscapeSequence()
    {
        _isSequencePlaying = true;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        //Vector3 playerPos = _mainCam.transform.position;
        //Quaternion playerRot = _mainCam.transform.rotation;

        SetPlayerControl(player, false);

        // 탈출구 카메라 활성화
        _exitVCam.Priority = 20;
        yield return new WaitForSeconds(_camMoveDuration);
        //yield return StartCoroutine(MoveCamera(_exitViewPoint.position, _exitViewPoint.rotation, _camMoveDuration));

        var noise = _exitVCam.GetComponent<CinemachineBasicMultiChannelPerlin>();
        if (noise != null)
        {
            noise.AmplitudeGain = 1.0f;
            noise.FrequencyGain = 1.0f;
        }

        // 사운드
        SoundManager.Instance.PlaySFX(SoundName.Magic);

        // 벽 투명화
        float elapsed = 0f;
        while (elapsed < _fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / _fadeDuration;
            SetWallAlpha(Mathf.Lerp(1f, 0f, elapsed / _fadeDuration));

            if (noise != null)
            {
                noise.AmplitudeGain = Mathf.Lerp(2.5f, 0f, t);
            }

            yield return null;
        }
        SetWallAlpha(0f);

        _finalExitWall.SetActive(false);
        yield return new WaitForSeconds(1f);
        if (noise != null)
        {
            noise.AmplitudeGain = 0.0f;
            noise.FrequencyGain = 0.0f;
        }


        // 플레이어 카메라로 복귀
        _exitVCam.Priority = 5;
        yield return new WaitForSeconds(_camMoveDuration);
        //yield return StartCoroutine(MoveCamera(playerPos, playerRot, _camMoveDuration));

        SetPlayerControl(player, true);
        _isSequencePlaying = false;
    }

    // 공통 카메라 이동 함수
    /*
    public IEnumerator MoveCamera(Vector3 targetPos, Quaternion targetRot, float duration)
    {
        float elapsed = 0;
        Vector3 startPos = _mainCam.transform.position;
        Quaternion startRot = _mainCam.transform.rotation;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0, 1, elapsed / duration);
            _mainCam.transform.position = Vector3.Lerp(startPos, targetPos, t);
            _mainCam.transform.rotation = Quaternion.Slerp(startRot, targetRot, t);
            yield return null;
        }
        _mainCam.transform.position = targetPos;
        _mainCam.transform.rotation = targetRot;
    }
    */

    // 플레이어 제어 함수
    public void SetPlayerControl(GameObject player, bool state)
    {
        if (player == null) return;
        if (player.TryGetComponent<CharacterController>(out var cc)) cc.enabled = state;
        if (player.TryGetComponent<PlayerInteraction>(out var pi)) pi.enabled = state;
    }

    // 마우스 커서 제어
    private void SetCursorState(bool isVisible)
    {
        Cursor.visible = isVisible;
        Cursor.lockState = isVisible ? CursorLockMode.None : CursorLockMode.Locked;
    }

    // 벽 투명화
    private void SetWallAlpha(float alpha)
    {
        if (_wallMaterials == null) return;
        foreach (var mat in _wallMaterials)
        {
            if (mat.HasProperty("_BaseColor")) // URP 기준
            {
                Color c = mat.GetColor("_BaseColor");
                mat.SetColor("_BaseColor", new Color(c.r, c.g, c.b, alpha));
            }
            else if (mat.HasProperty("_Color")) // Standard 기준
            {
                Color c = mat.color;
                mat.color = new Color(c.r, c.g, c.b, alpha);
            }
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartScene();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            QuitGame();
        }
    }

    private void RestartScene()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }

    private void QuitGame()
    {
        Application.Quit();

        // 유니티 에디터에서 종료
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // 게임 종료
    public void CompleteGame()
    {
        if (_isSequencePlaying) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        SetPlayerControl(player, false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        QuitGame();
    }
}

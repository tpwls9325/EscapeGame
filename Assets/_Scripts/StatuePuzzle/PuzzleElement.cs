using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

// 퍼즐 상태
public enum PuzzleState { IDLE, EVALUATING, SOLVED };

public class PuzzleElement : MonoBehaviour, IInteractable
{
    // 세이브용 아이디
    public string uniqueID;

    // 카메라 설정
    //[SerializeField] public Transform _focusPoint;
    [SerializeField] public CinemachineCamera _focusVCam;
    [SerializeField] private float _transitionSpeed = 5f;

    // 컴포넌트 캐싱
    private CharacterController _playerController;
    private Camera _mainCamera;
    private Vector3 _originalCamPos;
    private Quaternion _originalCamRot;

    // 퍼즐 집중 모드
    private bool _isFocusing = false;
    [SerializeField] private Outline _outLine;
    private float _defaultOutlineWidth = 2f;

    // 퍼즐 상태
    private bool _isSolved = false;
    public bool IsSolved => _isSolved;

    // 퍼즐 회전
    private PuzzleRotator _puzzleRotator;

    private void Awake()
    {
        if (string.IsNullOrEmpty(uniqueID)) uniqueID = gameObject.name;
        _puzzleRotator = GetComponent<PuzzleRotator>();
        InitializeReferences();
    }

    // 캐싱
    private void InitializeReferences()
    {
        if (_playerController == null)
            _playerController = Object.FindFirstObjectByType<CharacterController>();

        if (_mainCamera == null)
            _mainCamera = Camera.main;

        if (_puzzleRotator == null)
            _puzzleRotator = GetComponent<PuzzleRotator>();

        if (_outLine == null)
        {
            _outLine = GetComponentInChildren<Outline>();
            _outLine.enabled = true;
            UpdateOutlineState();
        }
    }

    // 플레이어 상호작용 시 집중모드
    public void Interact()
    {
        InitializeReferences();

        if (_isSolved && !_isFocusing) return;

        if (!_isFocusing) EnterFocus();
        else ExitFocus();
    }

    // 집중 모드 해제
    public void RequestExitFocus()
    {
        ExitFocus();
    }

    // 집중 모드
    private void EnterFocus()
    {
        _isFocusing = true;
        UpdateOutlineState();

        // 플레이어 움직이지 않도록 방지
        _playerController.enabled = false;

        if (_playerController.TryGetComponent<Rigidbody>(out var rb))
        {
            rb.linearVelocity = Vector3.zero; 
            rb.angularVelocity = Vector3.zero;
        }

        if (_focusVCam != null) _focusVCam.Priority = 15;

        GetComponent<LiquidPuzzleController>()?.OnFocus(true);

        // 카메라 고정 후 드래그 회전 활성화
        if (_puzzleRotator != null) _puzzleRotator.SetRotatable(true);
        Cursor.lockState = CursorLockMode.None;

    }

    private void ExitFocus()
    {
        if (_puzzleRotator != null) _puzzleRotator.SetRotatable(false);
        Cursor.lockState = CursorLockMode.Locked;

        if (_focusVCam != null) _focusVCam.Priority = 5;

        _playerController.SyncRotation(_mainCamera.transform.localRotation.eulerAngles.x);

        _isFocusing = false;
        UpdateOutlineState();
        _playerController.enabled = true;
    }

    // 흰색 아웃라인 활성화
    public void OnHoverStart()
    {
        if (_isSolved || _isFocusing) return;

        if (_outLine != null)
        {
            _outLine.OutlineColor = Color.white;
            _outLine.OutlineWidth = _defaultOutlineWidth;
        }
    }

    public void OnHoverEnd() { UpdateOutlineState(); }

    public void SetSolved(bool solved)
    {
        _isSolved = solved;
        UpdateOutlineState();

        if (solved)
        {
            if (!gameObject.activeSelf) gameObject.SetActive(true);

            StatueSolidifier solidifier = GetComponentInChildren<StatueSolidifier>(true);

            if (solidifier != null)
            {
                solidifier.enabled = true;
                solidifier.SetSolidImmediate();
            }
        }
    }


    // 아웃라인 관리 함수
    private void UpdateOutlineState()
    {
        if (_outLine == null)
        {
            return;
        }

        if (_isSolved)
        {
            // 퍼즐 완료: 항상 초록색 유지
            _outLine.OutlineColor = Color.green;
            _outLine.OutlineWidth = _defaultOutlineWidth;
        }
        else
        {
            _outLine.OutlineWidth = 0f;
        }

        if (_isFocusing)
        {
            _outLine.OutlineWidth = 0f;
        }
    }

    public void SetFocusCamera(CinemachineCamera targetCam)
    {
        // 받침대에서 전달받은 시네머신 카메라를 내 퍼즐용 카메라로 설정
        _focusVCam = targetCam;
    }

}
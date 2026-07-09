using UnityEngine;
using System.Collections;

// 조각상,회전판 오브젝트 회전용
public class PuzzleRotator : MonoBehaviour
{
    [SerializeField] private float _lerpSpeed = 5f;          // 회전 애니메이션 속도
    [SerializeField] private float _dragThreshold = 100f;    // 회전 최소 드래그 거리
    [SerializeField] private float _inputCooldown = 0.2f;    // 회전 쿨타임

    // 드래그 확인
    private Quaternion _targetRotation;
    private bool _isRotating = false;
    private bool _isCooltime = false;
    private bool _canRotate = false;
    private Vector3 _lastMousePosition;

    void Start()
    {
        _targetRotation = transform.localRotation;
    }

    // 회전 가능 여부 설정
    public void SetRotatable(bool enable)
    {
        _canRotate = enable;
    }

    // 위치/각도 강제 동기화
    public void SyncRotation(Quaternion forcedRotation)
    {
        StopAllCoroutines();
        _isRotating = false;
        _isCooltime = false;
        transform.localRotation = forcedRotation;
        _targetRotation = forcedRotation;
    }

    void Update()
    {
        if (!_canRotate || _isRotating || _isCooltime) return;

        // 마우스 클릭 시점의 위치 기록
        if (Input.GetMouseButtonDown(0))
        {
            _lastMousePosition = Input.mousePosition;
        }

        // 마우스를 누르고 있는 동안 방향 감지
        if (Input.GetMouseButton(0))
        {
            float deltaX = Input.mousePosition.x - _lastMousePosition.x;

            // 값을 넘었을 때 회전 실행
            if (Mathf.Abs(deltaX) > _dragThreshold)
            {
                float angle = deltaX > 0 ? 90f : -90f;
                _targetRotation *= Quaternion.Euler(0, angle, 0);

                StartCoroutine(RotateRoutine());

                // 연속 회전 방지
                _lastMousePosition = Input.mousePosition;
            }
        }
    }

    private IEnumerator RotateRoutine()
    {
        _isRotating = true;

        SoundManager.Instance.PlaySFXAtPoint(SoundName.StoneMove, transform.position);

        // 회전
        while (Quaternion.Angle(transform.localRotation, _targetRotation) > 0.1f)
        {
            transform.localRotation = Quaternion.Slerp(
                transform.localRotation,
                _targetRotation,
                _lerpSpeed * Time.deltaTime
            );
            yield return null;
        }

        transform.localRotation = _targetRotation;
        _isRotating = false;

        // 쿨타임 추가
        _isCooltime = true;
        yield return new WaitForSeconds(_inputCooldown);
        _isCooltime = false;
    }
}
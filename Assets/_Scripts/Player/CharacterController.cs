using UnityEngine;
using Unity.Cinemachine;

public class CharacterController : MonoBehaviour
{
    [SerializeField] CinemachineCamera _playerVCam;
    //[SerializeField] Camera _camera;

    float _h, _v, _r, _u;
    [SerializeField] float _moveSpeed = 5f;
    [SerializeField] float _turnSpeed = 90f;
    float _xRotation = 0f;

    Rigidbody _rb;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;  // 커서 화면 중앙 고정
        _rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (!enabled) return;

        // 마우스 카메라 이동
        // 드래그 시 받아오는 Time.deltaTime과 겹쳐서 마우스 튀는 현상 발생
        // Time.deltaTime 삭제 후 상수로 조절
        _r = Input.GetAxis("Mouse X");
        transform.Rotate(Vector3.up * _r * _turnSpeed * 0.01f);

        _u = Input.GetAxis("Mouse Y");
        float mouseY = _u * _turnSpeed * 0.01f;

        _xRotation -= mouseY;
        // 각도 제한
        _xRotation = Mathf.Clamp(_xRotation, -60f, 60f);
        // 카메라의 로컬 회전값을 수정
        //_camera.transform.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);

        // Cinemachine사용으로 Vcam의 회전값 수정
        if(_playerVCam != null)
        {
            _playerVCam.transform.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);
        }

        // 키보드 이동 입력
        _h = Input.GetAxisRaw("Horizontal");
        _v = Input.GetAxisRaw("Vertical");

    }

    private void FixedUpdate()
    {
        // 플레이어 바라보는 방향 기준 이동방향 벡터
        Vector3 moveDirection = (transform.right * _h + transform.forward * _v).normalized;

        // MovePosition 사용
        _rb.MovePosition(_rb.position + moveDirection * _moveSpeed * Time.fixedDeltaTime);
    }

    private void OnDisable()
    {
        _r = 0;
        _u = 0;
    }

    public void SyncRotation(float xAngle)
    {
        if (xAngle > 180) xAngle -= 360;
        _xRotation = xAngle;
    }
}

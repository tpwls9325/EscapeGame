using UnityEngine;
using System.Collections;

// 물체 회전용(퍼즐X)
public class ObjectRotator : MonoBehaviour
{
    [SerializeField] private float _rotateSpeed = 500f;
    [SerializeField] private float _resetSpeed = 5f;

    private bool _canRotate = false;
    private Quaternion _initialRotation;
    private Coroutine _resetCoroutine;

    void Start()
    {
        _initialRotation = transform.localRotation;
    }

    void Update()
    {
        if (!_canRotate) return;

        // 마우스 드래그 회전
        if (Input.GetMouseButton(0))
        {
            if (_resetCoroutine != null) StopCoroutine(_resetCoroutine);

            float mouseX = Input.GetAxis("Mouse X") * _rotateSpeed * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * _rotateSpeed * Time.deltaTime;

            transform.Rotate(Vector3.up, -mouseX, Space.World);
            transform.Rotate(Vector3.right, mouseY, Space.World);
        }
    }

    public void SetRotatable(bool status)
    {
        _canRotate = status;

        // 퍼즐 모드 해제 시 리셋
        if (!status)
        {
            ResetToOriginal();
        }
    }

    public void ResetToOriginal()
    {
        if (_resetCoroutine != null) StopCoroutine(_resetCoroutine);
        _resetCoroutine = StartCoroutine(ResetRoutine());
    }

    private IEnumerator ResetRoutine()
    {
        while (Quaternion.Angle(transform.localRotation, _initialRotation) > 0.1f)
        {
            transform.localRotation = Quaternion.Slerp(
                transform.localRotation,
                _initialRotation,
                _resetSpeed * Time.deltaTime
            );
            yield return null;
        }

        transform.localRotation = _initialRotation;
    }
}
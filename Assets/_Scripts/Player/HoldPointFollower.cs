using UnityEngine;

// 잡고있는 물건이 자연스럽게 뒤따라오도록
public class HoldPointFollower : MonoBehaviour
{
    [SerializeField] private Transform _targetCamera;
    [SerializeField] private float _smoothSpeed = 10f;
    [SerializeField] private Vector3 _offset;

    private Vector3 _targetPos;

    void Update()
    {
        // 카메라의 앞 방향 기준
        _targetPos = _targetCamera.transform.position +
                     (_targetCamera.transform.right * _offset.x) +
                     (_targetCamera.transform.up * _offset.y) +
                     (_targetCamera.transform.forward * _offset.z);

        // 위치 이동
        transform.position = Vector3.Lerp(transform.position, _targetPos, Time.deltaTime * _smoothSpeed);

        // 카메라 회전
        transform.rotation = Quaternion.Slerp(transform.rotation, _targetCamera.transform.rotation, Time.deltaTime * _smoothSpeed);
    }

}

using UnityEngine;

// 레이저 포인터용 라인 렌더러 설정
[RequireComponent(typeof(LineRenderer))]
public class LaserPointer : MonoBehaviour
{
    private LineRenderer _lineRenderer;
    [SerializeField] private float _maxDistance = 5f;
    [SerializeField] private LayerMask _interactableLayerMask;
    private bool _isActive = true;

    private Camera _cam;

    private void Awake()
    {
        _lineRenderer = GetComponent<LineRenderer>();
        _cam = Camera.main;

        _lineRenderer.positionCount = 2;
        _lineRenderer.startWidth = 0.01f;
        _lineRenderer.endWidth = 0.005f;

        _lineRenderer.startColor = Color.red;
        _lineRenderer.endColor = new Color(1, 0, 0, 0.2f);
    }

    private void LateUpdate()
    {
        bool shouldShow = _isActive;

        // GameManager가 연출 중이면 강제로 끔
        if (GameManager.Instance != null && GameManager.Instance.IsSequencePlaying)
        {
            shouldShow = false;
        }

        _lineRenderer.enabled = shouldShow;

        // 레이저를 꺼야 하는 상황이면 아래 로직(Raycast 등)을 실행하지 않음
        if (!shouldShow) return;

        Vector3 rayOrigin = _cam.transform.position;
        Vector3 rayDirection = _cam.transform.forward;
        Vector3 startPoint = rayOrigin + (_cam.transform.right * 0.1f) + (_cam.transform.up * -0.1f);

        _lineRenderer.SetPosition(0, startPoint + (rayDirection * 0.1f));

        RaycastHit hit;
        if(Physics.Raycast(rayOrigin, rayDirection, out hit, _maxDistance))
        {
            _lineRenderer.SetPosition(1, hit.point);

            if (((1 << hit.collider.gameObject.layer) & _interactableLayerMask.value) != 0)
            {
                _lineRenderer.startColor = Color.red; // 상호작용 가능 시 붉은색
            }
        }
        else
        {
            _lineRenderer.SetPosition(1, rayOrigin + (rayDirection * _maxDistance));
            _lineRenderer.startColor = Color.red;
        }

        //Debug.DrawRay(_cam.transform.position, _cam.transform.forward * _maxDistance, Color.white);
    }

    public void SetLaserActive(bool active)
    {
        _lineRenderer.enabled = active;
        _isActive = active;
    }

}

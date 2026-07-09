using UnityEngine;

// 플레이어 상호작용
public class PlayerInteraction : MonoBehaviour
{
    Camera _camera;
    float _interactDistance = 10f;
    private IInteractable _currentInteractable;

    // grab 관련
    [SerializeField] private LayerMask _interactableLayerMask;
    [SerializeField] private GameObject _grabbedObj;
    [SerializeField] Transform _holdPoint;

    // controller 관련
    [SerializeField] CharacterController _controller;

    // laser 관련
    [SerializeField] private LaserPointer _laser;

    private void Start()
    {
        _camera = Camera.main;
    }

    void Update()
    {
        // 앞에 있는 물건 판단하는 raycast용 함수
        HandleHover();

        // 퍼즐 집중 모드 일때 다른 입력 받지않고 return
        if (_controller.enabled == false)
        {
            _laser.SetLaserActive(false);

            if (_currentInteractable != null)
            {
            }

            if (Input.GetKeyDown(KeyCode.E))
            {
                if (_currentInteractable != null)
                {
                    _currentInteractable.Interact();
                }
            }
            return;
        }

        // 레이저 비활성화
        if (_laser != null)
        {
            // 물건을 잡고있지 않을때, 상호작용중인 퍼즐이 아닐때
            bool isGrabbing = _grabbedObj != null;
            _laser.SetLaserActive(!isGrabbing);
        }


        if (Input.GetKeyDown(KeyCode.E))
        {
            if (_grabbedObj != null)
            {
                PerformDrop();
                // 바닥에 내려놓을 때 플레이어가 튀는 현상 방지
                // 프레임 한턴 쉬기
                return;
            }

            if (_currentInteractable != null)
            {
                // 퍼즐 모드 방지
                if (_currentInteractable is MonoBehaviour mono && !mono.enabled)
                    return;

                _currentInteractable.Interact();

                // Grab 가능 오브젝트
                if (_currentInteractable is IGrabbable grabbable)
                {
                    PerformGrab(grabbable);
                }

            }
        }
    }

    void HandleHover()
    {
        RaycastHit hit;
        if (Physics.Raycast(_camera.transform.position, _camera.transform.forward, out hit, _interactDistance, _interactableLayerMask))
        {
            if (hit.collider.TryGetComponent<IInteractable>(out IInteractable interactable))
            {
                if (_currentInteractable != interactable)
                {
                    if (_currentInteractable != null)
                    {
                        _currentInteractable.OnHoverEnd();
                    }
                    _currentInteractable = interactable;
                    _currentInteractable.OnHoverStart();
                }

            }
            else
            {
                ClearInteractable();
            }
        }
        else
        {
            ClearInteractable();
        }
    }

    // grab 실행 및 grabbedObj에 추가
    private void PerformGrab(IGrabbable grabbable)
    {
        grabbable.Grab(_holdPoint);

        _grabbedObj = (grabbable as MonoBehaviour).gameObject;
    }

    // drop 실행 및 grabbedObj에서 삭제
    private void PerformDrop()
    {
        if (_grabbedObj.TryGetComponent<IGrabbable>(out IGrabbable grabbable))
        {
            grabbable.Drop();
        }
        _grabbedObj = null;
    }

    void ClearInteractable()
    {
        if (_currentInteractable != null)
        {
            _currentInteractable.OnHoverEnd();
            _currentInteractable = null;
        }
    }

}

using System.Collections;
using UnityEngine;

// 잡을수 있는 아이템
public class GrabableItem : MonoBehaviour , IGrabbable
{
    private Outline outline;
    private float _defaultOutlineWidth = 2f;

    private Rigidbody _rb;
    private Collider _collider;
    private Collider _playerCollider;

    private Transform _currentHoldPoint;

    public bool IsGrabbed { get; private set; }

    void Start()
    {
        outline = GetComponentInChildren<Outline>();
        _rb = GetComponent<Rigidbody>();
        _collider = GetComponent<Collider>();

        _playerCollider = GameObject.FindGameObjectWithTag("Player").GetComponent<Collider>();

        outline.enabled = true;
    }

    private void FixedUpdate()
    {
        if (IsGrabbed && _currentHoldPoint != null)
        {
            // 잡고있는 물건을 움직일때 속도 조정
            Vector3 direction = _currentHoldPoint.position - transform.position;
            float distance = direction.magnitude;

            Vector3 targetVelocity = direction * distance * 20f;

            float maxSpeed = 5f;
            _rb.linearVelocity = Vector3.ClampMagnitude(targetVelocity, maxSpeed);

            transform.rotation = Quaternion.Slerp(transform.rotation, _currentHoldPoint.rotation, Time.fixedDeltaTime * 10f);
        }
    }

    public void OnHoverStart()
    {
        outline.OutlineWidth = _defaultOutlineWidth;
    }

    public void OnHoverEnd()
    {
        outline.OutlineWidth = 0f;
    }

    public void Interact()
    {
    }

    public void Grab(Transform holdPoint)
    {
        IsGrabbed = true;
        _rb.useGravity = false; 
        _rb.isKinematic = false; 
        _rb.linearDamping = 10f;

        // 회전 방지
        _rb.constraints = RigidbodyConstraints.FreezeRotation;

        // 충돌 방지
        Physics.IgnoreCollision(_collider, _playerCollider, true);

        _currentHoldPoint = holdPoint;
        outline.OutlineWidth = 0f;
    }

    public void Drop()
    {
        IsGrabbed = false;
        _rb.useGravity = true;
        _rb.isKinematic = false;

        _rb.constraints = RigidbodyConstraints.FreezeRotation;

        _currentHoldPoint = null;
        StartCoroutine(ReEnableCollisionRoutine());
    }

    private IEnumerator ReEnableCollisionRoutine()
    {
        yield return new WaitForSeconds(0.5f);

        if(_collider != null && _playerCollider != null)
        {
            Physics.IgnoreCollision( _collider,_playerCollider, false);
        }
    }
}

using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

// 조각상 받침대 
public class StatuePed : MonoBehaviour
{
    [SerializeField] private Transform centerPoint;
    //[SerializeField] private Transform cameraPoint;
    [SerializeField] private CinemachineCamera pedVCam;

    Outline _outline;
    [SerializeField] private GameObject _statue;

    private void Start()
    {
        _outline = GetComponent<Outline>();
        _outline.OutlineWidth = 0f;
    }

    private void Update()
    {
        if (_statue != null && _statue.TryGetComponent<Collider>(out var col) && col.enabled)
        {
            _outline.OutlineWidth = 2f;
        }
    }

    // 조각상과 받침대 충돌시 받침대(그랩안되는 퍼즐로 변경)
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Statue"))
        {
            if (other.TryGetComponent<PuzzleElement>(out var puzzle) && puzzle.enabled)
            {
                return;
            }

            if (other.TryGetComponent<GrabableItem>(out var item))
            {
                item.Drop();
                Destroy(item);
            }

            other.transform.position = centerPoint.position;
            other.transform.rotation = centerPoint.rotation;
            _outline.OutlineWidth = 0f;

            if (other.TryGetComponent<Rigidbody>(out var rb))
                rb.isKinematic = true;

            other.gameObject.layer = LayerMask.NameToLayer("Interactable");

            if (other.TryGetComponent<PuzzleRotator>(out var rotator))
            {
                rotator.SyncRotation(centerPoint.rotation);
            }

            if (puzzle != null)
            {
                //puzzle.SetFocusPoint(cameraPoint);
                puzzle.enabled = true;
                puzzle.SetFocusCamera(pedVCam);
            }
        }
    }
}

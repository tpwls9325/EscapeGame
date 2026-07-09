using UnityEngine;
using System.Collections.Generic;

// 저울 접시위의 충돌 판정용
public class MyTriggerScale : MonoBehaviour
{
    [SerializeField] private List<Rigidbody> _validBodies = new List<Rigidbody>();

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Rigidbody>(out var rb) && other.GetComponent<ScaleItem>())
        {
            if (!_validBodies.Contains(rb))
            {
                _validBodies.Add(rb);

                if(other.TryGetComponent<GrabableItem>(out var item))
                {
                    if(!item.IsGrabbed)
                    {
                        other.transform.SetParent(transform);
                    }
                }
            }

        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<Rigidbody>(out var rb))
        {
            if (_validBodies.Contains(rb))
            {
                _validBodies.Remove(rb);

                if (other.transform.parent == transform)
                {
                    other.transform.SetParent(null);
                }
            }
        }
    }

    public int GetItemCount()
    {
        return _validBodies.Count;
    }

    public float GetTotalWeight()
    {
        float currentSum = 0f;
        foreach(var rb in _validBodies)
        {
            currentSum += rb.mass;
        }

        return currentSum;
    }
}

using UnityEngine;

// 플레이어가 조작가능한 원판(스폰 시작용)
public class LiquidTable : MonoBehaviour, IInteractable
{
    [SerializeField] private LiquidSpawner _targetSpawner;

    public void Interact()
    {
        if (_targetSpawner != null)
        {
            _targetSpawner.SetSpawning(true);
        }
    }

    public void OnHoverStart() { }
    public void OnHoverEnd() { }
}

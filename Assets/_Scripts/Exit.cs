using UnityEngine;

// 탈출구 문에 적용할 스크립트
public class Exit : MonoBehaviour, IInteractable
{
    [SerializeField] Outline _outline;

    private void Start()
    {
        _outline = GetComponent<Outline>();
        _outline.OutlineWidth = 0f;
    }

    public void Interact()
    {
        Debug.Log("게임 클리어!");
        GameManager.Instance.CompleteGame();
    }

    public void OnHoverStart()
    {
        _outline.OutlineWidth = 2f;
    }

    public void OnHoverEnd() 
    {
        _outline.OutlineWidth = 0f;
    }

}

using UnityEngine;

// 상호 작용 가능한 오브젝트의 인터페이스
public interface IInteractable
{
    void OnHoverStart();    // 시선이 닿았을때(아웃라인 켜기)
    void OnHoverEnd();      // 시선이 벗어났을때(아웃라인 끄기)
    void Interact();        // 키보드 e를 눌렀을 때
}

public interface IGrabbable : IInteractable
{
    void Grab(Transform holdPoint);
    void Drop();
}
using UnityEngine;

public class MyScaleBeamRotation : MonoBehaviour
{
    public MyScaleController controller; // 중앙 컨트롤러 참조
    public float maxRotationAngle = 30f; // 최대 기울기 각도
    public float smoothSpeed = 2f;       // 기울어지는 속도

    void Update()
    {
        // 컨트롤러의 balanceValue와 각도 계산
        float targetAngle = -controller.balanceValue * maxRotationAngle;

        // 회전 적용
        Quaternion targetRotation = Quaternion.Euler(0, 0, targetAngle);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, targetRotation, Time.deltaTime * smoothSpeed);
    }
}
using UnityEngine;

// 조각상 회전값 판정용
public class RotationChecker : MonoBehaviour
{
    // 정답 관련
    [SerializeField] private Vector3 _targetEulerAngle;      // 정답 각도
    [SerializeField] private float _angleTolerance = 5f;     // 오차 범위

    [SerializeField] private ParticleSystem sucessParticle;
    private bool _isCorrect = false;

    private PuzzleElement _element;

    private void Awake()
    {
        _element = GetComponent<PuzzleElement>();
    }

    private void Update()
    {
        bool isCorrect = IsAtTargetRotation();

        if(_element != null && _element.isActiveAndEnabled && _element.IsSolved != isCorrect)
        {
            _element.SetSolved(isCorrect);
            if (isCorrect)
            {
                TriggerFeedback();
            }
        }
    }

    // 정답 판정
    public bool IsAtTargetRotation()
    {
        float currentY = transform.localEulerAngles.y;
        float targetY = _targetEulerAngle.y;
        float angleDiff = Mathf.Abs(Mathf.DeltaAngle(currentY, targetY));

        return angleDiff < _angleTolerance;
    }

    // 파티클 이펙트 추가
    void TriggerFeedback()
    {
        if (sucessParticle != null)
        {
            sucessParticle.Play();
        }
    }
}

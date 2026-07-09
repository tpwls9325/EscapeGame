using UnityEngine;

public class Liquid : MonoBehaviour
{
    // Liquid 종류
    [SerializeField] private int _type;

    private Rigidbody _rigid;
    public int Type => _type;

    private void Awake()
    {
        _rigid = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        if(_rigid != null)
        {
            _rigid.isKinematic = true;              // 물리 법칙 적용X 상태로 속도 초기화
            _rigid.linearVelocity = Vector3.zero;
            _rigid.angularVelocity = Vector3.zero;
            _rigid.isKinematic = false;             // 물리 법칙 다시 적용
        }
    }

    private void Update()
    {
        // 일정 높이 이하로 떨어지면 자동으로 리턴
        if(transform.position.y < -10f)
        {
            ReturnToPool();
        }
    }

    // 오브젝트 풀로 리턴
    public void ReturnToPool()
    {
        LiquidPool.Instance.Return(_type,gameObject);
    }

    // 바닥에 닿았을 때 처리
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Floor"))
        {
            ReturnToPool();
        }
    }
}

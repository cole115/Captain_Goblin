using UnityEngine;

public class Unit : MonoBehaviour
{
    private bool isStopped = false;

    void Update()
    {
        // 멈춤 상태라면 더 이상 동작하지 않음
        if (isStopped) return;

        // 유닛의 이동 및 행동 로직 (예시: 앞으로 이동)
        transform.Translate(Vector3.forward * Time.deltaTime);
    }

    // 유닛 정지 메서드
    public void StopUnit()
    {
        isStopped = true;
        // Rigidbody가 있다면 물리적 이동도 멈추기
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.isKinematic = true; // 물리적 이동 멈추기
        }
    }

}

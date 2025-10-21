using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float normalSpeed = 5f;
    public float lowHPSpeed = 2f;
    private float currentSpeed;

    private Rigidbody rb;
    private CameraFollow cam;  // 카메라 스크립트 참조

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        cam = FindObjectOfType<CameraFollow>();
        currentSpeed = normalSpeed;
    }

    void Update()
    {
        // HP 비율 확인 → 이동 속도 조정
        float hpPercent = (float)GameManager.Instance.playerHP / GameManager.Instance.maxHP;
        currentSpeed = hpPercent <= 0.3f ? lowHPSpeed : normalSpeed;

        // 입력값 (WASD)
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        // 카메라 기준 방향 가져오기
        Vector3 camForward = cam.GetCameraForward();
        Vector3 camRight = cam.GetCameraRight();

        // 이동 벡터 = (카메라 앞 * W/S) + (카메라 오른쪽 * A/D)
        Vector3 move = (camForward * v + camRight * h).normalized * currentSpeed;

        // 이동 적용
        rb.MovePosition(transform.position + move * Time.deltaTime);

        // 이동 시 체력 소모 (초당 0.2HP 감소)
        if (move.magnitude > 0)
        {
            GameManager.Instance.ChangeHP(Time.deltaTime * 0.2);
        }

        // 👉 플레이어 시선도 이동 방향을 따라 회전하도록
        if (move != Vector3.zero)
        {
            /*
            Quaternion 구조체 (출처: https://docs.unity3d.com/kr/2020.3/ScriptReference/Quaternion.html)
                3차원 물리적 회전을 인코딩하는 데 사용되는 벡터를 나타냄. (Unity는 내부적으로 Quaternion을 사용하여 모든 회전을 나타냄)
                정적 함수
                - LookRotation(Vector3 forward): 지정된 앞, 위쪽 방향으로 회전 생성
                - Lerp(Quaternion a, Quaternion b, float t): 쿼터니언 a와 b 사이를 비율 t로 선형 보간(매개변수 t는 [0, 1] 범위로 고정)
                - Slerp(Quaternion a, Quaternion b, float t): 쿼터니언 a와 b 사이를 비율 t로 구면 선형 보간(매개변수 t는 [0, 1] 범위로 고정)
                    선형 보간: 평면 위의 두 지점을 선형으로 연결해서 두 지점 사이의 특정 위치를 파악
                    구면 선형 보간: 구면 위의 두 지점의 호의 거리를 선형적으로 보간해서 두 지점 사이의 특정 위치를 파악
            */
            Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
        }
    }
}

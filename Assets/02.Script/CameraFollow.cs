using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;       // 플레이어 (PlayerRoot)
    public float rotationSpeed = 3f;
    public float pitchMin = -10f;  // 카메라 아래 각도 제한
    public float pitchMax = 45f;   // 카메라 위 각도 제한

    private float pitch = 15f; // 세로 이동 (CameraPivot의 x값)
    private float yaw = 0f; // 가로 이동 (CameraPivot의 y값)

    [Header("줌 인/아웃")]
    public Transform cam;          // Main Camera 참조
    public float zoomSpeed = 5f;   // 스크롤 속도
    public float minZoom = 2f;     // 최소 거리
    public float maxZoom = 8f;    // 최대 거리
    private float currentZoom = 6f; // 현재 거리 (기본값)

    void LateUpdate()
    {
        if (target == null) return;

        // Pivot 위치 = 플레이어 위치
        transform.position = target.position;

        // 👉 마우스 우클릭 시 회전
        if (Input.GetMouseButton(1))
        {
            float mouseX = Input.GetAxis("Mouse X") * rotationSpeed;
            float mouseY = Input.GetAxis("Mouse Y") * rotationSpeed;

            yaw += mouseX;
            pitch -= mouseY;
            // Math.Clamp(value, min, max): value 값이 min 값 이하라면 min 값 출력, max 값 이상이라면 max 값 출력
            pitch = Mathf.Clamp(pitch, pitchMin, pitchMax);
        }

        // 마우스 스크롤 입력 (줌 인/아웃)
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            currentZoom -= scroll * zoomSpeed;
            currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
        }

        /*
        Quaternion 구조체 (출처: https://docs.unity3d.com/kr/2020.3/ScriptReference/Quaternion.html)
            3차원 물리적 회전을 인코딩하는 데 사용되는 벡터를 나타냄. (Unity는 내부적으로 Quaternion을 사용하여 모든 회전을 나타냄)
            정적 함수
            - Euler(float x, float y, float z)
                x축을 중심으로 x값만큼, y축을 중심으로 y값만큼, z축을 중심으로 z값만큼 하는 회전을 반환. (순서대로 적용)
        */
        // 회전 적용
        transform.rotation = Quaternion.Euler(pitch, yaw, 0);

        // 회전에 따른 카메라 위치 조정
        if (cam != null)
        {
            cam.localPosition = new Vector3(0, currentZoom/3f, -currentZoom);
        }
    }

    // 👉 카메라 방향 가져오기 (플레이어 이동에 사용)
    // 앞
    public Vector3 GetCameraForward()
    {
        Vector3 forward = transform.forward;
        forward.y = 0;
        return forward.normalized;
    }
    // 오른쪽
    public Vector3 GetCameraRight()
    {
        Vector3 right = transform.right;
        right.y = 0;
        return right.normalized;
    }
}

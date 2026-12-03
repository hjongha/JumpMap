using UnityEngine;

public class PlayerCameraController : MonoBehaviour
{
    [SerializeField] private Vector3 cameraOffset;

    private Camera cam;

    // 카메라 변수
    public float mouseSensitivity = 200f;
    private float yaw;
    private float pitch;

    void Start()
    {
        cam = Camera.main;
    }

    void LateUpdate()
    {
        HandleCamera();
    }

    private void HandleCamera()
    {
        //Quaternion playerRotation = playerTransform.rotation;
        //Vector3 rotatedOffset = playerRotation * cameraOffset;
        //cam.transform.position = playerTransform.position + rotatedOffset;
        //cam.transform.LookAt(playerTransform);

        // 마우스 입력
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // 카메라 회전값 누적
        yaw += mouseX;
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -35f, 60f);

        // 카메라 회전 적용
        cam.transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

        if (GameManager.Instance.PlayerTransform.position == null)
        {
            Debug.Log("Gamemanager of Player transform is null");
            return;
        }
        else
        {
            // 카메라 위치는 캐릭터 위치 기준 offset + 카메라 회전으로 보정
            cam.transform.position = GameManager.Instance.PlayerTransform.position + cam.transform.rotation * cameraOffset;
            cam.transform.LookAt(GameManager.Instance.PlayerTransform.position + Vector3.up * 1.5f);
        }
    }
}
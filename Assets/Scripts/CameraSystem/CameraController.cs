using UnityEngine;
using Cinemachine;

public class CameraController : MonoBehaviour
{
    [Header("移动设置")]
    public float moveSpeed = 10f;
    [Header("旋转设置")]
    public float rotationSpeed = 2f;
    public float tiltSpeed = 1f;
    [Header("俯仰角度限制")]
    public float maxTiltAngle = 65f;
    public float minTiltAngle = 30f;
    [Header("缩放设置")]
    public float zoomSpeed = 2f;
    public float minZoom = 5f;
    public float maxZoom = 20f;
    [Header("摄像机高度")]
    public float cameraHeight = 15f;
    [Header("移动范围限制")]
    public bool useMovementBoundary = true;
    public float minX = -50f;
    public float maxX = 50f;
    public float minZ = -50f;
    public float maxZ = 50f;

    private CinemachineVirtualCamera virtualCamera;
    private float currentTiltAngle;
    private float currentZoom;

    void Awake()
    {
        // 订阅相机聚焦事件
        EventManager.Instance.AddListener<Vector3>("CameraFocus", FocusOnTarget);
    }
    
    void Start()
    {
        virtualCamera = GetComponent<CinemachineVirtualCamera>();
        SetCameraHeight();
        SetFixed45DegreeAngle();
        currentTiltAngle = 45f; // 初始角度
        currentZoom = maxZoom; // 初始设定为最大缩放值
        virtualCamera.m_Lens.FieldOfView = currentZoom;
    }
    
    void OnDestroy()
    {
        // 取消订阅相机聚焦事件，避免内存泄漏
        EventManager.Instance.RemoveListener<Vector3>("CameraFocus", FocusOnTarget);
    }

    void Update()
    {
        HandleCameraMovement();
        HandleCameraRotation();
        HandleCameraZoom();
    }

    void SetCameraHeight()
    {
        // 设定摄像机的Y轴高度
        Vector3 position = transform.position;
        position.y = cameraHeight;
        transform.position = position;
    }

    void SetFixed45DegreeAngle()
    {
        transform.rotation = Quaternion.Euler(45f, 45f, 0f);
        virtualCamera.Follow = null;
    }

    void HandleCameraMovement()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 inputDirection = new Vector3(horizontal, 0f, vertical).normalized;

        // 将输入方向转换为摄像机朝向的方向
        Vector3 moveDirection = transform.forward * inputDirection.z + transform.right * inputDirection.x;
        moveDirection.y = 0; // 保持水平移动

        Vector3 newPosition = transform.position + moveDirection * moveSpeed * Time.deltaTime;

        // 应用移动范围限制
        if (useMovementBoundary)
        {
            newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);
            newPosition.z = Mathf.Clamp(newPosition.z, minZ, maxZ);
        }

        // 保持Y轴高度不变
        newPosition.y = cameraHeight;
        transform.position = newPosition;
    }

    void HandleCameraRotation()
    {
        if (Input.GetMouseButton(1)) // 鼠标右键按下
        {
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

            // 水平旋转（绕Y轴）
            transform.RotateAround(transform.position, Vector3.up, mouseX * rotationSpeed);

            // 俯仰控制（上下移动）
            currentTiltAngle -= mouseY * tiltSpeed;
            currentTiltAngle = Mathf.Clamp(currentTiltAngle, minTiltAngle, maxTiltAngle);

            // 应用旋转，保持固定的俯仰角度
            Vector3 currentEuler = transform.eulerAngles;
            transform.rotation = Quaternion.Euler(currentTiltAngle, currentEuler.y, 0f);
        }
    }

    void HandleCameraZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            // 调整透视摄像机的FOV来实现缩放
            currentZoom -= scroll * zoomSpeed;
            currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
            virtualCamera.m_Lens.FieldOfView = currentZoom;
        }
    }
    
    /// <summary>
    /// 聚焦到目标位置
    /// </summary>
    /// <param name="targetPosition">目标世界坐标</param>
    public void FocusOnTarget(Vector3 targetPosition)
    {
        Vector3 newPosition = CalculateFocusPosition(targetPosition);
        transform.position = newPosition;
    }
    
    /// <summary>
    /// 计算聚焦位置
    /// </summary>
    private Vector3 CalculateFocusPosition(Vector3 targetPosition)
    {
        Vector3 newPosition = targetPosition;
        newPosition.y = cameraHeight; // 保持摄像机高度
        
        // 应用移动范围限制
        if (useMovementBoundary)
        {
            newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);
            newPosition.z = Mathf.Clamp(newPosition.z, minZ, maxZ);
        }
        
        return newPosition;
    }

    // 在Inspector中可视化移动范围
    void OnDrawGizmosSelected()
    {
        if (useMovementBoundary)
        {
            Gizmos.color = Color.green;
            Vector3 center = new Vector3((minX + maxX) * 0.5f, cameraHeight, (minZ + maxZ) * 0.5f);
            Vector3 size = new Vector3(maxX - minX, 0.1f, maxZ - minZ);
            Gizmos.DrawWireCube(center, size);
        }
    }
}
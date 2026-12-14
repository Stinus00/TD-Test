using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMove : MonoBehaviour
{
    public InputActionAsset InputActions;

    private InputAction m_moveAction;
    private InputAction m_sprintAction;
    private InputAction m_zoomAction;
    private InputAction m_dragAction;

    private Vector2 m_moveAmt;
    private Vector2 m_zoomAmt;

    private bool isDragging = false;
    private Vector3 lastMousePosition;

    public float moveSpeed = 0.1f;
    public float sprintSpeed = 0.2f;
    public float zoomSpeed = 0.1f;

    public float minZoom = 1.0f;
    public float maxZoom = 10.0f;

    Camera cam;

    private void OnEnable()
    {
        m_moveAction.Enable();
        m_sprintAction.Enable();
        m_zoomAction.Enable();
    }

    private void OnDisable()
    {
        m_moveAction.Disable();
        m_sprintAction.Disable();
        m_zoomAction.Disable();
    }

    void Awake()
    {
        m_moveAction = InputActions.FindAction("Move");
        m_sprintAction = InputActions.FindAction("Sprint");
        m_zoomAction = InputActions.FindAction("Zoom");
        m_dragAction = InputActions.FindAction("Drag");

        cam = this.GetComponent<Camera>();
    }

    void Update()
    {
        // Initialize movement and zoom amounts
        m_moveAmt = m_moveAction.ReadValue<Vector2>();
        m_zoomAmt = m_zoomAction.ReadValue<Vector2>();

        // Check for dragging input
        if (m_dragAction.WasPressedThisFrame())
        {
            isDragging = true;
            lastMousePosition = Mouse.current.position.ReadValue();
        }
        else if (m_dragAction.WasReleasedThisFrame())
        {
            isDragging = false;
        }

        // Move or sprint based on input
        if (m_sprintAction.IsPressed())
        {
            Sprint();
        }
        else
        {
            Move();
        }

        // Handle zooming and dragging
        Zoom();
        Dragging();
    }

    void Move()
    {
        transform.Translate(new Vector3(m_moveAmt.x, m_moveAmt.y, 0) * moveSpeed * Time.deltaTime);
    }

    void Sprint()
    {
        transform.Translate(new Vector3(m_moveAmt.x, m_moveAmt.y, 0) * sprintSpeed * Time.deltaTime);
    }

    void Zoom()
    {
        if(cam == null) return;
        if (cam.orthographicSize <= minZoom && m_zoomAmt.y > 0) { cam.orthographicSize = minZoom; Debug.Log("Zoomed in"); return; }
        if (cam.orthographicSize >= maxZoom && m_zoomAmt.y < 0) { cam.orthographicSize = maxZoom; Debug.Log("Zoomed out"); return; }
        cam.orthographicSize -= m_zoomAmt.y * zoomSpeed * Time.deltaTime;
    }

    void Dragging()
    {
        if(isDragging)
        {
            float camSize = cam.orthographicSize * 0.5f; // Adjust this factor to control drag sensitivity based on zoom level

            Vector3 currentMousePosition = Mouse.current.position.ReadValue();

            Vector3 mouseDelta = currentMousePosition - lastMousePosition;
            transform.Translate(-mouseDelta.x * moveSpeed * Time.deltaTime * camSize, -mouseDelta.y * moveSpeed * Time.deltaTime * camSize, 0);
            lastMousePosition = currentMousePosition;
        }
    }
}

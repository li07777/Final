using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(CharacterController))]
public class BabyLevel1Player : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3.5f;
    public float mouseSensitivity = 0.12f;
    public float gravity = -20f;
    public Transform cameraPivot;

    private CharacterController controller;
    private float cameraPitch;
    private float verticalSpeed;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cameraPivot == null && Camera.main != null) cameraPivot = Camera.main.transform;
    }

    private void Start()
    {
        LockCursor(true);
    }

    private void Update()
    {
        if (BabyLevel1Game.Instance != null && BabyLevel1Game.Instance.IsComplete)
        {
            LockCursor(false);
            return;
        }
        if (PressedEscape()) LockCursor(false);
        if (PressedMouseLeft()) LockCursor(true);
        if (Cursor.lockState != CursorLockMode.Locked) return;

        Vector2 move = ReadMove();
        Vector3 horizontal = transform.right * move.x + transform.forward * move.y;
        if (horizontal.sqrMagnitude > 1f) horizontal.Normalize();

        if (controller.isGrounded && verticalSpeed < 0f) verticalSpeed = -2f;
        verticalSpeed += gravity * Time.deltaTime;
        controller.Move((horizontal * moveSpeed + Vector3.up * verticalSpeed) * Time.deltaTime);

        Vector2 delta = ReadMouseDelta();
        transform.Rotate(Vector3.up, delta.x * mouseSensitivity);
        cameraPitch = Mathf.Clamp(cameraPitch - delta.y * mouseSensitivity, -80f, 80f);
        if (cameraPivot != null) cameraPivot.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    private static void LockCursor(bool value)
    {
        Cursor.lockState = value ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !value;
    }

    private static Vector2 ReadMove()
    {
#if ENABLE_INPUT_SYSTEM
        var k = Keyboard.current;
        if (k == null) return Vector2.zero;
        float x = (k.dKey.isPressed ? 1f : 0f) - (k.aKey.isPressed ? 1f : 0f);
        float y = (k.wKey.isPressed ? 1f : 0f) - (k.sKey.isPressed ? 1f : 0f);
        return new Vector2(x, y);
#else
        return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#endif
    }

    private static Vector2 ReadMouseDelta()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null ? Mouse.current.delta.ReadValue() : Vector2.zero;
#else
        return new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 12f;
#endif
    }

    private static bool PressedEscape()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    private static bool PressedMouseLeft()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
        return Input.GetMouseButtonDown(0);
#endif
    }
}

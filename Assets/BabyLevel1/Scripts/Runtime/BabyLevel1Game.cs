using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class BabyLevel1Game : MonoBehaviour
{
    public static BabyLevel1Game Instance { get; private set; }

    [Header("References")]
    public Camera playerCamera;
    public GameObject heldBottle;
    public float interactionDistance = 3f;

    public bool HasBottle { get; private set; }
    public bool IsComplete { get; private set; }

    private string currentPrompt = "";
    private GUIStyle titleStyle;
    private GUIStyle bodyStyle;
    private GUIStyle centerStyle;

    private void Awake()
    {
        Instance = this;
        if (playerCamera == null) playerCamera = Camera.main;
        if (heldBottle != null) heldBottle.SetActive(false);
    }

    private void Update()
    {
        if (IsComplete || playerCamera == null) return;
        currentPrompt = "";
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance, ~0, QueryTriggerInteraction.Collide))
        {
            BabyLevel1Interactable interactable = hit.collider.GetComponentInParent<BabyLevel1Interactable>();
            if (interactable != null)
            {
                currentPrompt = interactable.Prompt(HasBottle);
                if (PressedE()) interactable.Interact(this);
            }
        }
    }

    public void PickUpBottle()
    {
        HasBottle = true;
        if (heldBottle != null) heldBottle.SetActive(true);
        Debug.Log("[Baby Level 1] Bottle picked up");
    }

    public void FeedBaby()
    {
        IsComplete = true;
        currentPrompt = "";
        Debug.Log("[Baby Level 1] Baby fed. Level complete!");
    }

    private static bool PressedE()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    private void OnGUI()
    {
        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 23, fontStyle = FontStyle.Bold };
            titleStyle.normal.textColor = Color.white;
            bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = 18 };
            bodyStyle.normal.textColor = Color.white;
            centerStyle = new GUIStyle(titleStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 30 };
        }
        // Immediate-mode UI keeps this sample independent of TextMeshPro and font assets.
        GUI.Box(new Rect(12, 12, 420, 85), "");
        GUI.Label(new Rect(25, 20, 400, 30), "LEVEL 1 - Baby Care", titleStyle);
        GUI.Label(new Rect(25, 54, 395, 28), IsComplete ? "Task complete!" : HasBottle ? "Task: Feed the baby" : "Task: Find the milk bottle", bodyStyle);

        if (!IsComplete)
        {
            GUI.Label(new Rect(Screen.width / 2f - 10, Screen.height / 2f - 18, 30, 35), "+", titleStyle);
            if (!string.IsNullOrEmpty(currentPrompt))
            {
                GUI.Box(new Rect(Screen.width / 2f - 230, Screen.height - 96, 460, 50), "");
                GUI.Label(new Rect(Screen.width / 2f - 218, Screen.height - 87, 444, 36), currentPrompt, bodyStyle);
            }
            GUI.Label(new Rect(20, Screen.height - 40, 700, 30), "WASD move  |  Mouse look  |  E interact  |  Esc unlock cursor", bodyStyle);
        }
        else
        {
            GUI.Box(new Rect(Screen.width / 2f - 250, Screen.height / 2f - 90, 500, 180), "");
            GUI.Label(new Rect(Screen.width / 2f - 245, Screen.height / 2f - 57, 490, 65), "LEVEL 1 COMPLETE!", centerStyle);
            GUI.Label(new Rect(Screen.width / 2f - 215, Screen.height / 2f + 25, 440, 30), "You successfully fed the baby!", bodyStyle);
        }
    }
}

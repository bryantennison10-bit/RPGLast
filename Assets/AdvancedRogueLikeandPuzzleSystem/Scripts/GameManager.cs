using UnityEngine;
using UnityEngine.InputSystem;

namespace AdvancedRogueLikeandPuzzleSystem
{
    public class GameManager : MonoBehaviour
    {
        public ControllerType controllerType;
        public static GameManager Instance;

        [Header("PC Control Settings: (Ignore here if you select Mobile Controller Type)")]
        public KeyCode Keycode_Interact;
        public KeyCode Keycode_Sprint;
        public KeyCode Keycode_Jump;
        public KeyCode Keycode_Using_Potion_Heal;
        public KeyCode Keycode_Using_Potion_Mana;
        public GameObject MainCamera;

        [HideInInspector]
        public InputAction moveAction;
        [HideInInspector]
        public InputAction sprintAction;
        [HideInInspector]
        public InputAction jumpAction;
        [HideInInspector]
        public InputAction interactAction;
        [HideInInspector]
        public InputAction mouseAction;
        [HideInInspector]
        public InputAction mouseRightAction;
        [HideInInspector]
        public InputAction escapeAction;
        [HideInInspector]
        public InputAction usingHealPotionAction;
        [HideInInspector]
        public InputAction usingManaPotionAction;

        public void Awake()
        {
            Instance = this;

            moveAction = new InputAction(type: InputActionType.Value, binding: "<Gamepad>/leftStick");
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            moveAction.Enable();

            mouseAction = new InputAction(type: InputActionType.Button);
            mouseAction.AddBinding("<Mouse>/leftButton");
            mouseAction.AddBinding("<Touchscreen>/primaryTouch/press");
            mouseAction.Enable();

            mouseRightAction = new InputAction(type: InputActionType.Button);
            mouseRightAction.AddBinding("<Mouse>/rightButton");
            mouseRightAction.Enable();

            escapeAction = new UnityEngine.InputSystem.InputAction(type: UnityEngine.InputSystem.InputActionType.Button, binding: "<Keyboard>/escape");
            escapeAction.Enable();

            interactAction = new UnityEngine.InputSystem.InputAction(type: UnityEngine.InputSystem.InputActionType.Button, binding: "<Keyboard>/" + Keycode_Interact.ToString());
            interactAction.Enable();

            sprintAction = new UnityEngine.InputSystem.InputAction(type: UnityEngine.InputSystem.InputActionType.Button, binding: "<Keyboard>/" + Keycode_Sprint.ToString());
            sprintAction.Enable();

            jumpAction = new UnityEngine.InputSystem.InputAction(type: UnityEngine.InputSystem.InputActionType.Button, binding: "<Keyboard>/" + Keycode_Jump.ToString());
            jumpAction.Enable();

            usingHealPotionAction = new UnityEngine.InputSystem.InputAction(type: UnityEngine.InputSystem.InputActionType.Button, binding: "<Keyboard>/" + Keycode_Using_Potion_Heal.ToString().Replace("Alpha",""));
            usingHealPotionAction.Enable();

            usingManaPotionAction = new UnityEngine.InputSystem.InputAction(type: UnityEngine.InputSystem.InputActionType.Button, binding: "<Keyboard>/" + Keycode_Using_Potion_Mana.ToString().Replace("Alpha", ""));
            usingManaPotionAction.Enable();
        }

        private void Start()
        {
            Time.timeScale = 1;

            if (controllerType == ControllerType.KeyboardMouse)
            {
                GameCanvas_Controller.instance.Configure_For_PCConsole();
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
            }
            else if (controllerType == ControllerType.Mobile)
            {
                GameCanvas_Controller.instance.Configure_For_Mobile();
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.Confined;
            }
        }
    }

    public enum ControllerType
    {
        KeyboardMouse,
        Mobile
    }
}
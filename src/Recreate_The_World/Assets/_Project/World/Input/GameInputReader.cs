using System;
using Game.Core.Interfaces;
using Game.Core.Managers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Game.World.Input
{
    ///
    /// Triển khai IInputReader ở tầng Unity từ IA_GameInput.inputactions.
    /// Quản lý chuyển đổi độc quyền giữa 4 Action Maps (Gameplay, UI, Dialogue, Spectator)
    /// và chặn click xuyên UI khi người chơi bấm Attack.
    ///
    public sealed class GameInputReader : MonoBehaviour, IInputReader
    {
        [Tooltip(
            "Asset IA_GameInput.inputactions gồm 4 Action Maps: Gameplay, UI, Dialogue, Spectator."
        )]
        [SerializeField]
        private InputActionAsset _inputActions;

        private InputActionMap _gameplayMap;
        private InputActionMap _uiMap;
        private InputActionMap _dialogueMap;
        private InputActionMap _spectatorMap;

        private InputAction _moveAction;
        private InputAction _aimAction;
        private InputAction _attackAction;
        private InputAction _dashAction;
        private InputAction _skill1Action;
        private InputAction _skill2Action;
        private InputAction _skill3Action;
        private InputAction _quickSlot1Action;
        private InputAction _quickSlot2Action;
        private InputAction _interactAction;
        private InputAction _pauseAction;

        private InputAction _uiSubmitAction;
        private InputAction _uiCancelAction;

        private InputAction _dialogueAdvanceAction;
        private InputAction _dialogueSkipAction;
        private InputAction _dialogueCancelAction;

        private InputAction _spectatorPrevAction;
        private InputAction _spectatorNextAction;
        private InputAction _spectatorPauseAction;

        private bool _isPointerOverUi;

        public float MoveX { get; private set; }
        public float MoveY { get; private set; }
        public float AimScreenX { get; private set; }
        public float AimScreenY { get; private set; }
        public bool IsGameplayInputEnabled => _gameplayMap != null && _gameplayMap.enabled;

        public event Action OnAttackPressed;
        public event Action OnDashPressed;
        public event Action<int> OnSkillPressed;
        public event Action<int> OnQuickSlotPressed;
        public event Action OnInteractPressed;
        public event Action OnPausePressed;

        public event Action OnUiSubmitPressed;
        public event Action OnUiCancelPressed;

        public event Action OnDialogueAdvancePressed;
        public event Action OnDialogueSkipPressed;
        public event Action OnDialogueCancelPressed;

        public event Action OnSpectatorPrevPressed;
        public event Action OnSpectatorNextPressed;
        public event Action OnSpectatorPausePressed;

        private void Awake()
        {
            if (_inputActions == null)
            {
                Debug.LogError("[GameInputReader] Chưa gán IA_GameInput.inputactions.");
                return;
            }

            _gameplayMap = _inputActions.FindActionMap("Gameplay", throwIfNotFound: true);
            _uiMap = _inputActions.FindActionMap("UI", throwIfNotFound: true);
            _dialogueMap = _inputActions.FindActionMap("Dialogue", throwIfNotFound: true);
            _spectatorMap = _inputActions.FindActionMap("Spectator", throwIfNotFound: true);

            _moveAction = _gameplayMap.FindAction("Move", throwIfNotFound: true);
            _aimAction = _gameplayMap.FindAction("Aim", throwIfNotFound: true);
            _attackAction = _gameplayMap.FindAction("Attack", throwIfNotFound: true);
            _dashAction = _gameplayMap.FindAction("Dash", throwIfNotFound: true);
            _skill1Action = _gameplayMap.FindAction("Skill1", throwIfNotFound: true);
            _skill2Action = _gameplayMap.FindAction("Skill2", throwIfNotFound: true);
            _skill3Action = _gameplayMap.FindAction("Skill3", throwIfNotFound: true);
            _quickSlot1Action = _gameplayMap.FindAction("QuickSlot1", throwIfNotFound: true);
            _quickSlot2Action = _gameplayMap.FindAction("QuickSlot2", throwIfNotFound: true);
            _interactAction = _gameplayMap.FindAction("Interact", throwIfNotFound: true);
            _pauseAction = _gameplayMap.FindAction("Pause", throwIfNotFound: true);

            _uiSubmitAction = _uiMap.FindAction("Submit", throwIfNotFound: true);
            _uiCancelAction = _uiMap.FindAction("Cancel", throwIfNotFound: true);

            _dialogueAdvanceAction = _dialogueMap.FindAction("Advance", throwIfNotFound: true);
            _dialogueSkipAction = _dialogueMap.FindAction("Skip", throwIfNotFound: true);
            _dialogueCancelAction = _dialogueMap.FindAction("Cancel", throwIfNotFound: true);

            _spectatorPrevAction = _spectatorMap.FindAction("PrevTeammate", throwIfNotFound: true);
            _spectatorNextAction = _spectatorMap.FindAction("NextTeammate", throwIfNotFound: true);
            _spectatorPauseAction = _spectatorMap.FindAction("Pause", throwIfNotFound: true);
        }

        private void Update()
        {
            _isPointerOverUi =
                EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }

        private void OnEnable()
        {
            if (_gameplayMap == null)
            {
                return;
            }

            _moveAction.performed += HandleMove;
            _moveAction.canceled += HandleMove;
            _aimAction.performed += HandleAim;
            _attackAction.performed += HandleAttack;
            _dashAction.performed += HandleDash;
            _skill1Action.performed += HandleSkill1;
            _skill2Action.performed += HandleSkill2;
            _skill3Action.performed += HandleSkill3;
            _quickSlot1Action.performed += HandleQuickSlot1;
            _quickSlot2Action.performed += HandleQuickSlot2;
            _interactAction.performed += HandleInteract;
            _pauseAction.performed += HandlePause;

            _uiSubmitAction.performed += HandleUiSubmit;
            _uiCancelAction.performed += HandleUiCancel;

            _dialogueAdvanceAction.performed += HandleDialogueAdvance;
            _dialogueSkipAction.performed += HandleDialogueSkip;
            _dialogueCancelAction.performed += HandleDialogueCancel;

            _spectatorPrevAction.performed += HandleSpectatorPrev;
            _spectatorNextAction.performed += HandleSpectatorNext;
            _spectatorPauseAction.performed += HandleSpectatorPause;

            GameManager.Instance?.RegisterInputReader(this);
            EnableGameplayInput();
        }

        private void OnDisable()
        {
            if (_gameplayMap == null)
            {
                return;
            }

            _moveAction.performed -= HandleMove;
            _moveAction.canceled -= HandleMove;
            _aimAction.performed -= HandleAim;
            _attackAction.performed -= HandleAttack;
            _dashAction.performed -= HandleDash;
            _skill1Action.performed -= HandleSkill1;
            _skill2Action.performed -= HandleSkill2;
            _skill3Action.performed -= HandleSkill3;
            _quickSlot1Action.performed -= HandleQuickSlot1;
            _quickSlot2Action.performed -= HandleQuickSlot2;
            _interactAction.performed -= HandleInteract;
            _pauseAction.performed -= HandlePause;

            _uiSubmitAction.performed -= HandleUiSubmit;
            _uiCancelAction.performed -= HandleUiCancel;

            _dialogueAdvanceAction.performed -= HandleDialogueAdvance;
            _dialogueSkipAction.performed -= HandleDialogueSkip;
            _dialogueCancelAction.performed -= HandleDialogueCancel;

            _spectatorPrevAction.performed -= HandleSpectatorPrev;
            _spectatorNextAction.performed -= HandleSpectatorNext;
            _spectatorPauseAction.performed -= HandleSpectatorPause;

            DisableAllMaps();

            if (
                GameManager.Instance != null
                && ReferenceEquals(GameManager.Instance.InputReader, this)
            )
            {
                GameManager.Instance.RegisterInputReader(null);
            }
        }

        /// Bật độc quyền Action Map Gameplay và tắt 3 map còn lại.
        public void EnableGameplayInput()
        {
            DisableAllMaps();
            _gameplayMap?.Enable();
        }

        /// Bật độc quyền Action Map UI và tắt 3 map còn lại.
        public void EnableUiInput()
        {
            DisableAllMaps();
            _uiMap?.Enable();
        }

        /// Bật độc quyền Action Map Dialogue và tắt 3 map còn lại.
        public void EnableDialogueInput()
        {
            DisableAllMaps();
            _dialogueMap?.Enable();
        }

        /// Bật độc quyền Action Map Spectator và tắt 3 map còn lại.
        public void EnableSpectatorInput()
        {
            DisableAllMaps();
            _spectatorMap?.Enable();
        }

        ///
        /// Tính vector hướng Aim chuẩn hóa từ vị trí nhân vật tới con trỏ chuột trong thế giới 2D.
        ///
        public Vector2 GetAimDirection(Vector2 originWorldPosition, UnityEngine.Camera targetCamera)
        {
            if (targetCamera == null)
            {
                return Vector2.right;
            }

            Vector3 mouseWorld = targetCamera.ScreenToWorldPoint(
                new Vector3(AimScreenX, AimScreenY, Mathf.Abs(targetCamera.transform.position.z))
            );
            Vector2 delta = (Vector2)mouseWorld - originWorldPosition;
            return delta.sqrMagnitude > 0.0001f ? delta.normalized : Vector2.right;
        }

        private void DisableAllMaps()
        {
            MoveX = 0f;
            MoveY = 0f;
            _gameplayMap?.Disable();
            _uiMap?.Disable();
            _dialogueMap?.Disable();
            _spectatorMap?.Disable();
        }

        private void HandleMove(InputAction.CallbackContext context)
        {
            Vector2 value = context.ReadValue<Vector2>();
            MoveX = value.x;
            MoveY = value.y;
        }

        private void HandleAim(InputAction.CallbackContext context)
        {
            Vector2 value = context.ReadValue<Vector2>();
            AimScreenX = value.x;
            AimScreenY = value.y;
        }

        private void HandleAttack(InputAction.CallbackContext context)
        {
            if (_isPointerOverUi)
            {
                return;
            }

            OnAttackPressed?.Invoke();
        }

        private void HandleDash(InputAction.CallbackContext context) => OnDashPressed?.Invoke();

        private void HandleSkill1(InputAction.CallbackContext context) => OnSkillPressed?.Invoke(1);

        private void HandleSkill2(InputAction.CallbackContext context) => OnSkillPressed?.Invoke(2);

        private void HandleSkill3(InputAction.CallbackContext context) => OnSkillPressed?.Invoke(3);

        private void HandleQuickSlot1(InputAction.CallbackContext context) =>
            OnQuickSlotPressed?.Invoke(1);

        private void HandleQuickSlot2(InputAction.CallbackContext context) =>
            OnQuickSlotPressed?.Invoke(2);

        private void HandleInteract(InputAction.CallbackContext context) =>
            OnInteractPressed?.Invoke();

        private void HandlePause(InputAction.CallbackContext context) => OnPausePressed?.Invoke();

        private void HandleUiSubmit(InputAction.CallbackContext context) =>
            OnUiSubmitPressed?.Invoke();

        private void HandleUiCancel(InputAction.CallbackContext context) =>
            OnUiCancelPressed?.Invoke();

        private void HandleDialogueAdvance(InputAction.CallbackContext context) =>
            OnDialogueAdvancePressed?.Invoke();

        private void HandleDialogueSkip(InputAction.CallbackContext context) =>
            OnDialogueSkipPressed?.Invoke();

        private void HandleDialogueCancel(InputAction.CallbackContext context) =>
            OnDialogueCancelPressed?.Invoke();

        private void HandleSpectatorPrev(InputAction.CallbackContext context) =>
            OnSpectatorPrevPressed?.Invoke();

        private void HandleSpectatorNext(InputAction.CallbackContext context) =>
            OnSpectatorNextPressed?.Invoke();

        private void HandleSpectatorPause(InputAction.CallbackContext context) =>
            OnSpectatorPausePressed?.Invoke();
    }
}

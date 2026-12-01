using UnityEngine;
using UnityEngine.InputSystem;

namespace DreamBox
{
    [CreateAssetMenu(fileName = "InputReaderSO", menuName = "DreamBox/Input Reader", order = 0)]
    public class InputReaderSO : ScriptableObject, PlayerControls.IGameActions
    {
        // Controls object
        private PlayerControls _playerControls;

        public Vector2EventChannelSO MoveEvent;
        public EmptyEventChannelSO JumpEvent;
        public EmptyEventChannelSO JumpReleaseEvent;

        public EmptyEventChannelSO AttackEvent;
        public EmptyEventChannelSO AttackReleaseEvent;
        public EmptyEventChannelSO InteractEvent;
        public EmptyEventChannelSO InteractReleaseEvent;

        private void OnEnable()
        {
            if (_playerControls == null)
            {
                _playerControls = new PlayerControls();
                _playerControls.Game.SetCallbacks(this);
            }
            _playerControls.Game.Enable();
        }

        private void OnDisable()
        {
            if (_playerControls != null)
            {
                _playerControls.Game.Disable();
                _playerControls.Disable();
                _playerControls = null;
            }
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            Vector2 move = context.ReadValue<Vector2>();
            MoveEvent.RaiseEvent(move);
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            /*Debug.Log("---------");
            Debug.Log("OnJump: ");
            Debug.Log("Started: "+context.started);
            Debug.Log("Canceled: "+context.canceled);
            Debug.Log("Performed: "+context.performed);
            Debug.Log("Action was pressed this frame: "+context.action.WasPressedThisFrame());
            Debug.Log("Action was released this frame: "+context.action.WasReleasedThisFrame());
            Debug.Log("---------");*/
            if (context.action.WasPressedThisFrame())
            {
                Debug.Log("Input: Jump event");
                JumpEvent.RaiseEvent();
            }
            else if (context.action.WasReleasedThisFrame())
            {
                JumpReleaseEvent.RaiseEvent();
            }

        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            Debug.Log("---------");
            Debug.Log("OnAttack: ");
            Debug.Log("Started: "+context.started);
            Debug.Log("Canceled: "+context.canceled);
            Debug.Log("Performed: "+context.performed);
            Debug.Log("Action was pressed this frame: "+context.action.WasPressedThisFrame());
            Debug.Log("Action was released this frame: "+context.action.WasReleasedThisFrame());
            Debug.Log("---------");
            if (context.action.WasPressedThisFrame())
            {
                AttackEvent.RaiseEvent();
            }
            else if (context.action.WasReleasedThisFrame())
            {
                AttackReleaseEvent.RaiseEvent();
            }

        }

        public void OnInteract(InputAction.CallbackContext context)
        {
            /*Debug.Log("---------");
            Debug.Log("OnInteract: ");
            Debug.Log("Started: "+context.started);
            Debug.Log("Canceled: "+context.canceled);
            Debug.Log("Performed: "+context.performed);
            Debug.Log("Action was pressed this frame: "+context.action.WasPressedThisFrame());
            Debug.Log("Action was released this frame: "+context.action.WasReleasedThisFrame());
            Debug.Log("---------");*/
            if (context.action.WasPressedThisFrame())
            {
                InteractEvent.RaiseEvent();
            }
            else if (context.action.WasReleasedThisFrame())
            {
                InteractReleaseEvent.RaiseEvent();
            }

        }


        public void OnPauseGame(InputAction.CallbackContext context)
        {
            if (context.phase == InputActionPhase.Performed)
            {
                //SetUI();
                Debug.Log("OnPauseGame");
                //PauseGameEvent?.RaiseEvent();
            }
        }
    }
}


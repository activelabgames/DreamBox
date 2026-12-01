using UnityEngine;

namespace DreamBox
{
    public class DreamMachineController : MonoBehaviour
    {
        //Raised events
        [SerializeField]
        private EmptyEventChannelSO lightSceneEvent;
        // Handled events
        [SerializeField]
        private EmptyEventChannelSO interactEvent;
        [SerializeField]
        private EmptyEventChannelSO interactReleaseEvent;
        [SerializeField]
        private BoolEventChannelSO lightSceneAvailableEvent;
        [SerializeField]
        private StringEventChannelSO dreamMachineMessageEvent;

        // Running variables
        [SerializeField]
        private bool _canInteract = false;
        [SerializeField]
        private bool _lightSceneAvailable = true;

        // Other
        [SerializeField]
        private Animator animator;

        [SerializeField]
        private PlayerDataSO playerData;
        [SerializeField]
        private GameParametersSO gameParameters;
        [SerializeField]
        private GameObject dreamMachineTMP;


        private void OnEnable()
        {
            if (interactEvent != null)
            {
                interactEvent.OnEventRaised += InteractMachine;
            }
            if (interactReleaseEvent != null)
            {
                interactReleaseEvent.OnEventRaised += InteractReleaseMachine;
            }
            if (lightSceneEvent != null)
            {
                interactReleaseEvent.OnEventRaised += InteractReleaseMachine;
            }
            if (lightSceneAvailableEvent != null)
            {
                lightSceneAvailableEvent.OnEventRaised += HandleLightSceneAvailable;
            }
            animator?.SetBool("Interact", false);
            HideMessage();
        }

        private void OnDisable()
        {
            if (interactEvent != null)
            {
                interactEvent.OnEventRaised -= InteractMachine;
            }
            if (interactReleaseEvent != null)
            {
                interactReleaseEvent.OnEventRaised -= InteractReleaseMachine;
            }
            if (lightSceneAvailableEvent != null)
            {
                lightSceneAvailableEvent.OnEventRaised -= HandleLightSceneAvailable;
            }
            animator?.SetBool("CanInteract", false);
            animator?.SetBool("Interact", false);
            HideMessage();
        }

        private void Start()
        {
            if (playerData == null)
            {
                Debug.LogError("Player data is null.");
                return;
            }
        }

        private void HandleLightSceneAvailable(GameObject emitter, bool available)
        {
            Debug.Log("Switching lightSceneAvailable to "+available);
            _lightSceneAvailable = available;
        }


        public void ManageTriggerEnter(Collider2D other)
        {
            Debug.Log("ManageTriggerEnter");
            Debug.Log(other);
            Debug.Log(other.gameObject.layer);
            Debug.Log("CanInteract: true");
            _canInteract = true;
            animator?.SetBool("CanInteract", true);
        }

        public void ManageTriggerStay(Collider2D other)
        {
            Debug.Log("ManageTriggerStay");
            _canInteract = true;
            animator?.SetBool("CanInteract", true);
            if ((playerData.CollectedCoins * gameParameters.DreamTimeForACoin) >= gameParameters.MinimalDreamTimeRequired)
            {
                DisplayMessage($"Press [USE] button to buy {playerData.CurrentDreamTime} seconds of dream for {playerData.CollectedCoins} coins");
            }
            else
            {
                if (gameParameters.DreamTimeForACoin > 0)
                {
                    DisplayMessage($"You need {Mathf.RoundToInt(gameParameters.MinimalDreamTimeRequired / gameParameters.DreamTimeForACoin)} coins to use this machine. Kill enemies to get coins!");
                }
                else
                {
                    DisplayMessage($"You need coins to use this machine. Kill enemies to get coins!");
                }
            }
        }

        public void ManageTriggerExit(Collider2D other)
        {
            _canInteract = false;
            animator?.SetBool("CanInteract", false);
            animator?.SetBool("Interact", false);
            HideMessage();
        }

        public void InteractMachine()
        {
            Debug.Log("InteractMachine");
            if (_canInteract && _lightSceneAvailable)
            {
                Debug.Log("Interacting");
                animator?.SetBool("Interact", true);
            }
        }



        public void InteractReleaseMachine()
        {
            
        }

        private void DisplayMessage(string message)
        {
            dreamMachineTMP.SetActive(true);
            dreamMachineMessageEvent?.RaiseEvent(gameObject, message);
        }
        
        private void HideMessage()
        {
            dreamMachineTMP.SetActive(false);
        }
    }    
}


using UnityEngine;
using TMPro;

namespace DreamBox
{
    public class CustomStringTMP : MonoBehaviour
    {
        [SerializeField]
        private StringEventChannelSO valueUpdatedEvent = default;

        [SerializeField]
        private TMP_Text valueTMP;

        private string value;

        private void OnEnable()
        {
            if (valueUpdatedEvent != null)
            {
                valueUpdatedEvent.OnEventRaised += HandleValueUpdatedEvent;
            }
        }

        private void OnDisable()
        {
            if (valueUpdatedEvent != null)
            {
                valueUpdatedEvent.OnEventRaised -= HandleValueUpdatedEvent;
            }
        }

            private void Start()
        {
            if (valueTMP != null)
            {
                valueTMP.text = value;
            }
        }

        private void HandleValueUpdatedEvent(GameObject emitter, string value)
        {
            if(valueTMP == null)
            {
                Debug.Log("ValueTMP is null");
                return;
            }
            Debug.Log("Updating value TMP to "+ value);
            this.value = value;
            valueTMP.text = value;
        }

    }
    
}

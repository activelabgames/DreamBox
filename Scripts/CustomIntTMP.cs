using UnityEngine;
using TMPro;

namespace DreamBox
{
    public class CustomIntTMP : MonoBehaviour
    {
        [SerializeField]
        private IntEventChannelSO valueUpdatedEvent = default;

        [SerializeField]
        private TMP_Text valueTMP;

        private int value;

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
                valueTMP.text = (value).ToString();
            }
        }

        private void HandleValueUpdatedEvent(GameObject emitter, int value)
        {
            if(valueTMP == null)
            {
                Debug.Log("ValueTMP is null");
                return;
            }
            Debug.Log("Updating value TMP to "+ value);
            this.value = value;
            valueTMP.text = (value).ToString();
        }

    }
    
}

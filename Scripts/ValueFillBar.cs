using UnityEngine;
using UnityEngine.UI;


namespace DreamBox
{
    public class ValueFillBar : MonoBehaviour
    {
        public Image image;        
        [SerializeField] private FloatEventChannelSO _valueUpdated = default;
        [SerializeField] private Color firstTierColor;
        [SerializeField] private int secondTierLimit;
        [SerializeField] private Color secondTierColor;
        [SerializeField] private int lastTierLimit;
        [SerializeField] private Color lastTierColor;

        private float value = 100f;

        private void OnEnable()
        {
            if (_valueUpdated != null)
            {
                _valueUpdated.OnEventRaised += HandleValueUpdatedEvent;
            }
        }

        private void OnDisable()
        {
            if (_valueUpdated != null)
            {
                _valueUpdated.OnEventRaised -= HandleValueUpdatedEvent;
            }
        }

        private void Start()
        {
            image.fillAmount = value / 100f;
            image.color = GetCurrentColor();
        }

        private void HandleValueUpdatedEvent(GameObject emitter, float value)
        {
            if(image == null)
            {
                Debug.Log("ValueFillBar image is null");
                return;
            }
            Debug.Log("Updating valuebar to "+ (value/100f));
            this.value = value;
            image.fillAmount = value / 100f;
            image.color = GetCurrentColor();
        }

        private Color GetCurrentColor()
        {
            if (value > secondTierLimit)
            {
                return firstTierColor;
            }
            
            if (value > lastTierLimit)
            {
                return secondTierColor;
            }

            return lastTierColor;
        }
    }    
}

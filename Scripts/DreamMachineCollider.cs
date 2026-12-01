using UnityEngine;

namespace DreamBox
{
    public class DreamMachineCollider : MonoBehaviour
    {
        
        public void OnTriggerEnter2D(Collider2D other)
        {
            Debug.Log("Trigger Enter");
            DreamMachineController dmc = gameObject.GetComponentInParent<DreamMachineController>();
            if (dmc != null)
            {
                dmc.ManageTriggerEnter(other);
            }
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            Debug.Log("Trigger Stay");
            DreamMachineController dmc = gameObject.GetComponentInParent<DreamMachineController>();
            if (dmc != null)
            {
                dmc.ManageTriggerStay(other);
            }
        }

        public void OnTriggerExit2D(Collider2D other)
        {
            Debug.Log("Trigger Exit");
            DreamMachineController dmc = gameObject.GetComponentInParent<DreamMachineController>();
            if (dmc != null)
            {
                dmc.ManageTriggerExit(other);
            }
        }
    }    
}


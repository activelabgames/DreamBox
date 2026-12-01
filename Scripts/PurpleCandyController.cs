using UnityEngine;

namespace DreamBox
{
    public class PurpleCandyController : MonoBehaviour
    {
        [SerializeField]
        private PlayerDataSO playerData;
        [SerializeField]
        private PlayerParametersSO playerParameters;
        [SerializeField]
        private FloatEventChannelSO healthUpdatedEvent;
        

        [SerializeField]
        private AudioClip candyPickupAudioClip;
        public void ManageCollisionEnter(Collision2D coll)
        {
            Debug.Log("ManageCollisionEnter");
            Debug.Log(coll);
            Debug.Log(coll.gameObject.layer);
            if (playerData != null)
            {
                playerData.CurrentHealth = playerParameters.StartHealth;
                healthUpdatedEvent?.RaiseEvent(gameObject, playerData.CurrentHealth);
                if (candyPickupAudioClip != null)
                {
                    AudioSource.PlayClipAtPoint(candyPickupAudioClip, transform.position);
                }
                Destroy(gameObject);
            }
        }

        public void ManageCollisionExit(Collision2D coll)
        {
            Debug.Log("ManageCollisionExit");
            Debug.Log(coll);
            Debug.Log(coll.gameObject.layer);
        }
    }
    
}


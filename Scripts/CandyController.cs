using UnityEngine;

namespace DreamBox
{
    public class CandyController : MonoBehaviour
    {
        [SerializeField]
        private PlayerDataSO playerData;
        [SerializeField]
        private IntEventChannelSO lifesUpdatedEvent;

        [SerializeField]
        private AudioClip candyPickupAudioClip;
        public void ManageCollisionEnter(Collision2D coll)
        {
            Debug.Log("ManageCollisionEnter");
            Debug.Log(coll);
            Debug.Log(coll.gameObject.layer);
            if (playerData != null)
            {
                playerData.CurrentLifesNumber++;
                lifesUpdatedEvent?.RaiseEvent(gameObject, playerData.CurrentLifesNumber);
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


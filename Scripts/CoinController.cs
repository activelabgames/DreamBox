using UnityEngine;

namespace DreamBox
{
    public class CoinController : MonoBehaviour
    {
        [SerializeField]
        private PlayerDataSO playerData;
        [SerializeField]
        private IntEventChannelSO coinsUpdatedEvent;

        [SerializeField]
        private AudioClip coinPickupAudioClip;
        public void ManageCollisionEnter(Collision2D coll)
        {
            Debug.Log("ManageCollisionEnter");
            Debug.Log(coll);
            Debug.Log(coll.gameObject.layer);
            if (playerData != null)
            {
                playerData.CollectedCoins++;
                coinsUpdatedEvent?.RaiseEvent(gameObject, playerData.CollectedCoins);
                if (coinPickupAudioClip != null)
                {
                    AudioSource.PlayClipAtPoint(coinPickupAudioClip, transform.position);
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


using UnityEngine;

namespace DreamBox
{
    public class CandyCollider : MonoBehaviour
    {
        [SerializeField]
        private LayerMask authorizedLayers;

        public void OnCollisionEnter2D(Collision2D coll)
        {
            Debug.Log("Collision Enter");
            CandyController cc = gameObject.GetComponentInParent<CandyController>();
            if (cc != null)
            {
                if (((1 << coll.gameObject.layer) & authorizedLayers) != 0)
                {
                    cc.ManageCollisionEnter(coll);
                }
                
            }
        }

        public void OnCollisionExit2D(Collision2D coll)
        {
            Debug.Log("Collision Exit");
            CandyController cc = gameObject.GetComponentInParent<CandyController>();
            if (cc != null)
            {
                if (((1 << coll.gameObject.layer) & authorizedLayers) != 0)
                {
                    cc.ManageCollisionExit(coll);
                }
            }
        }
    }
    
}


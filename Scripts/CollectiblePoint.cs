using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DreamBox
{
    public enum CandyType
    {
        RedCandy,
        PurpleCandy,
        None
    }

    [Serializable]
    public class CandyInfo
    {
        public CandyType Type;
        public GameObject Prefab;
    }

    public class CollectiblePoint : MonoBehaviour
    {
        [SerializeField]
        private List<CandyInfo> collectibleTypes = new();
        private GameObject instantiatedObject;

        public void Respawn()
        {
            if (collectibleTypes.Count == 0)
            {
                Debug.Log("No collectible types found");
                return;
            }
            int index = UnityEngine.Random.Range(0, collectibleTypes.Count);
            CandyType type = collectibleTypes[index].Type;

            if (instantiatedObject != null)
            {
                Destroy(instantiatedObject);
            }

            if (collectibleTypes[index].Prefab != null)
            {
                instantiatedObject = Instantiate(collectibleTypes[index].Prefab, transform.position, Quaternion.identity);
            }
        }

        public void Start()
        {
            Respawn();
        }
    }
    
}

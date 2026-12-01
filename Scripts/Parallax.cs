using UnityEngine;

namespace DreamBox
{
    public class Parallax: MonoBehaviour
    {
        public Camera cam;
        public Transform subject;

        [SerializeField]
        private bool vertical = true;
        [SerializeField]
        private bool horizontal = true;

        Vector2 startPosition;
        float startZ;

        


        float horizontalTravel => cam.transform.position.x - startPosition.x;
        float verticalTravel => cam.transform.position.y - startPosition.y;
        float distanceFromSubject => transform.position.z - subject.position.z;
        float clippingPlane => (cam.transform.position.z + (distanceFromSubject > 0? cam.farClipPlane : cam.nearClipPlane));
        float parallaxFactor => Mathf.Abs(distanceFromSubject) / clippingPlane;
        public void Start()
        {
            startPosition = transform.position;
            startZ = transform.position.z;
        }

        private void Update()
        {
            Vector2 newPos = transform.position;
            

            if (horizontal)
            {
                newPos = new Vector2(startPosition.x + horizontalTravel * parallaxFactor, transform.position.y);
            }
            else
            {
                newPos = new Vector2(transform.position.x, transform.position.y);
            }

            if (vertical)
            {
                newPos = new Vector2(newPos.x, startPosition.y + verticalTravel * parallaxFactor);
            }
            else
            {
                newPos = new Vector2(newPos.x, transform.position.y);
            }

            transform.position = new Vector3(newPos.x, newPos.y, startZ);
        }
    }
}
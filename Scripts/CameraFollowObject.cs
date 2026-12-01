using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DreamBox
{
    public class CameraFollowObject : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private Transform _playerTransform;

        [Header("Flip Rotation Stats")]
        [SerializeField]
        private float _flipYRotationTime = 0.5f;

        private Coroutine _turnCoroutine;

        private PlayerController _player;
        private bool _isFacingRight;

        public void SetPlayer(PlayerController playerController)
        {
            _player = playerController;
            _playerTransform = _player.transform;

            _isFacingRight = _player.IsFacingRight;
            transform.position = _playerTransform.position;
        }

        private void Update()
        {
            if (_playerTransform != null)
            {
                // make the cameraFollowObject follow the player's position
                transform.position = _playerTransform.position;   
            }
        }

        public void CallTurn()
        {
            _turnCoroutine = StartCoroutine(FlipYLerp());
        }

        private IEnumerator FlipYLerp()
        {
            float startRotation = transform.localEulerAngles.y;
            float endRotationAmount = DetermineEndRotation();
            float yRotation = 0f;

            float elapsedTime = 0f;
            while(elapsedTime < _flipYRotationTime)
            {
                elapsedTime += Time.deltaTime;

                //lerp the y rotation
                yRotation = Mathf.Lerp(startRotation, endRotationAmount, (elapsedTime / _flipYRotationTime));
                transform.rotation = Quaternion.Euler(0f, yRotation, 0f);

                yield return null;
            }
        }

        private float DetermineEndRotation()
        {
            _isFacingRight = ! _isFacingRight;
            if (_isFacingRight)
            {
                return 180f;
            }
            else
            {
                return 0f;
            }
        }

    }
    
}


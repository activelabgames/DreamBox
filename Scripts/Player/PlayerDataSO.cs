using UnityEngine;

namespace DreamBox
{
    [CreateAssetMenu(fileName = "PlayerDataSO", menuName = "DreamBox/Player/Player Data", order = 0)]
    public class PlayerDataSO : ScriptableObject
    {
        public float CurrentHealth;
        public int CurrentLifesNumber;
        public int CollectedCoins = 0;
        public GameParametersSO GameParameters;
        public bool Invulnerable;


        public float CurrentMoveSpeed = 6.0f;
        public float CurrentAcceleration = 50.0f;

        public float CurrentJumpForce = 12.0f;
        public float CurrentJumpBufferTime = 0.1f;
        // Between 0.0 and 1.0
        public float CurrentJumpAttenuationFactor = 0.7f;

        public float CurrentNormalGravity = 3.0f;
        public float CurrentFallGravity = 5.0f;
        public float CurrentMaxFallSpeed = 20.0f;

        public float CurrentDreamTime
        {
            get
            {
                return CollectedCoins * GameParameters.DreamTimeForACoin;
            }
        }
    }
}
using UnityEngine;
using UnityEngine.InputSystem;

namespace DreamBox
{
    [CreateAssetMenu(fileName = "PlayerParametersSO", menuName = "DreamBox/Player/Player Parameters", order = 0)]
    public class PlayerParametersSO : ScriptableObject
    {
        public float MoveSpeed = 6.0f;
        public float Acceleration = 50.0f;

        public float JumpForce = 12.0f;
        public float JumpBufferTime = 0.1f;
        // Between 0.0 and 1.0
        public float JumpAttenuationFactor = 0.7f;

        public float NormalGravity = 3.0f;
        public float FallGravity = 5.0f;
        public float MaxFallSpeed = 20.0f;


        public float LightWorldMoveSpeed = 6.0f;
        public float LightWorldAcceleration = 50.0f;
        public float LightWorldJumpForce = 12.0f;
        public float LightWorldJumpBufferTime = 0.1f;
        // Between 0.0 and 1.0
        public float LightWorldJumpAttenuationFactor = 0.7f;

        public float LightWorldNormalGravity = 3.0f;
        public float LightWorldFallGravity = 5.0f;
        public float LightWorldMaxFallSpeed = 20.0f;

        public float GroundCheckDistance = 0.55f;
        public Vector2 GroundCheckSize = new Vector2(0.3f, 0.05f);
        public float GroundCheckAngle = 0f;
        public LayerMask CollisionLayer;

        public float TimeBeforeInactive = 1.5f;

        // Combat
        public float TimeBetweenAttack;
        public float AttackRange;
        public LayerMask EnemiesLayer;
        public float WeaponDamages = 20.0f;
        public float StartHealth = 100.0f;
        public bool InvulnerableAtStartup = false;

        public float TakingWeaponTime = 1;

        public int StartLifesNumber = 3;
        public int StartCoins = 4;
    }
}
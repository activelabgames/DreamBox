using UnityEngine;
using UnityEngine.InputSystem;

namespace DreamBox
{
    [CreateAssetMenu(fileName = "EnemyParametersSO", menuName = "DreamBox/Enemies/Enemy Parameters", order = 0)]
    public class EnemyParametersSO : ScriptableObject
    {
        public float MoveSpeed = 6.0f;
        public float Acceleration = 50.0f;

        public float JumpForce = 12.0f;
        public float JumpBufferTime = 0.1f;

        public float NormalGravity = 3.0f;
        public float FallGravity = 5.0f;
        public float MaxFallSpeed = 20.0f;

        public float GroundCheckDistance = 0.55f;
        public Vector2 GroundCheckSize = new Vector2(0.3f, 0.05f);
        public LayerMask CollisionLayer;

        public float MaxHealth = 100.0f;
        public float DazedTime = 0.3f;
        public float DazedSpeed = 0.0f;

        public int AttackCircleGatesNumber = 10;
        public float AttackCircleRadius = 2.0f;
        public float AttackDistance = 0.1f;
        public float AttackRecuperationTime = 1.5f;
        public float MinDelayBetweenAttacks = 1.5f;
        public float MaxDelayBetweenAttacks = 4.0f;
        public float AttackDamages = 5.0f;
        public float AttackSpeed = 15.0f;
        public float MinIdleAtGateTime = 1.2f;
        public float MaxIdleAtGateTime = 3.5f;
    }
}
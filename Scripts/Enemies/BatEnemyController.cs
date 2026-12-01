using UnityEngine;

namespace DreamBox
{
    public enum EnemyState
    {
        StateIdle,
        StateApproaching,
        StateReturning,
        StateAttacking
    }

    public enum MovementPhases
    {
        FlyingToPlayer,
        FlyingToGate,
        IdleAtGate,
        OrbitingAroundPlayer,
        AttackingPlayer
    }

    public class BatEnemyController : MonoBehaviour
    {
        // Raised events
        [SerializeField]
        private GameObjectEventChannelSO enemyKilledEventSO;

        // Runtime variables
        private Rigidbody2D _rigidBody;
        private SpriteRenderer _spriteRenderer;
        private bool _isGrounded;
        private int _facingDirection = 1;

        [SerializeField]
        private float _speed;
        private float _health;
        private float _dazedTimer;
        [SerializeField]
        private bool _canAttack;
        [SerializeField]
        private float _betweenAttacksTimer;
        [SerializeField]
        private float _idleTimer;
        [SerializeField]
        private EnemyState _enemyState;

        [SerializeField]
        private MovementPhases _phase;
        private Vector2 _direction;
        [SerializeField]
        private float _distanceToPlayer;
        [SerializeField]
        private float _distanceToGate;
        private Vector2 _circleGate;
        [SerializeField]
        private float _angleWithGate;
        private int _gateIndex;
        private bool _orbitClockwise;

        // Other
        [SerializeField]
        public EnemyParametersSO enemyParameters;
        [SerializeField]
        private PlayerController _player;

        [SerializeField]
        private GameObject collectiblePrefab;

        private void Start()
        {
            if(TryGetComponent<Rigidbody2D>(out _rigidBody) == false)
            {
                Debug.Log("No Rigidbody2D found");
            }
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (_spriteRenderer == null)
            {
                Debug.Log("No SpriteRenderer found");
            }

            _rigidBody.freezeRotation = true;
            _rigidBody.gravityScale = enemyParameters.NormalGravity;

            _health = enemyParameters.MaxHealth;

            _canAttack = false;
            _betweenAttacksTimer = enemyParameters.AttackRecuperationTime;
            _enemyState = EnemyState.StateApproaching;

            _phase = MovementPhases.FlyingToPlayer;

            ChooseAttackGate();
        }

        private void Update()
        {
            HandleDaze();
            HandleAttackDistance();
            HandleAttack();
            HandleDeath();

            if (_player == null)
            {
                return;
            }
            _distanceToPlayer = ((Vector2)_rigidBody.position - (Vector2)_player.transform.position).sqrMagnitude;
            

            if (_rigidBody.linearVelocity.x != 0)
            {
                _facingDirection = (int)Mathf.Sign(_rigidBody.linearVelocity.x);
                _spriteRenderer.flipX = _facingDirection < 0;
            }

            float angle = (Mathf.PI * _gateIndex) / enemyParameters.AttackCircleGatesNumber;

            _circleGate.x = _player.transform.position.x + enemyParameters.AttackCircleRadius * Mathf.Cos(angle);
            _circleGate.y = _player.transform.position.y + enemyParameters.AttackCircleRadius * Mathf.Sin(angle);

            _distanceToGate = ((Vector2)_rigidBody.position - (Vector2)_circleGate).sqrMagnitude;

            if (_circleGate.x <= _rigidBody.position.x)
            {
                _orbitClockwise = false;
            }
            else
            {
                _orbitClockwise = true;
            }


            _angleWithGate = Vector2.Angle(((Vector2)_rigidBody.position - (Vector2)_player.transform.position), ((Vector2)_circleGate - (Vector2)_player.transform.position));
            //Debug.Log("Angle with gate:"+_angleWithGate);
            //Debug.Log("Phase:"+_phase);

            //CHANGE1: check angle between (enemy - player) vector and (gate - player vector). If near zero, switch to phase2
            /*if (_phase == 0 && _angleWithGate > 90.0f)
            {
                Debug.Log("Switching to phase 1");
                _phase = 1;
            }

            //Debug.Log("Distance: "+_distanceToPlayer);
            // TODO : change value to parameter
            if (_phase == 1 && _distanceToPlayer > .5f)
            {
                _phase = 0;
            }*/

            switch (_phase)
            {
                case MovementPhases.FlyingToPlayer: // Enemy flight directly toward player
                    {
                        if (_distanceToPlayer < enemyParameters.AttackCircleRadius)
                        {
                            _speed = enemyParameters.MoveSpeed;
                            Debug.Log("Switching 0 to FlyingToGate");
                            _phase = MovementPhases.FlyingToGate;
                        }
                        break;
                    }
                case MovementPhases.FlyingToGate: // Phase 0: enemy flight directly toward gate
                    {
                        if (_angleWithGate  > 5.0f && _distanceToPlayer > enemyParameters.AttackCircleRadius && _distanceToPlayer < enemyParameters.AttackCircleRadius* 1.5) // We need to orbit around the player
                        {
                            _speed = enemyParameters.MoveSpeed;
                            Debug.Log("Switching 0 to OrbitingAroundPlayer");
                            _phase = MovementPhases.OrbitingAroundPlayer;
                        }

                        if (_distanceToGate < .05f)
                        {
                            _speed = 0f;
                            _phase = MovementPhases.IdleAtGate;
                            _idleTimer = Random.Range(enemyParameters.MinIdleAtGateTime,enemyParameters.MaxIdleAtGateTime) ;
                            // TODO: play idle anim
                        }
                        break;
                    }
                case MovementPhases.IdleAtGate:
                    {
                        _idleTimer -= Time.deltaTime;

                        if (_idleTimer <= 0f)
                        {
                            Debug.Log("Switching 0 to AttackingPlayer");
                            _idleTimer = 0f;
                            _phase = MovementPhases.AttackingPlayer;
                        }
                        break;
                    }
                case MovementPhases.OrbitingAroundPlayer: // Phase 1: enemy orbit around the player
                    {
                        if (_angleWithGate <= 5.0f)
                        {
                            _speed = enemyParameters.MoveSpeed;
                            _phase = MovementPhases.FlyingToGate;
                        }
                        break;
                    }
                case MovementPhases.AttackingPlayer:
                    {
                        _speed = enemyParameters.AttackSpeed;
                        break;
                    }
            }
        }

        private void FixedUpdate()
        {
            if (_player == null || _rigidBody == null)
            {
                return;
            }

            HandleDirectionChoice();
    
            Vector2 desiredVelocity = _direction.normalized * _speed;

            _rigidBody.linearVelocity = Vector2.MoveTowards(
                _rigidBody.linearVelocity, desiredVelocity,
                enemyParameters.Acceleration * Time.deltaTime
            );

            _rigidBody.gravityScale = _rigidBody.linearVelocity.y < 0 ? enemyParameters.FallGravity : enemyParameters.NormalGravity;

            if (_rigidBody.linearVelocity.y < -enemyParameters.MaxFallSpeed)
            {
                _rigidBody.linearVelocity = new Vector2(_rigidBody.linearVelocity.x, -enemyParameters.MaxFallSpeed);
            }
        }

/*        private void HandleDirectionChoice()
        {
            Vector2 direction = ((Vector2) _player.transform.position - _rigidBody.position).normalized;

            //Vector2 desiredVelocity = direction * enemyParameters.MoveSpeed;
            Vector2 desiredVelocity = direction * speed;

            _rigidBody.linearVelocity = Vector2.MoveTowards(
                _rigidBody.linearVelocity, desiredVelocity,
                enemyParameters.Acceleration * Time.deltaTime
            );            
        }*/

        private void ChooseAttackGate()
        {
            _circleGate = Vector2.zero;

            if (enemyParameters.AttackCircleGatesNumber < 2)
            {
                Debug.LogError("AttackCircleGatesNumber value must be at least 2.");
                return;
            }

            _gateIndex = Random.Range(0, enemyParameters.AttackCircleGatesNumber - 1);
        }

        private void HandleDirectionChoice()
        {
            /*
                We need to prevent several enemies to overlap or follow the exact same trajectory.
                To limit this undesired behavior, we want to make te enemy follow a unique trajectory.

                Phase 0:
                We consider a circle of configurable radius (AttackCircleRadius) whose center is _player.transform.position.
                Phase 1's goal is to make the enemy reach this "gate"
                We choose AttackCircleGatesNumber points that are equally placed on this circle
                For that, we use the following formula:
                    angle(i) = (2 * pi) / AttackCircleGatesNumber with i varying between 0 and (AttackCircleGatesNumber - 1)
                (But we change from 2 * pi to pi in order to prevent gates under the player to be chosen)
                For each angle, we calculate the following coordinates:
                    x = _player.transform.position.x + AttackCircleRadius * cos(angle)
                    y = _player.transform.position.y + AttackCircleRadius * sin(angle)
                
                Phase 2:
                We perform a circular rotation around the player to reach the line between the player position and the "gate" on the AttackCircle
                Phase 3:
                Now that the enemy is at a "gate" (or on the line between the player and the gate, maybe farther than the gate), we want it to go straight in the player's direction
            */



            switch (_phase)
            {
                case MovementPhases.FlyingToPlayer: // Gate is on our side
                    {
                        _direction = ((Vector2) _player.transform.position - _rigidBody.position);
                        break;
                    }
                case MovementPhases.FlyingToGate: // Gate is on our side
                    {
                        _direction = ((Vector2) _circleGate - _rigidBody.position);
                        break;
                    }
                case MovementPhases.IdleAtGate:
                    {
                        _direction = ((Vector2) _circleGate - _rigidBody.position);
                        break;
                    }
                case MovementPhases.OrbitingAroundPlayer: // Gate is on the opposite side
                    {
                        Vector2 offset = (Vector2)_rigidBody.position - (Vector2)_player.transform.position;

                        // TODO: can break things?
                        float _orbitRadius = offset.sqrMagnitude/2;
                        float _orbitRadiusCorrection = 2f;

                        /*if (offset.magnitude < 0.0001f || _speed <= 0f)
                        {
                            Debug.Log("Error case: too near");
                            return;
                        }*/

                        Vector2 radial = offset.normalized;
                        Vector2 tangent = Vector2.Perpendicular(radial);

                        if (_orbitClockwise)
                        {
                            tangent = -tangent;
                        }

                        // Positive error means too far from the center; steer inward.
                        float radiusError = offset.magnitude - _orbitRadius;
                        float radialCorrection = Mathf.Clamp(
                            radiusError * _orbitRadiusCorrection,
                            -_speed * 0.5f,
                            _speed * 0.8f
                        );

                        _direction = tangent * _speed - radial * radialCorrection;
                        break;
                    }
                    case MovementPhases.AttackingPlayer:
                    {
                        _direction = ((Vector2) _player.transform.position - _rigidBody.position);
                        break;
                    }
            }

        }

        public void HandleDaze()
        {
            if (_dazedTimer <= 0)
            {
                _speed = enemyParameters.MoveSpeed;
            }
            else
            {
                _speed = enemyParameters.DazedSpeed;
                _dazedTimer -= Time.deltaTime;
            }
        }

        public void HandleAttackDistance()
        {
            if (_distanceToPlayer <= enemyParameters.AttackDistance)
            {
                _canAttack = true;
            }
            else
            {
                _canAttack = false;
            }
        }

        public void HandleAttack()
        {
/*            if (_canAttack)
            {
                if (_betweenAttacksTimer <= 0)
                {
                    if (_player != null)
                    {
                        _player.ApplyDamages(enemyParameters.AttackDamages);
                        _betweenAttacksTimer = enemyParameters.AttackRecuperationTime;
                    }
                }
                else
                {
                    _betweenAttacksTimer -= Time.deltaTime;
                }
            }*/


            if (_betweenAttacksTimer <= 0)
            {
                _betweenAttacksTimer = 0f;
            }
            else
            {
                _betweenAttacksTimer -= Time.deltaTime;
            }

            if (_canAttack)
            {
                if (_betweenAttacksTimer <= 0f)
                {
                    // Attack
                    if (_player != null)
                    {
                        _player.ApplyDamages(enemyParameters.AttackDamages);
                        // Attack anim if any
                    }
                    _betweenAttacksTimer = Random.Range(Mathf.Max(enemyParameters.AttackRecuperationTime, enemyParameters.MinDelayBetweenAttacks), Mathf.Max(enemyParameters.AttackRecuperationTime, enemyParameters.MaxDelayBetweenAttacks));
                }
                else
                {
                    Debug.Log("Switching 1 to FlyingToGate");
                    _phase = MovementPhases.FlyingToGate;
                    _speed = enemyParameters.MoveSpeed;
                }
            }

            /*switch (_enemyState)
            {
                case EnemyState.StateIdle:
                    {
                        _phase = MovementPhases.FlyingToGate;
                        if (_distanceToGate > .3f)
                        {
                            _enemyState = EnemyState.StateApproaching;
                        }
                        break;
                    }
                case EnemyState.StateApproaching:
                    {
                        if (_distanceToGate < .3f)
                        {
                            _enemyState = EnemyState.StateIdle;
                        }
                        break;
                    }
                case EnemyState.StateReturning:
                    {
                        if (_distanceToGate < .3f)
                        {
                            _enemyState = EnemyState.StateIdle;
                        }
                        break;
                    }
                case EnemyState.StateAttacking:
                    {
                        if (_canAttack)
                        {
                            if (_betweenAttacksTimer <= 0f)
                            {
                                // Attack
                                if (_player != null)
                                {
                                    _player.ApplyDamages(enemyParameters.AttackDamages);
                                    // Attack anim if any
                                    _phase = MovementPhases.FlyingToGate;
                                    _enemyState = EnemyState.StateIdle;
                                    _betweenAttacksTimer = Random.Range(Mathf.Max(enemyParameters.AttackRecuperationTime, enemyParameters.MinDelayBetweenAttacks), Mathf.Max(enemyParameters.AttackRecuperationTime, enemyParameters.MaxDelayBetweenAttacks));
                                }
                            }
                        }
                        break;
                    }
            }*/
        }

        public void ApplyDamages(float damages)
        {
            // TODO: add damage particles  or effect and sound
            _health -= damages;
            Debug.Log("Enemy: damages taken");
            // Dazing the enemy
            _dazedTimer = enemyParameters.DazedTime;
        }

        public void HandleDeath()
        {
            if (_health <= 0)
            {
                enemyKilledEventSO.RaiseEvent(gameObject);
                DropCollectible();
            }
        }

        public void DropCollectible()
        {
            if (collectiblePrefab != null)
            {
                Instantiate(collectiblePrefab, _rigidBody.position, Quaternion.identity);
            }
        }

        public void SetPlayer(PlayerController player)
        {
            _player = player;
        }


        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.orange;
            if (_player != null)
            {
                Gizmos.DrawWireSphere(_player.transform.position, enemyParameters.AttackCircleRadius);
                if (_circleGate != null)
                {
                    Gizmos.color = Color.green;
                    Gizmos.DrawWireCube(_circleGate, Vector3.one);
                }
            }
        }
    }    
}


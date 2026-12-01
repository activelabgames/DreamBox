using System.Xml;
using UnityEngine;

namespace DreamBox
{

    public enum AttackType
    {
        LeftSwing,
        RightSwing
    }

    public class PlayerController : MonoBehaviour
    {
        // Raised events
        [SerializeField]
        private EmptyEventChannelSO playerKilledEvent;
        [SerializeField]
        private FloatEventChannelSO healthUpdatedEvent;
        // Handled events
        public Vector2EventChannelSO MoveEvent;
        public EmptyEventChannelSO JumpEvent;
        public EmptyEventChannelSO JumpReleaseEvent;
        public EmptyEventChannelSO AttackEvent;
        public EmptyEventChannelSO AttackReleaseEvent;

        // Runtime variables
        private Rigidbody2D _rigidBody;
        private SpriteRenderer _spriteRenderer;
        private Animator _animator;
        [SerializeField]
        private BoxCollider2D _collider;
        
        [SerializeField]
        private bool _isGrounded;
        [SerializeField]
        private float _inactivityTimer;
        [SerializeField]
        private bool _isInactive;

        private int _facingDirection = 0;
        public bool IsFacingRight;
        private float _jumpBufferTimer;
        [SerializeField]
        private float _timeBetweenAttackTimer;

        // Other
        [SerializeField]
        private PlayerParametersSO playerParameters;
        [SerializeField]
        private PlayerDataSO playerData;
        [SerializeField]
        private AudioSource deadAudioSource;
        [SerializeField]
        private AudioSource jumpAudioSource;
        [SerializeField]
        private AudioSource swooshAudioSource;
        private Vector2 _move;
        private bool _jumpReleasedThisFrame;
        [SerializeField]
        private AttackType _currentAttack;
        [SerializeField]
        private Transform attackPos;

        [SerializeField]
        private bool _dead;

        private void OnEnable()
        {
            if (MoveEvent != null)
            {
                MoveEvent.OnEventRaised += MovePlayer;
            }
            if (JumpEvent != null)
            {
                JumpEvent.OnEventRaised += JumpPlayer;
            }
            if (JumpReleaseEvent != null)
            {
                JumpReleaseEvent.OnEventRaised += JumpReleasePlayer;
            }
            if (AttackEvent != null)
            {
                AttackEvent.OnEventRaised += AttackPlayer;
            }
            if (AttackReleaseEvent != null)
            {
                AttackReleaseEvent.OnEventRaised += AttackReleasePlayer;
            }
        }

        private void OnDisable()
        {
            if (MoveEvent != null)
            {
                MoveEvent.OnEventRaised -= MovePlayer;
            }
            if (JumpEvent != null)
            {
                JumpEvent.OnEventRaised -= JumpPlayer;
            }
            if (JumpReleaseEvent != null)
            {
                JumpReleaseEvent.OnEventRaised -= JumpReleasePlayer;
            }
            if (AttackEvent != null)
            {
                AttackEvent.OnEventRaised -= AttackPlayer;
            }
            if (AttackReleaseEvent != null)
            {
                AttackReleaseEvent.OnEventRaised -= AttackReleasePlayer;
            }
        }

        private void Awake()
        {
            if (_collider == null)
            {
                _collider = GetComponentInChildren<BoxCollider2D>();
                if (_collider == null)
                {
                    Debug.Log("No Collider found");
                }    
            }
        }

        private void Start() {
            if(TryGetComponent<Rigidbody2D>(out _rigidBody) == false)
            {
                Debug.Log("No Rigidbody2D found");
            }
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (_spriteRenderer == null)
            {
                Debug.Log("No SpriteRenderer found");
            }
            _animator = GetComponentInChildren<Animator>();
            if (_animator == null)
            {
                Debug.Log("No Animator found");
            }

            _rigidBody.freezeRotation = true;
            _rigidBody.gravityScale = playerData.CurrentNormalGravity;
            healthUpdatedEvent?.RaiseEvent(gameObject, playerData.CurrentHealth);
            _inactivityTimer = 0f;
            _currentAttack = AttackType.LeftSwing;
            _dead = false;
        }

        private void Update()
        {
            if (_dead)
            {
                return;
            }
            CheckCollisions();
            UpdateTimers();
            HandleJump();
            _timeBetweenAttackTimer -= Time.deltaTime;
            HandleDeath();

            if (_move.x != 0)
            {
                _inactivityTimer = 0f;
                _isInactive = false;
                _facingDirection = (int)Mathf.Sign(_move.x);
                //_spriteRenderer.flipX = _facingDirection < 0;
                IsFacingRight = _facingDirection > 0;
                if (_facingDirection > 0 && transform.localEulerAngles.y != 0)
                {
                    transform.Rotate(0f, 180f, 0f);
                }
                else if (_facingDirection < 0 && transform.localEulerAngles.y != 180)
                {
                    transform.Rotate(0f, -180f, 0f);
                }
                
            }

            _inactivityTimer += Time.deltaTime;

            if (_inactivityTimer >= playerParameters.TimeBeforeInactive)
            {
                _isInactive = true;
                _facingDirection = 0;
            }

            if (_animator != null)
            {
                _animator.SetFloat("XLinearVelocity", Mathf.Clamp(Mathf.Abs(_rigidBody.linearVelocity.x), 0, 1f));
                _animator.SetBool("IsInactive", _isInactive);
                _animator.SetFloat("InactivityTimer", _inactivityTimer);
                _animator.SetInteger("FacingDirection", _facingDirection);
            }
        }

        private void FixedUpdate()
        {
            var target = _move.x * playerData.CurrentMoveSpeed;
            var newX = Mathf.MoveTowards(_rigidBody.linearVelocity.x, target, playerData.CurrentAcceleration * Time.fixedDeltaTime);
            _rigidBody.linearVelocity = new Vector2(newX, _rigidBody.linearVelocity.y);

            _rigidBody.gravityScale = _rigidBody.linearVelocity.y < 0 ? playerData.CurrentFallGravity : playerParameters.NormalGravity;

            if (_rigidBody.linearVelocity.y < -playerData.CurrentMaxFallSpeed)
            {
                _rigidBody.linearVelocity = new Vector2(_rigidBody.linearVelocity.x, -playerData.CurrentMaxFallSpeed);
            }


        }

        private void CheckCollisions()
        {
            // TODO: it should be needed to remove BoxCollider on player as we handle collision programmatically
            /*bool wasGrounded = _isGrounded;
            //_isGrounded = Physics2D.Raycast(transform.position, Vector2.down, playerParameters.GroundCheckDistance, playerParameters.CollisionLayer);
            _isGrounded = Physics2D.BoxCast(transform.position, playerParameters.GroundCheckSize, 0f, Vector2.down, playerParameters.GroundCheckDistance, playerParameters.CollisionLayer);*/

            bool wasGrounded = _isGrounded;

            Vector2 castOrigin = new Vector2(_collider.bounds.center.x, _collider.bounds.min.y + (playerParameters.GroundCheckSize.y /2));

            RaycastHit2D hit = Physics2D.BoxCast(castOrigin, playerParameters.GroundCheckSize, playerParameters.GroundCheckAngle, Vector2.down, playerParameters.GroundCheckDistance, playerParameters.CollisionLayer);

            _isGrounded = hit.collider != null;

            _animator.SetBool("IsGrounded", _isGrounded);

            if (!wasGrounded && _isGrounded)
            {
                _animator.SetBool("IsJumping", false);
            }



        }

        private void UpdateTimers()
        {
            _jumpBufferTimer = Mathf.Max(0.0f, _jumpBufferTimer - Time.deltaTime);
        }

        private void HandleJump()
        {
            // TODO: think to remove the check on "_isGrounded" if adding a "coyote time" or a "wall jump" as in https://www.youtube.com/watch?v=oGRAuTMdb6c
            if (_jumpBufferTimer > 0f && _isGrounded )
            {
                _inactivityTimer = 0f;
                _isInactive = false;
                Debug.Log("Controller: Jumping");
                _jumpBufferTimer = 0f;
                _rigidBody.linearVelocity = new Vector2(_rigidBody.linearVelocity.x, playerData.CurrentJumpForce);
                jumpAudioSource?.Play(0);
                if(_animator != null)
                {
                    _animator.SetBool("IsJumping", true);
                }
            }

            
            if (_jumpReleasedThisFrame && _rigidBody.linearVelocity.y > 0f)
            {
                _rigidBody.linearVelocity = new Vector2(_rigidBody.linearVelocity.x, _rigidBody.linearVelocity.y * playerData.CurrentJumpAttenuationFactor);
            }

            _jumpReleasedThisFrame = false;
        }

        private void HandleDeath()
        {
            if (playerData.CurrentHealth <= 0)
            {
                Debug.Log("You died");
                _dead = true;
                _rigidBody.linearVelocity = new Vector2(0f, 0f);
                playerData.CurrentHealth = 0;
                healthUpdatedEvent?.RaiseEvent(gameObject, playerData.CurrentHealth);
                _animator.SetBool("IsDying", true);
                deadAudioSource?.Play(0);
                playerKilledEvent?.RaiseEvent();
            }
        }

        public void ApplyDamages(float damages)
        {
            _inactivityTimer = 0f;
            _isInactive = false;
            // TODO: add damage particles  or effect and sound
            if (!playerData.Invulnerable)
            {
                playerData.CurrentHealth -= damages;
                Debug.Log("Player: damages taken");
                healthUpdatedEvent?.RaiseEvent(gameObject, playerData.CurrentHealth );
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPos.position, playerParameters.AttackRange);
            /*Gizmos.color = Color.green;
            //Gizmos.DrawRay(transform.position, Vector2.down * playerParameters.GroundCheckDistance);
            Gizmos.DrawCube(transform.position, Vector2.down * playerParameters.GroundCheckDistance);*/

            if (_collider == null)
            {
                return;
            }

            Vector2 origin = new Vector2(_collider.bounds.center.x, _collider.bounds.min.y + (playerParameters.GroundCheckSize.y /2));
            Vector2 endCenter = origin + Vector2.down * playerParameters.GroundCheckDistance;
            Vector3 thickSize = new Vector3(playerParameters.GroundCheckSize.x, playerParameters.GroundCheckSize.y, 0.01f);

            Gizmos.color = (_isGrounded) ? new Color(0f, 1f, 0f, 0.3f)
                                         : new Color(1f, 0f, 0f, 0.3f);

            //Debug.Log("Drawing cube: "+endCenter + " - " + playerParameters.GroundCheckSize);
            Gizmos.DrawCube(origin, playerParameters.GroundCheckSize);

        }

        private void MovePlayer(Vector2 move)
        {
            if (_dead)
            {
                return;
            }
            _move = move;
        }

        private void JumpPlayer()
        {
            if (_dead)
            {
                return;
            }
            _jumpBufferTimer = playerData.CurrentJumpBufferTime;
        }
        private void JumpReleasePlayer()
        {
            _jumpReleasedThisFrame = true;
        }

        private void AttackPlayer()
        {
            if (_dead)
            {
                return;
            }
            Debug.Log("Attack button pressed");
            if (_timeBetweenAttackTimer <= 0)
            {
                _isInactive = false;
                _inactivityTimer = 0f;
                Debug.Log("Attacking!!!");
                Collider2D[] enemiesToDamage = Physics2D.OverlapCircleAll(attackPos.position, playerParameters.AttackRange, playerParameters.EnemiesLayer);
                for (int i = 0; i < enemiesToDamage.Length; i++)
                {
                    enemiesToDamage[i].GetComponentInParent<BatEnemyController>().ApplyDamages(playerParameters.WeaponDamages);
                }
                if (_animator != null)
                {
                    switch(_currentAttack)
                    {
                        case AttackType.LeftSwing:
                            {
                                _currentAttack = AttackType.RightSwing;
                                break;
                            }
                        case AttackType.RightSwing:
                            {
                                _currentAttack = AttackType.LeftSwing;
                                break;
                            }
                            default:
                            {
                                _currentAttack = AttackType.LeftSwing;
                                break;
                            }
                    }
                    swooshAudioSource?.Play(0);
                    _animator.SetInteger("CurrentAttack", ((int)_currentAttack));
                    _animator.SetBool("Attacking", true);
                }
                _timeBetweenAttackTimer = playerParameters.TimeBetweenAttack;
            }
        }

        private void AttackReleasePlayer()
        {
            _animator.SetBool("Attacking", false);
        }

        public void Stop()
        {
            _rigidBody.linearVelocity = Vector2.zero;
        }
    }
    
}

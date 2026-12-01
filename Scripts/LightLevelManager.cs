using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DreamBox
{
    public class LightLevelManager: MonoBehaviour
    {
        // Raised events
        [SerializeField]
        private EmptyEventChannelSO darkSceneEvent;
        [SerializeField]
        private FloatEventChannelSO lightTimeUpdatedEvent;
        [SerializeField]
        private IntEventChannelSO lifesUpdatedEvent;
        [SerializeField]
        private IntEventChannelSO coinsUpdatedEvent;
        [SerializeField]
        private FloatEventChannelSO healthUpdatedEvent;
        [SerializeField]
        private StringEventChannelSO levelMessageEvent;

        // Handled events
        [SerializeField]
        private EmptyEventChannelSO backFromDarkSceneEvent;

        // ScriptableObjects
        [SerializeField]
        private GameParametersSO gameParameters;
        [SerializeField]
        private GameDataSO gameData;
        [SerializeField]
        private PlayerParametersSO playerParameters;
        [SerializeField]
        private PlayerDataSO playerData;


        // References
        [SerializeField]
        private CameraFollowObject cameraFollowObject;
        [SerializeField]
        private GameObject playerPrefab;
        [SerializeField]
        private AudioSource audioSource;
        [SerializeField]
        private Transform playerSpawnPoint;

        [SerializeField]
        public GameObject levelMessageTMP;
        [SerializeField]
        public List<CollectiblePoint> collectibleSpawnPoints = new();

        // Runtime variables
        private PlayerController player;
        [SerializeField]
        private float _currentLevelTimer;
        [SerializeField]
        private bool _levelTimerDecreasing;
        private bool _timeout;
        private float _dreamTimeBackup;

        private void OnEnable()
        {
            if (backFromDarkSceneEvent != null)
            {
                backFromDarkSceneEvent.OnEventRaised += HandleBackFromDarkSceneEvent;
            }
        }

        private void OnDisable()
        {
            if (backFromDarkSceneEvent != null)
            {
                backFromDarkSceneEvent.OnEventRaised -= HandleBackFromDarkSceneEvent;
            }
        }


        private void Start()
        {

        }

        private void HandleBackFromDarkSceneEvent()
        {
            BackFromDarkWorld();
        }

        private void Update()
        {
            HandleMusic();
            if (!_timeout)
            {
                HandleLevelTimer();
            }
        }
    

            private void HandleMusic()
        {
            if (audioSource == null)
            {
                Debug.Log("AudioSource is null");
                return;
            }

            if (gameParameters == null)
            {
                Debug.Log("GameParameters is null");
                return;
            }

            if (gameParameters.MusicEnabled && !audioSource.isPlaying)
            {
                audioSource.Play(0);
            }

            if (!gameParameters.MusicEnabled && audioSource.isPlaying)
            {
                audioSource.Pause();
            }
        }

        private void HandleLevelTimer()
        {
            if (_levelTimerDecreasing)
            {
                _currentLevelTimer -= Time.deltaTime;
                lightTimeUpdatedEvent?.RaiseEvent(gameObject, _currentLevelTimer / _dreamTimeBackup * 100);
            }
            float value = playerData.CollectedCoins * gameParameters.DreamTimeForACoin;
            value -= gameParameters.DreamTimeForACoin;
            if (_currentLevelTimer < value)
            {
                if (playerData.CollectedCoins > 0)
                {
                    playerData.CollectedCoins--;   
                }
                coinsUpdatedEvent?.RaiseEvent(gameObject, playerData.CollectedCoins);
            }

            if (_currentLevelTimer <= 3.0 && !gameParameters.UnlimitedDreamTime)
            {
                DisplayLevelMessage("This is the end of the dream...", 3.0f, false, null);
            }

            if (_currentLevelTimer <= 0.0 && !gameParameters.UnlimitedDreamTime)
            {
                TimeOut();
            }
        }

        private void TimeOut()
        {
            _timeout = true; // TODO: useful?
            _currentLevelTimer = 0f;
            _levelTimerDecreasing = false;
            lightTimeUpdatedEvent?.RaiseEvent(gameObject, _currentLevelTimer / _dreamTimeBackup * 100);
            playerData.CollectedCoins = 0;
            EndOfTheDream();
        }

        public void EndOfTheDream()
        {
            darkSceneEvent?.RaiseEvent();
        }

        private void BackFromDarkWorld()
        {
            Debug.Log("Back from dark world");
            SetPhysics();

            foreach (CollectiblePoint point in collectibleSpawnPoints)
            {
                if (point != null)
                {
                    point.Respawn();
                }
            }

            if (playerData == null)
            {
                Debug.Log("Player Data is null");
            }
            if (!player)
            {
                SpawnPlayer();
            }
            player.transform.position = playerSpawnPoint.position;
            
            cameraFollowObject?.SetPlayer(player);

            if (!audioSource.isPlaying)
            {
                audioSource?.Play(0);
            }
            _timeout = false;
            _levelTimerDecreasing = false;
            _currentLevelTimer = playerData.CurrentDreamTime;
            _dreamTimeBackup = playerData.CurrentDreamTime;
            lightTimeUpdatedEvent?.RaiseEvent(gameObject, _currentLevelTimer / playerData.CurrentDreamTime * 100);
            healthUpdatedEvent?.RaiseEvent(gameObject, playerData.CurrentHealth);
            lifesUpdatedEvent?.RaiseEvent(gameObject, playerData.CurrentLifesNumber);
            coinsUpdatedEvent?.RaiseEvent(gameObject, playerData.CollectedCoins);
            DisplayLevelMessage("Where am I?", 5.0f, true, ContinueBackFromDarkWorld);
        }

        private void ContinueBackFromDarkWorld()
        {
            playerData.Invulnerable = true;
            _levelTimerDecreasing = true;
        }

        private void SetPhysics()
        {
            // Setting current physics parameters
                playerData.CurrentMoveSpeed = playerParameters.LightWorldMoveSpeed;
                playerData.CurrentAcceleration = playerParameters.LightWorldAcceleration;
                playerData.CurrentJumpForce = playerParameters.LightWorldJumpForce;
                playerData.CurrentJumpBufferTime = playerParameters.LightWorldJumpBufferTime;
                playerData.CurrentJumpAttenuationFactor = playerParameters.LightWorldJumpAttenuationFactor;
                playerData.CurrentNormalGravity = playerParameters.LightWorldNormalGravity;
                playerData.CurrentFallGravity = playerParameters.LightWorldFallGravity;
                playerData.CurrentMaxFallSpeed = playerParameters.LightWorldMaxFallSpeed;
                coinsUpdatedEvent?.RaiseEvent(gameObject, playerData.CollectedCoins);
        }



        private void SpawnPlayer()
        {
            if (playerPrefab == null)
            {
                Debug.LogError("Player prefab is null.");
                return;
            }

            GameObject playerGO = Instantiate(playerPrefab, playerSpawnPoint.position, Quaternion.identity);
            playerGO.TryGetComponent<PlayerController>(out PlayerController playerController);
            if (playerController != null)
            {
                player = playerController;
            }
        }
        public void DisplayLevelMessage(string message, float time, bool freezeTime, System.Action method)
        {
            levelMessageTMP.SetActive(true);
            Debug.Log(levelMessageTMP.activeSelf);
            levelMessageEvent?.RaiseEvent(gameObject, message);
            StartCoroutine(DisplayMessageRoutine(message, time, freezeTime, method));
        }

        public IEnumerator DisplayMessageRoutine(string message, float pauseTime, bool freezeTime,System.Action method = null)
        {
            if (freezeTime)
            {
                Time.timeScale = 0f;
            }
            
            float pauseEndTime = Time.realtimeSinceStartup + pauseTime;

            while (Time.realtimeSinceStartup < pauseEndTime)
            {
                yield return 0;
            }
            if (freezeTime)
            {
                Time.timeScale = 1f;
            }

            levelMessageTMP.SetActive(false);
            if (method != null)
            {
                method();
            }
        }
    }
}
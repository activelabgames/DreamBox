using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DreamBox
{
    public class DarkLevelManager: MonoBehaviour
    {
        // Raised events
        [SerializeField]
        private FloatEventChannelSO timeUpdatedEvent;
        [SerializeField]
        private IntEventChannelSO lifesUpdatedEvent;
        [SerializeField]
        private IntEventChannelSO coinsUpdatedEvent;
        [SerializeField]
        private FloatEventChannelSO healthUpdatedEvent;
        [SerializeField]
        private EmptyEventChannelSO victoryEvent;
        [SerializeField]
        private EmptyEventChannelSO gameOverEvent;
        [SerializeField]
        private BoolEventChannelSO lightSceneAvailableEvent;
        [SerializeField]
        private StringEventChannelSO levelMessageEvent;

        // Handled events
        [SerializeField]
        private EmptyEventChannelSO newRoundEvent;
        [SerializeField]
        private EmptyEventChannelSO backFromLightSceneEvent;
        [SerializeField]
        private EmptyEventChannelSO transitionEvent;
        [SerializeField]
        private EmptyEventChannelSO playerKilledEvent;
        [SerializeField]
        private GameObjectEventChannelSO enemyKilledEvent;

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
        private GameObject enemyPrefab;
        [SerializeField]
        public List<Transform> enemySpawnPoints = new();
        [SerializeField]
        public Animator transitionAnimator;

        [SerializeField]
        public GameObject levelMessageTMP;

        // Runtime variables
        private PlayerController player;
        [SerializeField]
        private float _currentLevelTimer;
        private bool _levelTimerDecreasing;
        private bool _timeout;
        private List<GameObject> currentEnemies = new();
        [SerializeField]
        private float timeBeforeNextWave;

        private void OnEnable()
        {
            if (newRoundEvent != null)
            {
                newRoundEvent.OnEventRaised += HandleNewRoundEvent;
            }
            if (backFromLightSceneEvent != null)
            {
                backFromLightSceneEvent.OnEventRaised += HandleBackFromLightSceneEvent;
            }
            if (transitionEvent != null)
            {
                transitionEvent.OnEventRaised += HandleTransitionEvent;
            }
            if (playerKilledEvent != null)
            {
                playerKilledEvent.OnEventRaised += HandlePlayerKilledEvent;
            }
            if (enemyKilledEvent != null)
            {
                enemyKilledEvent.OnEventRaised += HandleEnemyKilledEvent;
            }
        }

        private void OnDisable()
        {
            if (newRoundEvent != null)
            {
                newRoundEvent.OnEventRaised -= HandleNewRoundEvent;
            }
            if (backFromLightSceneEvent != null)
            {
                backFromLightSceneEvent.OnEventRaised -= HandleBackFromLightSceneEvent;
            }
            if (transitionEvent != null)
            {
                transitionEvent.OnEventRaised -= HandleTransitionEvent;
            }
            if (playerKilledEvent != null)
            {
                playerKilledEvent.OnEventRaised -= HandlePlayerKilledEvent;
            }
            if (enemyKilledEvent != null)
            {
                enemyKilledEvent.OnEventRaised -= HandleEnemyKilledEvent;
            }
        }

        private void Start()
        {
            Debug.Log("Setting CurrentRoundIndex to zero");
            gameData.CurrentRoundIndex = 0;
        }

        private void HandleNewRoundEvent()
        {
            NewRound();
        }

        private void HandleBackFromLightSceneEvent()
        {
            BackFromLightWorld();
        }

        private void Update()
        {
            HandleMusic();

            if (!_timeout)
            {
                HandleLevelTimer();
                HandleEnemyWaves();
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
                timeUpdatedEvent?.RaiseEvent(gameObject, _currentLevelTimer / gameParameters.Rounds[gameData.CurrentRoundIndex].RoundDuration * 100);
            }

            if (_currentLevelTimer <= 0)
            {
                _currentLevelTimer = 0f;
                _levelTimerDecreasing = false;
                timeUpdatedEvent?.RaiseEvent(gameObject, _currentLevelTimer / gameParameters.Rounds[gameData.CurrentRoundIndex].RoundDuration * 100);
                TimeOut();
            }
        }

        private void TimeOut()
        {
            _timeout = true; // TODO: useful?
            LevelVictory();
        }

        private void HandleEnemyWaves()
        {
            if (gameParameters == null)
            {
                Debug.LogError("Game parameters is null.");
                return;
            }
            if (gameData == null)
            {
                Debug.LogError("Game data is null.");
                return;
            }
            Round round = gameParameters.Rounds[gameData.CurrentRoundIndex];
            if (round == null)
            {
                Debug.Log("Round is null");
                return;
            }
            Debug.Log("Current wave index:"+gameData.CurrentWaveIndex);
            if (gameData.CurrentWaveIndex >= round.Waves.Count)
            {
                Debug.Log("No more waves to spawn");
                return;
            }
            Wave wave = round.Waves[gameData.CurrentWaveIndex];
            if (wave == null)
            {
                Debug.Log("Wave is null");
                return;
            }

            timeBeforeNextWave += Time.deltaTime;

            if (timeBeforeNextWave >= wave.TimeBeforeNextWave)
            {
                SpawnWave();
            }
        }

        private void EndLevel()
        {
            // Destroy enemies
            GameObject[] enemies = currentEnemies.ToArray();
            currentEnemies.Clear();
            foreach (GameObject enemy in enemies)
            {
                if (enemy != null)
                {
                    Destroy(enemy);
                }
            }
            // Destroy player
            if (player != null)
            {
                Destroy(player.gameObject);
            }
            // Check game status and apply changes (can trigger victory event)
            ApplyLevelChanges();

            NewRound();
        }

        private void RestartLevel()
        {
            // Destroy enemies
            GameObject[] enemies = currentEnemies.ToArray();
            currentEnemies.Clear();
            foreach (GameObject enemy in enemies)
            {
                if (enemy != null)
                {
                    Destroy(enemy);
                }
            }
            // Destroy player
            if (player != null)
            {
                Destroy(player.gameObject);
            }

            NewRound();
        }

        private void ApplyLevelChanges()
        {
            // Checking if it was the last round
                    Debug.Log($"Equal:{gameData.CurrentRoundIndex} - {gameParameters.Rounds.Count - 1}");
                    Debug.Log($"Equal:{gameData.CurrentRoundIndex == gameParameters.Rounds.Count - 1}");
            if (gameData.CurrentRoundIndex == gameParameters.Rounds.Count - 1)
            {
                GameVictory();
            }
            else // Applying changes for next round
            {
                gameData.RemainingEnemies = 0;
                gameData.CurrentWaveIndex = 0;
                gameData.CurrentRoundIndex++;
            }
        }

        private void NewRound()
        {
            Debug.Log("New Round");
            SetPhysics();
            SpawnPlayer();
            cameraFollowObject?.SetPlayer(player);
            Debug.Log($"Audio source is playing: {audioSource.isPlaying}");
            if (!audioSource.isPlaying)
            {
                audioSource?.Play(0);
            }
            
            _currentLevelTimer = gameParameters.Rounds[gameData.CurrentRoundIndex].RoundDuration;
            timeUpdatedEvent?.RaiseEvent(gameObject, _currentLevelTimer / gameParameters.Rounds[gameData.CurrentRoundIndex].RoundDuration * 100);

            gameData.RemainingEnemies = 0;
            
            gameData.CurrentWaveIndex = 0;

            playerData.Invulnerable = playerParameters.InvulnerableAtStartup;

            if (gameData.CurrentRoundIndex == 0)
            {
                playerData.CurrentHealth = playerParameters.StartHealth;
                healthUpdatedEvent?.RaiseEvent(gameObject, playerData.CurrentHealth);
                playerData.CurrentLifesNumber = playerParameters.StartLifesNumber;
                lifesUpdatedEvent?.RaiseEvent(gameObject, playerData.CurrentLifesNumber);
                playerData.CollectedCoins = playerParameters.StartCoins;
                coinsUpdatedEvent?.RaiseEvent(gameObject, playerData.CollectedCoins);
                DisplayLevelMessage($"New Game - Round {gameData.CurrentRoundIndex+1}/{gameParameters.Rounds.Count}", 5.0f, true, ContinueNewRound);
            }
            else
            {
                DisplayLevelMessage($"Round {gameData.CurrentRoundIndex+1}/{gameParameters.Rounds.Count}", 5.0f, true, ContinueNewRound);
            }
            timeBeforeNextWave = 0.0f;
        }

        private void BackFromLightWorld()
        {
            Debug.Log("Back from light world");
            SetPhysics();
            cameraFollowObject?.SetPlayer(player);
            if (!audioSource.isPlaying)
            {
                audioSource?.Play(0);
            }
            lightSceneAvailableEvent?.RaiseEvent(gameObject, false);
            _levelTimerDecreasing = false;
            timeUpdatedEvent?.RaiseEvent(gameObject, _currentLevelTimer / gameParameters.Rounds[gameData.CurrentRoundIndex].RoundDuration * 100);
            healthUpdatedEvent?.RaiseEvent(gameObject, playerData.CurrentHealth);
            lifesUpdatedEvent?.RaiseEvent(gameObject, playerData.CurrentLifesNumber);
            coinsUpdatedEvent?.RaiseEvent(gameObject, playerData.CollectedCoins);
            playerData.Invulnerable = true;
            DisplayLevelMessage("Back to real world...", 5.0f, false, ContinueBackFromLightWorld);
        }

        private void ContinueBackFromLightWorld()
        {
            playerData.Invulnerable = false;
            _levelTimerDecreasing = true;
            lightSceneAvailableEvent?.RaiseEvent(gameObject, true);
        }

        private void SetPhysics()
        {
            // Setting current physics parameters
            playerData.CurrentMoveSpeed = playerParameters.MoveSpeed;
            playerData.CurrentAcceleration = playerParameters.Acceleration;
            playerData.CurrentJumpForce = playerParameters.JumpForce;
            playerData.CurrentJumpBufferTime = playerParameters.JumpBufferTime;
            playerData.CurrentJumpAttenuationFactor = playerParameters.JumpAttenuationFactor;
            playerData.CurrentNormalGravity = playerParameters.NormalGravity;
            playerData.CurrentFallGravity = playerParameters.FallGravity;
            playerData.CurrentMaxFallSpeed = playerParameters.MaxFallSpeed;
        }

        public void ContinueNewRound()
        {
            _timeout = false;
            lightSceneAvailableEvent?.RaiseEvent(gameObject, true);
            _levelTimerDecreasing = true;
            playerData.Invulnerable = playerParameters.InvulnerableAtStartup;

            SpawnWave();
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

        private void SpawnWave()
        {
            if (gameData == null)
            {
                Debug.Log("GameData is null");
                return;
            }
            if (gameParameters == null)
            {
                Debug.Log("GameParameters is null");
                return;
            }
            Round round = gameParameters.Rounds[gameData.CurrentRoundIndex];
            if (round == null)
            {
                Debug.Log("Round is null");
                return;
            }

            if (gameData.CurrentWaveIndex >= round.Waves.Count)
            {
                Debug.Log("No more waves to spawn");
                return;
            }

            Wave wave = round.Waves[gameData.CurrentWaveIndex];
            if (wave == null)
            {
                Debug.Log("Wave is null");
                return;
            }
            
            gameData.KilledEnemiesInWave = 0;
            for (int i = 0; i< wave.EnemiesNumber; i++)
            {
                SpawnEnemy();
            }
            gameData.CurrentWaveIndex++;
            timeBeforeNextWave = 0.0f;
        }

        private void SpawnEnemy()
        {
            var spawnPointIndex = Random.Range(0, enemySpawnPoints.Count);
            Transform spawnPoint = enemySpawnPoints[spawnPointIndex];

            GameObject enemyGO = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
            enemyGO.TryGetComponent<BatEnemyController>(out BatEnemyController enemyController);
            if (enemyController != null)
            {
                enemyController.SetPlayer(player);
            }
            currentEnemies.Add(enemyGO);
            gameData.RemainingEnemies++;
        }

        private void GameVictory()
        {
            playerData.Invulnerable = true; // TODO: manage light scene available event
            lightSceneAvailableEvent?.RaiseEvent(gameObject, false);
            DisplayLevelMessage("Victory!", 5.0f, false, ContinueVictory);
            // TODO : change to menu screen
        }

        private void GameOver()
        {
            playerData.Invulnerable = true; // TODO: manage light scene available event
            lightSceneAvailableEvent?.RaiseEvent(gameObject, false);
            DisplayLevelMessage("Game Over...", 5.0f, false, ContinueGameOver);
            // TODO : change to menu screen
        }

        private void LevelVictory()
        {
            playerData.Invulnerable = true;
            lightSceneAvailableEvent?.RaiseEvent(gameObject, false);
            DisplayLevelMessage("You won", 5.0f, false, ContinueLevelVictory);
        }

        private void ContinueLevelVictory()
        {
            EndLevel();
        }

        private void ContinueVictory()
        {
            victoryEvent?.RaiseEvent();
        }

        private void ContinueGameOver()
        {
            gameOverEvent?.RaiseEvent();
        }

        private void HandleEnemyKilledEvent(GameObject enemyGO)
        {
            if (enemyGO != null)
            {
                currentEnemies.Remove(enemyGO);
                Destroy(enemyGO);
            }

            gameData.RemainingEnemies--;
            gameData.KilledEnemiesInWave++;

            if (gameData.RemainingEnemies <= 0)
            {
                if (gameData.CurrentWaveIndex == gameParameters.Rounds[gameData.CurrentRoundIndex].Waves.Count)
                {
                    Debug.Log($"Equal:{gameData.CurrentRoundIndex} - {gameParameters.Rounds.Count - 1}");
                    Debug.Log($"Equal:{gameData.CurrentRoundIndex == gameParameters.Rounds.Count - 1}");
                    if (gameData.CurrentRoundIndex == gameParameters.Rounds.Count - 1)
                    {
                        GameVictory();
                    }
                    else
                    {
                        LevelVictory();
                    }
                }
                else
                {
                    SpawnWave();
                }

            }
        }

        private void HandlePlayerKilledEvent()
        {
            playerData.Invulnerable = true;
            audioSource?.Stop();
            lightSceneAvailableEvent?.RaiseEvent(gameObject, false);
            DisplayLevelMessage("You died", 5.0f, false, ContinuePlayerKilledEvent);
        }

        private void ContinuePlayerKilledEvent()
        {
            if (playerData.CurrentLifesNumber <= 0)
            {
                GameOver();
            }
            else
            {
                playerData.CurrentLifesNumber--;
                lifesUpdatedEvent?.RaiseEvent(gameObject, playerData.CurrentLifesNumber);
                RestartLevel();
            }
        }

        private void HandleTransitionEvent()
        {
            transitionAnimator?.SetTrigger("PlayTransition");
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
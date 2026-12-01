using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DreamBox
{
    public class GameManagerOld : MonoBehaviour
    {
        // Raised Events
        [SerializeField]
        private EmptyEventChannelSO spawnEnemyEvent;
        [SerializeField]
        private EmptyEventChannelSO darkWorldManagerLoadedEvent;
        [SerializeField]
        private EmptyEventChannelSO askNextRoundEvent;
        [SerializeField]
        private EmptyEventChannelSO askSpawnWaveEvent;
        [SerializeField]
        private EmptyEventChannelSO nextRoundEvent;
        [SerializeField]
        private EmptyEventChannelSO timeoutEvent;
        [SerializeField]
        private EmptyEventChannelSO victoryEvent;
        [SerializeField]
        private EmptyEventChannelSO gameOverEvent;
        
        // End game event is raised by dark world controller after a victory or a game over event
        [SerializeField]
        private EmptyEventChannelSO endGameEvent;
        [SerializeField]
        private IntEventChannelSO lifesUpdatedEvent;
        [SerializeField]
        private IntEventChannelSO coinsUpdatedEvent;
        [SerializeField]
        private FloatEventChannelSO healthUpdatedEvent;
        [SerializeField]
        private FloatEventChannelSO timeUpdatedEvent;
        [SerializeField]
        private StringEventChannelSO roundMessageEvent;

        // Handled events
        [SerializeField]
        private EmptyEventChannelSO roundInitializedEvent;
        [SerializeField]
        private EmptyEventChannelSO playerKilledEvent;
        [SerializeField]
        private EmptyEventChannelSO defeatEvent;
        [SerializeField]
        private GameObjectEventChannelSO enemyKilledEvent;
        [SerializeField]
        private EmptyEventChannelSO lightSceneEvent;
        [SerializeField]
        private EmptyEventChannelSO darkSceneEvent;
        [SerializeField]
        private EmptyEventChannelSO backToDarkWorldEvent;
        [SerializeField]
        private EmptyEventChannelSO backToLightWorldEvent;

        [SerializeField]
        private InputReaderSO inputReaderSO;

        [SerializeField]
        private GameParametersSO gameParameters;
        [SerializeField]
        private PlayerParametersSO playerParameters;
        [SerializeField]
        private PlayerDataSO playerData;
        [SerializeField]
        private GameDataSO gameData;

        [SerializeField]
        private float timeBeforeNextWave;
        [SerializeField]

        private bool roundInitialized;


        private void OnEnable()
        {
            Debug.Log("GameManager OnEnable");
            if (darkWorldManagerLoadedEvent != null)
            {
                darkWorldManagerLoadedEvent.OnEventRaised += HandleDarkWorldManagerLoadedEvent;
            }
            if (roundInitializedEvent != null)
            {
                roundInitializedEvent.OnEventRaised += HandleRoundInitializedEvent;
            }
            if (askNextRoundEvent != null)
            {
                askNextRoundEvent.OnEventRaised += NextRound;
            }
            if (askSpawnWaveEvent != null)
            {
                askSpawnWaveEvent.OnEventRaised += SpawnWave;
            }
            if (timeoutEvent != null)
            {
                timeoutEvent.OnEventRaised += HandleTimeoutEvent;
            }
            if (playerKilledEvent != null)
            {
                playerKilledEvent.OnEventRaised += HandlePlayerKilledEvent;
            }
            if (defeatEvent != null)
            {
                defeatEvent.OnEventRaised += HandleDefeatEvent;
            }
            if (endGameEvent != null)
            {
                endGameEvent.OnEventRaised += HandleEndGameEvent;
            }
            if (enemyKilledEvent != null)
            {
                enemyKilledEvent.OnEventRaised += HandleEnemyKilledEvent;
            }
            if (lightSceneEvent != null)
            {
                lightSceneEvent.OnEventRaised += HandleLightSceneEvent;
            }
            if (darkSceneEvent != null)
            {
                darkSceneEvent.OnEventRaised += HandleDarkSceneEvent;
            }
        }

        private void OnDisable()
        {
            Debug.Log("GameManager OnDisable");
            if (darkWorldManagerLoadedEvent != null)
            {
                darkWorldManagerLoadedEvent.OnEventRaised -= HandleDarkWorldManagerLoadedEvent;
            }
            if (roundInitializedEvent != null)
            {
                roundInitializedEvent.OnEventRaised -= HandleRoundInitializedEvent;
            }
            if (askNextRoundEvent != null)
            {
                askNextRoundEvent.OnEventRaised -= NextRound;
            }
            if (askSpawnWaveEvent != null)
            {
                askSpawnWaveEvent.OnEventRaised -= SpawnWave;
            }
            if (timeoutEvent != null)
            {
                timeoutEvent.OnEventRaised -= HandleTimeoutEvent;
            }
            if (playerKilledEvent != null)
            {
                playerKilledEvent.OnEventRaised -= HandlePlayerKilledEvent;
            }
            if (defeatEvent != null)
            {
                defeatEvent.OnEventRaised -= HandleDefeatEvent;
            }
            if (endGameEvent != null)
            {
                endGameEvent.OnEventRaised -= HandleEndGameEvent;
            }
            if (enemyKilledEvent != null)
            {
                enemyKilledEvent.OnEventRaised -= HandleEnemyKilledEvent;
            }
            if (lightSceneEvent != null)
            {
                lightSceneEvent.OnEventRaised -= HandleLightSceneEvent;
            }
            if (darkSceneEvent != null)
            {
                darkSceneEvent.OnEventRaised -= HandleDarkSceneEvent;
            }
        }

        private void Start()
        {
            if (gameParameters == null)
            {
                Debug.Log("Game Parameters is null");
                return;
            }
            if (gameData == null)
            {
                Debug.Log("Game Data is null");
            }

            gameData.RoundTimeDecreasing = false;
            // Loading dark world scene
            //SceneManager.LoadScene("DarkWorld", LoadSceneMode.Additive);
            HandleDarkSceneEvent();
        }

        private void HandleDarkWorldManagerLoadedEvent()
        {
            InitializeFirstRound();
            timeBeforeNextWave = 0.0f;
            roundInitialized = false;
        }

        private void InitializeFirstRound()
        {
            gameData.RemainingEnemies = 0;
            gameData.CurrentRoundIndex = 0;
            gameData.CurrentWaveIndex = 0;
            gameData.CurrentRoundTimer = gameParameters.Rounds[gameData.CurrentRoundIndex].RoundDuration;
            timeUpdatedEvent?.RaiseEvent(gameObject, gameData.CurrentRoundTimer / gameParameters.Rounds[gameData.CurrentRoundIndex].RoundDuration * 100);
            playerData.CurrentHealth = playerParameters.StartHealth;
            healthUpdatedEvent?.RaiseEvent(gameObject, playerData.CurrentHealth);
            playerData.CurrentLifesNumber = playerParameters.StartLifesNumber;
            playerData.Invulnerable = playerParameters.InvulnerableAtStartup;
            lifesUpdatedEvent?.RaiseEvent(gameObject, playerData.CurrentLifesNumber);
            Debug.Log("InitializeFirstRound: reinitializing player coins");
            playerData.CollectedCoins = playerParameters.StartCoins;
            coinsUpdatedEvent?.RaiseEvent(gameObject, playerData.CollectedCoins);
            //roundMessageEvent?.RaiseEvent(gameObject, "New round");
            nextRoundEvent?.RaiseEvent();
        }



        // When player dies (but no Game Over)
        private void NewRound()
        {
            gameData.RemainingEnemies = 0;
            gameData.CurrentWaveIndex = 0;
            gameData.CurrentRoundTimer = gameParameters.Rounds[gameData.CurrentRoundIndex].RoundDuration;
            timeUpdatedEvent?.RaiseEvent(gameObject, gameData.CurrentRoundTimer / gameParameters.Rounds[gameData.CurrentRoundIndex].RoundDuration * 100);
            playerData.CurrentHealth = playerParameters.StartHealth;
            playerData.Invulnerable = playerParameters.InvulnerableAtStartup;
            healthUpdatedEvent?.RaiseEvent(gameObject, playerData.CurrentHealth);
            Debug.Log("Spawning round "+(gameData.CurrentRoundIndex+1));
            nextRoundEvent?.RaiseEvent();
        }

        private void NextRound()
        {
            Debug.Log("NextRound");
            gameData.RemainingEnemies = 0;
            gameData.CurrentWaveIndex = 0;
            gameData.CurrentRoundIndex++;
            Debug.Log("Current round index: "+ gameData.CurrentRoundIndex);
            Debug.Log("Round list length: "+ gameParameters.Rounds.Count);
            gameData.CurrentRoundTimer = gameParameters.Rounds[gameData.CurrentRoundIndex].RoundDuration;
            timeUpdatedEvent?.RaiseEvent(gameObject, gameData.CurrentRoundTimer / gameParameters.Rounds[gameData.CurrentRoundIndex].RoundDuration * 100);
            Debug.Log("Spawning round "+(gameData.CurrentRoundIndex+1));
            nextRoundEvent?.RaiseEvent();
        }



        private void HandleTimeoutEvent()
        {
            if (gameData.CurrentRoundIndex == gameParameters.Rounds.Count - 1)
            {
                Victory();
            }
            else
            {
                NextRound();
            }
        }

        private void Victory()
        {
            //Debug.Log("Victory");
            
            // TODO: exit game
            InitializeFirstRound();
        }

        private void GameOver()
        {
            Debug.Log("Game Over");
            gameOverEvent?.RaiseEvent();
            // TODO: exit game or retry question
            InitializeFirstRound();
        }

        private void Update()
        {
            if (roundInitialized)
            {
                HandleEnemyWaves();
            }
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

            Debug.Log("CurrentWaveIndex:"+gameData.CurrentWaveIndex);
            Debug.Log("Waves count:"+round.Waves.Count);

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

            Debug.Log("Spawning wave "+ (gameData.CurrentWaveIndex + 1));
            
            gameData.KilledEnemiesInWave = 0;
            for (int i = 0; i< wave.EnemiesNumber; i++)
            {
                spawnEnemyEvent?.RaiseEvent();
            }
            gameData.CurrentWaveIndex++;

            timeBeforeNextWave = 0.0f;
        }



        private void HandleRoundInitializedEvent()
        {
            Debug.Log("Spawning round "+(gameData.CurrentRoundIndex+1));
            gameData.RoundTimeDecreasing = true;
            SpawnWave();
            roundInitialized = true;
        }

        private void HandlePlayerKilledEvent()
        {
            
        }

        private void HandleDefeatEvent()
        {
            // TODO: display transition and message
            if (playerData.CurrentLifesNumber <= 0)
            {
                GameOver();
            }
            else
            {
                playerData.CurrentLifesNumber--;
                lifesUpdatedEvent?.RaiseEvent(gameObject, playerData.CurrentLifesNumber);
                NewRound();
            }
        }

        private void HandleEndGameEvent()
        {
            InitializeFirstRound();
        }

        private void HandleEnemyKilledEvent(GameObject enemyGO)
        {

        }

        private void HandleLightSceneEvent()
        {
            Debug.Log("Changing current scene to LightWorld");
            StartCoroutine(LoadLightScene());
        }

        private IEnumerator LoadLightScene()
        {
            Scene darkScene = SceneManager.GetSceneByName("DarkWorld");

            if (!darkScene.IsValid() || !darkScene.isLoaded)
            {
                Debug.LogError("Dark scene isn't loaded.");
                yield break;
            }

            // Hide and suspend dark world
            foreach (GameObject root in darkScene.GetRootGameObjects())
            {
                root.SetActive(false);
            }

            const string lightSceneName = "LightWorld";
            Scene lightScene = SceneManager.GetSceneByName(lightSceneName);

            if (!lightScene.IsValid() || !lightScene.isLoaded)
            {
                AsyncOperation load = SceneManager.LoadSceneAsync("LightWorld", LoadSceneMode.Additive);
                if (load == null)
                {
                    Debug.LogError($"Could not start loading scene '{lightSceneName}'");
                    yield break;
                }

                yield return load;
            }

            lightScene = SceneManager.GetSceneByName(lightSceneName);

            if (lightScene.IsValid() && lightScene.isLoaded)
            {
                Debug.Log("LightScene is loaded");
                foreach (GameObject root in lightScene.GetRootGameObjects())
                {
                    root.SetActive(true);
                }
                SceneManager.SetActiveScene(lightScene);
                gameData.RoundTimeDecreasing = false;
            }
            else
            {
                Debug.Log("Lightscene invalid or not loaded");
            }
        }

        private void HandleDarkSceneEvent()
        {
            Debug.Log("Changing current scene to DarkWorld");
            StartCoroutine(LoadDarkScene());
        }

        private IEnumerator LoadDarkScene()
        {
            Scene lightScene = SceneManager.GetSceneByName("LightWorld");

            if (lightScene.IsValid() || lightScene.isLoaded)
            {
                foreach (GameObject root in lightScene.GetRootGameObjects())
                {
                    root.SetActive(false);
                }
            }

            Scene darkScene = SceneManager.GetSceneByName("DarkWorld");
            if (!darkScene.IsValid() || !darkScene.isLoaded)
            {
                AsyncOperation load = SceneManager.LoadSceneAsync("DarkWorld", LoadSceneMode.Additive);

                yield return load;   
            }

            if (darkScene.IsValid() && darkScene.isLoaded)
            {
                Debug.Log("Dark scene loaded and valid");
                foreach (GameObject root in darkScene.GetRootGameObjects())
                {
                    root.SetActive(true);
                }
                SceneManager.SetActiveScene(darkScene);
                coinsUpdatedEvent?.RaiseEvent(gameObject, playerData.CollectedCoins);
                lifesUpdatedEvent?.RaiseEvent(gameObject, playerData.CurrentLifesNumber);
                healthUpdatedEvent?.RaiseEvent(gameObject, playerData.CurrentHealth);
                gameData.RoundTimeDecreasing = true;
            }
        }
    }    
}


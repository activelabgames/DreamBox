using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DreamBox
{
    public class GameManager : MonoBehaviour
    {
        // Raised Events
        [SerializeField]
        private EmptyEventChannelSO newRoundEvent;
        [SerializeField]
        private EmptyEventChannelSO backFromLightSceneEvent;
        [SerializeField]
        private EmptyEventChannelSO backFromDarkSceneEvent;
        // Handled events
        [SerializeField]
        private EmptyEventChannelSO playGameEvent;
        [SerializeField]
        private EmptyEventChannelSO creditsEvent;
        [SerializeField]
        private EmptyEventChannelSO exitGameEvent;
        [SerializeField]
        private EmptyEventChannelSO victoryEvent;
        [SerializeField]
        private EmptyEventChannelSO gameOverEvent;
        [SerializeField]
        private EmptyEventChannelSO lightSceneEvent;
        [SerializeField]
        private EmptyEventChannelSO darkSceneEvent;
        [SerializeField]
        private InputReaderSO inputReaderSO;

        [SerializeField]
        private GameParametersSO gameParameters;
        [SerializeField]
        private GameDataSO gameData;
        [SerializeField]
        private PlayerParametersSO playerParameters;
        [SerializeField]
        private PlayerDataSO playerData;


        private void OnEnable()
        {
            Debug.Log("GameManager OnEnable");
            if (playGameEvent != null)
            {
                playGameEvent.OnEventRaised += HandlePlayGameEvent;
            }
            if (creditsEvent != null)
            {
                creditsEvent.OnEventRaised += HandleCreditsEvent;
            }
            if (exitGameEvent != null)
            {
                exitGameEvent.OnEventRaised += HandleExitGameEvent;
            }
            if (lightSceneEvent != null)
            {
                lightSceneEvent.OnEventRaised += HandleLightSceneEvent;
            }
            if (darkSceneEvent != null)
            {
                darkSceneEvent.OnEventRaised += HandleDarkSceneEvent;
            }
            if (gameOverEvent != null)
            {
                gameOverEvent.OnEventRaised += HandleGameOverEvent;
            }
            if (victoryEvent != null)
            {
                victoryEvent.OnEventRaised += HandleVictoryEvent;
            }
        }

        private void OnDisable()
        {
            Debug.Log("GameManager OnDisable");
            if (playGameEvent != null)
            {
                playGameEvent.OnEventRaised -= HandlePlayGameEvent;
            }
            if (creditsEvent != null)
            {
                creditsEvent.OnEventRaised -= HandleCreditsEvent;
            }
            if (exitGameEvent != null)
            {
                exitGameEvent.OnEventRaised -= HandleExitGameEvent;
            }
            if (lightSceneEvent != null)
            {
                lightSceneEvent.OnEventRaised -= HandleLightSceneEvent;
            }
            if (darkSceneEvent != null)
            {
                darkSceneEvent.OnEventRaised -= HandleDarkSceneEvent;
            }
            if (gameOverEvent != null)
            {
                gameOverEvent.OnEventRaised -= HandleGameOverEvent;
            }
            if (victoryEvent != null)
            {
                victoryEvent.OnEventRaised -= HandleVictoryEvent;
            }
        }

        private void HandlePlayGameEvent()
        {
            StartCoroutine(PlayGameRoutine());
        }

        private IEnumerator PlayGameRoutine()
        {
            Scene mainMenuScene = SceneManager.GetSceneByName("MainMenuScene");
            if (mainMenuScene.IsValid() && mainMenuScene.isLoaded)
            {
                AsyncOperation unload = SceneManager.UnloadSceneAsync("MainMenuScene");
                if (unload == null)
                {
                    Debug.LogError($"Could not start unloading scene '{"MainMenuScene"}'");
                    yield break;
                }

                yield return unload;
            }
            StartCoroutine(LoadDarkScene(true));
        }

        private void HandleCreditsEvent()
        {
            
        }

        private void HandleExitGameEvent()
        {
            Application.Quit();
        }

        private void Start()
        {
            Debug.Log("GameManager: Start");
            if (gameParameters == null)
            {
                Debug.Log("Game Parameters is null");
                return;
            }
            if (gameData == null)
            {
                Debug.Log("Game Data is null");
            }

            if (playerParameters == null)
            {
                Debug.Log("Player Parameters is null");
                return;
            }
            if (playerData == null)
            {
                Debug.Log("Player Data is null");
            }

            StartCoroutine(LoadMainMenuScene());
            //StartCoroutine(LoadDarkScene(true));
        }

        private IEnumerator LoadMainMenuScene()
        {
            const string mainMenuSceneName = "MainMenuScene";

            Scene mainMenuScene = SceneManager.GetSceneByName(mainMenuSceneName);

            if (!mainMenuScene.IsValid() || !mainMenuScene.isLoaded)
            {
                AsyncOperation load = SceneManager.LoadSceneAsync(mainMenuSceneName, LoadSceneMode.Additive);
                if (load == null)
                {
                    Debug.LogError($"Could not start loading scene '{mainMenuSceneName}'");
                    yield break;
                }

                yield return load;
            }
        }



        private void HandleGameOverEvent()
        {
            StartCoroutine(LoadMainMenuScene());
        }

        private void HandleVictoryEvent()
        {
            StartCoroutine(LoadMainMenuScene());
        }

        private void HandleLightSceneEvent()
        {
            Debug.Log("Changing current scene to LightWorld");
            StartCoroutine(LoadLightScene());
        }

        private IEnumerator LoadLightScene()
        {
            bool backFromDarkScene = false;
            Scene darkScene = SceneManager.GetSceneByName("DarkWorld");

            if (darkScene.IsValid() && darkScene.isLoaded)
            {
                backFromDarkScene = true;
                // Hide and suspend dark world
                foreach (GameObject root in darkScene.GetRootGameObjects())
                {
                    root.SetActive(false);
                }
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
            }

            if (backFromDarkScene)
            {
                backFromDarkSceneEvent?.RaiseEvent();
            }
        }

        private void HandleDarkSceneEvent()
        {
            Debug.Log("Changing current scene to DarkWorld");
            StartCoroutine(LoadDarkScene(false));
        }

        private IEnumerator LoadDarkScene(bool first = true)
        {
            Scene lightScene = SceneManager.GetSceneByName("LightWorld");
            bool backFromLightScene = false;

            if (lightScene.IsValid() || lightScene.isLoaded)
            {
                if (!first)
                {
                    backFromLightScene = true;
                }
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

            darkScene = SceneManager.GetSceneByName("DarkWorld");

            if (darkScene.IsValid() && darkScene.isLoaded)
            {
                Debug.Log("Dark scene loaded and valid");
                foreach (GameObject root in darkScene.GetRootGameObjects())
                {
                    root.SetActive(true);
                }
                SceneManager.SetActiveScene(darkScene);
            }

            if (backFromLightScene)
            {
                backFromLightSceneEvent?.RaiseEvent();
            }
            else
            {
                newRoundEvent?.RaiseEvent();
            }
        }
    }    
}


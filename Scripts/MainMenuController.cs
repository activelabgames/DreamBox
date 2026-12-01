using UnityEngine;
using UnityEngine.UIElements;
using Unity.Properties;

namespace DreamBox
{
    public class MainMenuController : MonoBehaviour
    {
        // Raised events
        [SerializeField]
        private EmptyEventChannelSO playGameEvent;
        [SerializeField]
        private EmptyEventChannelSO creditsEvent;
        [SerializeField]
        private EmptyEventChannelSO exitGameEvent;


        [SerializeField]
        private GameParametersSO gameParameters;

        [SerializeField]
        private UIDocument mainMenuDocument;

        [SerializeField]
        private VisualTreeAsset mainMenuVT;
        [SerializeField]
        private VisualTreeAsset creditsVT;
        [SerializeField]
        private VisualTreeAsset referencesVT;

        [SerializeField]
        private AudioSource audioSource;

        private void OnEnable()
        {
            Debug.Log("MainMenuController: OnEnable");
            var toggle = mainMenuDocument.rootVisualElement.Q<Toggle>("Music");

            toggle.dataSource = gameParameters;
            toggle.SetBinding("value", new DataBinding
            {
                dataSourcePath = new PropertyPath(nameof(GameParametersSO.MusicEnabled)),
                bindingMode = BindingMode.TwoWay
            });
            
        }
        private void Start()
        {
            Debug.Log("MainMenuController: Start");
            if(mainMenuDocument == null)
            {
                Debug.LogError("Main menu document is null.");
                return;
            }

            var root = mainMenuDocument.rootVisualElement;

            if (root == null)
            {
                Debug.LogError("Root element is null.");
                return;
            }

            var playButton = root.Q<Button>("Play");
            var creditsButton = root.Q<Button>("Credits");
            var exitButton = root.Q<Button>("Exit");

            if (playButton == null)
            {
                Debug.LogError("Play button is null.");
                return;
            }

            if (creditsButton == null)
            {
                Debug.LogError("Credits button is null.");
                return;
            }

            if (exitButton == null)
            {
                Debug.LogError("Exit button is null.");
                return;
            }

            playButton.clicked += Play;
            creditsButton.clicked += Credits;
            exitButton.clicked += Exit;
        }

        private void Update()
        {
            HandleMusic();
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

        private void Play()
        {
            playGameEvent?.RaiseEvent();
        }
        private void Credits()
        {
            mainMenuDocument.visualTreeAsset = creditsVT;
            var creditRoot = mainMenuDocument.rootVisualElement;
            var nextButton = creditRoot.Q<Button>("NextButton");

            if (nextButton == null)
            {
                Debug.LogError("Next button is null.");
            }

            nextButton.clicked += Next;

        }

        private void Next()
        {
            Debug.Log("Next");
            mainMenuDocument.visualTreeAsset = referencesVT;
            var referencesRoot = mainMenuDocument.rootVisualElement;
            var nextButton = referencesRoot.Q<Button>("NextButton");

            if (nextButton == null)
            {
                Debug.LogError("Next button is null.");
            }

            nextButton.clicked += Next2;
        }

        private void Next2()
        {
            mainMenuDocument.visualTreeAsset = mainMenuVT;
            var root = mainMenuDocument.rootVisualElement;

            if (root == null)
            {
                Debug.LogError("Root element is null.");
                return;
            }

            var playButton = root.Q<Button>("Play");
            var creditsButton = root.Q<Button>("Credits");
            var exitButton = root.Q<Button>("Exit");

            if (playButton == null)
            {
                Debug.LogError("Play button is null.");
                return;
            }

            if (creditsButton == null)
            {
                Debug.LogError("Credits button is null.");
                return;
            }

            if (exitButton == null)
            {
                Debug.LogError("Exit button is null.");
                return;
            }

            playButton.clicked += Play;
            creditsButton.clicked += Credits;
            exitButton.clicked += Exit;
        }

        private void Exit()
        {
            exitGameEvent?.RaiseEvent();
        }
    }
    
}


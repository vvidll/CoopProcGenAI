using _Project.Scripts.NetworkingScripts;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _Project.Scripts.UIScripts
{
    public class GameMenu : MonoBehaviour
    {
        [SerializeField] Button continueBtn;

        [SerializeField] Button exitMainMenu;
        [SerializeField] Button exitGame;

        [SerializeField] GameObject gameMenuWindow;

        public const string sceneName = "MenuScene";

        int countPressEscape = 0;

        private void Awake()
        {
            continueBtn.onClick.AddListener(() =>
            {
                HideGameMenu();
            });

            exitMainMenu.onClick.AddListener(() =>
            {
                NetworkManager.Singleton.Shutdown();

                SceneTransition.Instance.RegisterCallbacks();
                SceneTransition.Instance.SwitchScene(sceneName);
            });

            exitGame.onClick.AddListener(() =>
            {
                Application.Quit();
            });
        }

        private void Update()
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                switch (countPressEscape)
                {
                    case 0:
                        gameMenuWindow.SetActive(true);

                        Time.timeScale = 0;

                        Cursor.lockState = CursorLockMode.None;
                        Cursor.visible = true;

                        countPressEscape = 1;
                        break;

                    case 1:
                        HideGameMenu();
                        break;

                }

            }
        }

        void HideGameMenu()
        {
            gameMenuWindow.SetActive(false);

            Time.timeScale = 1;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            countPressEscape = 0;
        }
    }
}
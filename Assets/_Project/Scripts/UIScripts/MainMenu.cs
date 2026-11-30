using UnityEngine;
using UnityEngine.UI;

namespace _Project.Scripts.UIScripts
{
    public class MainMenu : MonoBehaviour
    {
        [Header("Exit from Game")]
        [SerializeField] Button exitGameBtn;

        [Header("Menu Window")]
        [SerializeField] GameObject menuWindow;

        [Header("Coop Window")]
        [SerializeField] GameObject coopWindow;

        [Header("Lobby Window")]
        [SerializeField] GameObject lobbyWindow;

        [Header("Select Color Window")]
        [SerializeField] GameObject selectColorWindow;
        [SerializeField] Button changeColorBtn;
        [SerializeField] Button closeSelectColorWindowBtn;

        private void Awake()
        {
            changeColorBtn.onClick.AddListener(() =>
            {
                selectColorWindow.SetActive(true);
            });

            closeSelectColorWindowBtn.onClick.AddListener(() =>
            {
                selectColorWindow.SetActive(false);
            });

            exitGameBtn.onClick.AddListener(() =>
            {
                Application.Quit();
            });
        }

        /// <summary>
        /// if key Escape pressed
        /// </summary>
        /*private void Update()
        {

            if (Keyboard.current.escapeKey.wasPressedThisFrame) 
            {

            }
        }*/

        /// <summary>
        /// onClick -> CoopGame
        /// </summary>
        public void ShowCoopInfo()
        {
            menuWindow.SetActive(false);
            coopWindow.SetActive(true);
        }

        /// <summary>
        /// onClick -> Exit to MainMenu
        /// </summary>
        public void HideCoopInfo()
        {
            coopWindow.SetActive(false);
            menuWindow.SetActive(true);
        }

        /// <summary>
        /// onClick -> for Create Lobby and Connect to Lobby
        /// </summary>
        public void ShowLobby()
        {
            coopWindow.SetActive(false);

            lobbyWindow.SetActive(true);
        }

        /// <summary>
        /// NetworkManagerUI class -> for Disconnect from Lobby
        /// </summary>
        public void HideLobby()
        {

            lobbyWindow.SetActive(false);

            coopWindow.SetActive(true);
        }
    }
}
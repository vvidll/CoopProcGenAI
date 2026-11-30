using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace _Project.Scripts.CamerScripts
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] Transform playerBody;

        [SerializeField] Camera camera;

        [SerializeField] float sensivity = 100f;

        float yRotation = 0f;

        private void Awake()
        {
            if (SceneManager.GetActiveScene().name == "GameScene")
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        private void Update()
        {
            RotateBody();
        }

        public void RotateBody()
        {
            float mouseX = Mouse.current.delta.x.ReadValue() * sensivity * Time.deltaTime;
            float mouseY = Mouse.current.delta.y.ReadValue() * sensivity * Time.deltaTime;

            yRotation -= mouseY;
            yRotation = Mathf.Clamp(yRotation, -50f, 50f);

            camera.transform.localRotation = Quaternion.Euler(yRotation, 0f, 0f);

            playerBody.Rotate(Vector3.up * mouseX);

        }
    }
}
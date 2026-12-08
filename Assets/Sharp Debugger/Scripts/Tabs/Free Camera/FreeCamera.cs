using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

namespace Sharp
{
    /// <summary>
    /// Testing script for the movement and rotation aspects of the Free Camera.
    /// Can also set Speed and Sensitivity.
    /// </summary>
    internal class FreeCamera : MonoBehaviour
    {   
        [SerializeField] private Camera main_camera;
        private Camera _freecamera;
        private PlayerInput _inputs;
        private float _camera_pitch;
        private float _camera_yaw;

        private bool _camera_enabled = false;
        private bool _freecam_initialized = false;
        private bool _paused_cam = false;
        private Vector3 _input_vector;

        public bool CamEnableState => _camera_enabled;

        public float CameraSensitivity = 0.1f;

        public float CurrentSpeed = 5;

        private void Awake()
        {
            _freecamera = GetComponent<Camera>();
            _inputs = GetComponent<PlayerInput>();
        }

        /// <summary>
        /// Attempt to bind to the currently active 'main' camera.
        /// Called before toggling the free camera, since we cannot guarantee that the main
        /// camera is the same from boot to the moment the free camera is toggled.
        /// </summary>
        /// <returns>True if binding was successful. False if the main camera could not be found.</returns>
        private bool TryFindCamera()
        {
            if (Camera.main == null)
                return false;

            main_camera = Camera.main;

            // In the future, these are going to be parameters changable in the settings menu.
            _freecamera.fieldOfView = main_camera.fieldOfView;
            _freecamera.nearClipPlane = main_camera.nearClipPlane;
            _freecamera.farClipPlane = main_camera.farClipPlane;
            _freecamera.enabled = false;
            _inputs.enabled = false;

            return true;
        }

        // Working on moving this to the Input Action Asset
        private void Update()
        {
            if (main_camera == null || _freecamera == null)
                return;

            if (!_camera_enabled)
                return;

            if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
            {
                TogglePause();
                return;
            }

            if (_paused_cam)
                return;

            _freecamera.transform.Translate(_input_vector * CurrentSpeed * Time.deltaTime);
        }

        public void TogglePause()
        {
            _paused_cam = !_paused_cam;

            if (_paused_cam)
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;

                _inputs.enabled = false;
            }
            else
            {
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;

                _inputs.enabled = true;
            }
        }

        public void ToggleFreecam()
        {
            if (!_camera_enabled)
            {
                if (!TryFindCamera())
                {
                    throw new InvalidOperationException("Could not find a main camera to replace with the free camera!");
                }
            }

            SetFreeCameraEnabled(!_camera_enabled);
        }

        public void SetFreeCameraEnabled(bool enabled)
        {
            _camera_enabled = enabled;

            if (_camera_enabled)
            {
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;

                _freecamera.enabled = true;
                _inputs.enabled = true;
                main_camera.enabled = false;

                if (!_freecam_initialized)
                {
                    _freecamera.transform.SetPositionAndRotation(
                        main_camera.transform.position, main_camera.transform.rotation
                    );

                    _freecam_initialized = true;
                }
            }
            else
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;

                _freecamera.enabled = false;
                _inputs.enabled = false;
                main_camera.enabled = true;
            }
        }
        /// <summary>
        ///  Handles mouse input for looking around on the Free Camera.
        /// </summary>
        /// <param name="callback_context">The context provided to the callback function.</param>
        public void OnRotation(InputAction.CallbackContext callback_context)
        {
            if (!_camera_enabled || _paused_cam)
                return;

            Vector2 MouseInput = callback_context.ReadValue<Vector2>();

            _camera_yaw += MouseInput.x * CameraSensitivity;
            _camera_pitch -= Mathf.Clamp(MouseInput.y * CameraSensitivity, -90f, 90f);
            
            _freecamera.transform.rotation = Quaternion.Euler(_camera_pitch, _camera_yaw, 0);
        }

        /// <summary>
        /// Handles updating the input vector for WASD movement on the Free Camera.
        /// </summary>
        /// <param name="callback_context">The context provided to the callback function.</param>
        public void OnMovement(InputAction.CallbackContext callback_context)
        {
            if (!_camera_enabled || _paused_cam) 
                return;
            _input_vector = callback_context.ReadValue<Vector3>();
        }

    }
}

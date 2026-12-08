using Sharp.Core;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Sharp
{
    /// <summary>
    /// The class responsible for orchestrating behaviour of windows.
    /// Handles the 'toggle debugger' keybind.
    /// </summary>
    internal class WindowManager : BaseSharpBehaviour
    {
        private SharpInputs _inputs;
        private BaseWindow[] _windows;
        private bool _is_shown;
        private CursorLockMode _cursor_mode_on_return;

        protected override void Awake()
        {
            base.Awake();

            _inputs = new();
            _inputs.Debug.Toggle.performed += TogglePerformed;

            _windows = GetComponentsInChildren<BaseWindow>();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            _inputs.Enable();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            _inputs.Disable();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _inputs.Dispose();
        }

        private void TogglePerformed(InputAction.CallbackContext context)
        {
            _is_shown = !_is_shown;

            // Free up the mouse cursor when displaying the debugger windows //
            if (_is_shown)
            {
                _cursor_mode_on_return = UnityEngine.Cursor.lockState;
                UnityEngine.Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                UnityEngine.Cursor.lockState = _cursor_mode_on_return;
            }

            // Iterate all declared windows and update their display mode //
            foreach (var window in _windows)
            {
                var window_style = window.ui_document.rootVisualElement.style;

                window_style.display = _is_shown switch
                {
                    false => DisplayStyle.None,
                    true => DisplayStyle.Flex,
                };
            }
        }
    }
}

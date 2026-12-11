using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input.Touch;

namespace EmptyKeys.UserInterface.Input
{
    /// <summary>
    /// Implements MonoGame specific input device
    /// </summary>
    public class MonoGameInputDevice : InputDeviceBase
    {
        private MouseStateBase mouseState = new MonoGameMouseState();
        private GamePadStateBase gamePadState = new MonoGameGamePadState();
        private MonoGameKeyboardState keyboardState = new MonoGameKeyboardState();
        private TouchStateBase touchState = new MonoGameTouchState();

        /// <summary>
        /// Gets the state of the mouse.
        /// </summary>
        /// <value>
        /// The state of the mouse.
        /// </value>
        public override MouseStateBase MouseState
        {
            get { return mouseState; }
        }

        /// <summary>
        /// Gets the state of the game pad.
        /// </summary>
        /// <value>
        /// The state of the game pad.
        /// </value>
        public override GamePadStateBase GamePadState
        {
            get { return gamePadState; }
        }

        /// <summary>
        /// Gets the state of the keyboard.
        /// </summary>
        /// <value>
        /// The state of the keyboard.
        /// </value>
        public override KeyboardStateBase KeyboardState
        {
            get { return keyboardState; }
        }

        /// <summary>
        /// Gets or sets the state of the touch.
        /// </summary>
        /// <value>
        /// The state of the touch.
        /// </value>
        public override TouchStateBase TouchState
        {
            get { return touchState; }
        }

        private InputMethodStateBase inputMethodState;

        /// <summary>
        /// Gets the state of the input method (IME), null when the game set none.
        /// </summary>
        /// <value>
        /// The state of the input method.
        /// </value>
        public override InputMethodStateBase InputMethodState
        {
            get { return inputMethodState; }
        }

        /// <summary>
        /// Sets the state of the input method (IME). MonoGame reports no compositions, so the game gives the
        /// device an implementation for its platform; null turns input methods off.
        /// </summary>
        /// <param name="state">The state of the input method.</param>
        public void SetInputMethodState(InputMethodStateBase state)
        {
            inputMethodState = state;
        }

        /// <summary>
        /// Sets the window whose typed text the keyboard reports (usually <c>Game.Window</c>), null to stop. Text boxes
        /// type with the keyboard layout of the system: national characters, dead keys, AltGr and Caps Lock work.
        /// Without a window text boxes take no text from the keyboard, so a game with text input sets it.
        /// The text is collected until the next input update of the UI. A game that stops updating the input of its
        /// UI for a while (gameplay without UI) sets null when it stops and the window again when it goes on;
        /// otherwise the keys typed in between go into the text box focused then. Setting the window discards the
        /// text collected so far.
        /// </summary>
        /// <param name="window">The window.</param>
        public void SetTextInputWindow(GameWindow window)
        {
            keyboardState.SetTextInputWindow(window);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MonoGameInputDevice"/> class.
        /// </summary>
        public MonoGameInputDevice()
            : base()
        {
            TouchPanel.EnabledGestures = GestureType.Tap | GestureType.HorizontalDrag |
                GestureType.VerticalDrag;
        }

        /// <inheritdoc/>
        public override bool HasVirtualKeyboard
        {
            get { return false; }
        }

        /// <inheritdoc/>
        public override void ShowVirtualKeyboard(Action<string> onSuccess, Action onCancel = null, string defaultText = null, string title = null, int maxLength = 0)
        {            
        }

        /// <inheritdoc/>
        public override void Update()
        {
        }
    }
}

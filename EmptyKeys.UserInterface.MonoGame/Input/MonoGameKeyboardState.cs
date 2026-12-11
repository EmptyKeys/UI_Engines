using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace EmptyKeys.UserInterface.Input
{
    /// <summary>
    /// Implements MonoGame specific keyboard state. The keyboard reports the text the window set by
    /// <see cref="SetTextInputWindow"/> types, with the keyboard layout of the system; without a window text boxes
    /// take no text from the keyboard.
    /// </summary>
    public class MonoGameKeyboardState : KeyboardStateBase
    {
        private readonly StringBuilder pendingText = new StringBuilder();
        private KeyboardState state;
        private GameWindow textWindow;
        private string typedText;

        /// <summary>
        /// Initializes a new instance of the <see cref="MonoGameKeyboardState"/> class.
        /// </summary>
        public MonoGameKeyboardState()
            : base()
        {
        }

        /// <summary>
        /// Gets the text the window typed since the last update.
        /// </summary>
        /// <value>
        /// The typed text.
        /// </value>
        public override string TypedText
        {
            get { return typedText; }
        }

        /// <summary>
        /// Sets the window whose text input the keyboard reports (the <c>TextInput</c> event of the game window),
        /// null to stop.
        /// </summary>
        /// <param name="window">The window.</param>
        public void SetTextInputWindow(GameWindow window)
        {
            if (textWindow != null)
            {
                textWindow.TextInput -= OnWindowTextInput;
            }

            textWindow = window;
            pendingText.Clear();
            typedText = null;
            if (textWindow != null)
            {
                textWindow.TextInput += OnWindowTextInput;
            }
        }

        private void OnWindowTextInput(object sender, Microsoft.Xna.Framework.TextInputEventArgs e)
        {
            pendingText.Append(e.Character);
        }

        /// <summary>
        /// Determines whether [is key pressed] [the specified key code].
        /// </summary>
        /// <param name="keyCode">The key code.</param>
        /// <returns></returns>
        public override bool IsKeyPressed(KeyCode keyCode)
        {
            Keys key = (Keys)(int)keyCode;
            return state.IsKeyDown(key);
        }

        /// <summary>
        /// Updates this instance.
        /// </summary>
        public override void Update()
        {
            state = Microsoft.Xna.Framework.Input.Keyboard.GetState();
            typedText = pendingText.Length > 0 ? pendingText.ToString() : null;
            pendingText.Clear();
        }
    }
}

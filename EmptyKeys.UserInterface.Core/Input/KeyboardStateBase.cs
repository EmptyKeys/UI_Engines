
namespace EmptyKeys.UserInterface.Input
{
    /// <summary>
    /// Implements abstract keyboard state
    /// </summary>
    public abstract class KeyboardStateBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="KeyboardStateBase"/> class.
        /// </summary>
        public KeyboardStateBase()
        {
        }

        /// <summary>
        /// Determines whether [is key pressed] [the specified key code].
        /// </summary>
        /// <param name="keyCode">The key code.</param>
        /// <returns></returns>
        public abstract bool IsKeyPressed(KeyCode keyCode);

        /// <summary>
        /// Gets the text typed since the last <see cref="Update"/>, as the keyboard layout of the operating system
        /// makes it (national characters, dead keys, AltGr, Caps Lock); null or empty when there is none. Text boxes
        /// take their characters from it only: the pressed keys make no characters. The library ignores control
        /// characters in it: Enter, Tab, Backspace, Escape and Control shortcuts work as keys. An implementation
        /// collects the text until the next <see cref="Update"/>; while it is not updated for a while (the game
        /// does not update the input of its UI) it must stop collecting or discard the text, or the keys typed in
        /// between go into the text box focused at the next update.
        /// </summary>
        /// <value>
        /// The typed text.
        /// </value>
        public virtual string TypedText
        {
            get { return null; }
        }

        /// <summary>
        /// Updates this instance.
        /// </summary>
        public abstract void Update();
    }
}

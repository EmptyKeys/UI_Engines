using System;

namespace EmptyKeys.UserInterface.Input
{
    /// <summary>
    /// Implements abstract state of an input method (IME): the way text of languages such as Japanese, Chinese or
    /// Korean is typed. A backend reports what the input method does, the library shows the composition in the
    /// focused text box and the list of candidates, and inserts the committed text. The library reads the state once
    /// per input update.
    /// </summary>
    public abstract class InputMethodStateBase
    {
        /// <summary>
        /// Gets a value indicating whether an input method takes the keys now (for example Japanese mode is on).
        /// While it does, a text box that allows composition ignores the text of the keyboard: its text comes from
        /// <see cref="CommittedText"/> only.
        /// </summary>
        /// <value>
        ///   <c>true</c> if an input method takes the keys; otherwise, <c>false</c>.
        /// </value>
        public abstract bool IsOpen { get; }

        /// <summary>
        /// Gets the composition in progress, null when there is none.
        /// </summary>
        /// <value>
        /// The composition.
        /// </value>
        public abstract CompositionState Composition { get; }

        /// <summary>
        /// Gets the text the input method produced since the last <see cref="Update"/>: committed compositions and
        /// the characters it passed through unchanged while open (digits, punctuation). Null or empty when there is
        /// none. The backend leaves out the characters of keys the library handles as keys (Enter, Tab, Backspace,
        /// Escape, Control shortcuts). While the input method is not open the backend reports no text, the keys
        /// type through the keyboard (<see cref="KeyboardStateBase.TypedText"/>).
        /// </summary>
        /// <value>
        /// The committed text.
        /// </value>
        public abstract string CommittedText { get; }

        /// <summary>
        /// Called by the library when the text box that takes input, or the place of its caret, changes.
        /// </summary>
        /// <param name="active">if set to <c>true</c> a text box has the focus.</param>
        /// <param name="allowComposition">if set to <c>false</c> the text box takes no composition (a password, a
        /// number, a read only box): the backend switches the input method off for it.</param>
        /// <param name="caretRect">The rectangle of the caret on the screen in pixels, of the start of the
        /// composition while composing. A backend can place a window of the operating system there.</param>
        /// <param name="maxLength">The maximum length of the text of the box, 0 for no limit.</param>
        public abstract void SetTarget(bool active, bool allowComposition, Rect caretRect, int maxLength);

        /// <summary>
        /// Called by the library when the user picks a candidate of the composition with the mouse.
        /// </summary>
        /// <param name="index">The index in <see cref="CompositionState.Candidates"/>.</param>
        public abstract void SelectCandidate(int index);

        /// <summary>
        /// Called by the library to end the composition without committed text (the text box lost the focus, its
        /// text was set, the mouse was pressed in it).
        /// </summary>
        public abstract void CancelComposition();

        /// <summary>
        /// Update method, called once per input update before the state is read.
        /// </summary>
        public abstract void Update();
    }
}

using System;
using System.Collections.Generic;

namespace EmptyKeys.UserInterface.Input
{
    /// <summary>
    /// Describes a composition of an input method in progress: the unfinished text, the cursor in it and the
    /// candidates the user can pick from.
    /// </summary>
    public class CompositionState
    {
        /// <summary>
        /// Gets or sets the unfinished text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets the position of the cursor in <see cref="Text"/>, from 0 to its length.
        /// </summary>
        /// <value>
        /// The index of the cursor.
        /// </value>
        public int CursorIndex { get; set; }

        /// <summary>
        /// Gets or sets the candidates in the order they are shown, null or empty when there are none (or when the
        /// operating system shows them).
        /// </summary>
        /// <value>
        /// The candidates.
        /// </value>
        public IList<string> Candidates { get; set; }

        /// <summary>
        /// Gets or sets the index of the highlighted candidate, -1 for none.
        /// </summary>
        /// <value>
        /// The selected candidate.
        /// </value>
        public int SelectedCandidate { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="CompositionState"/> class.
        /// </summary>
        public CompositionState()
        {
            Text = string.Empty;
            SelectedCandidate = -1;
        }
    }
}

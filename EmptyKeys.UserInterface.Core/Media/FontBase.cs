using System.Text;

namespace EmptyKeys.UserInterface.Media
{
    /// <summary>
    /// Implements abstract multi-render font
    /// </summary>
    public abstract class FontBase
    {
        /// <summary>
        /// Gets the line spacing.
        /// </summary>
        /// <value>
        /// The line spacing.
        /// </value>
        public abstract int LineSpacing { get; }

        /// <summary>
        /// Gets the distance from the top of a line to its baseline, in the units of <see cref="LineSpacing"/>. Text
        /// of different fonts on one line stands on a shared baseline. The default is a fixed share of the line
        /// spacing; a font that knows its glyphs gives the real value.
        /// </summary>
        /// <value>
        /// The baseline.
        /// </value>
        public virtual float Baseline
        {
            get { return LineSpacing * DefaultBaselineRatio; }
        }

        /// <summary>
        /// The share of the line spacing above the baseline when the font does not know its baseline (Segoe UI).
        /// </summary>
        protected const float DefaultBaselineRatio = 0.8f;

        /// <summary>
        /// Gets the default character.
        /// </summary>
        /// <value>
        /// The default character.
        /// </value>
        public abstract char? DefaultCharacter { get; }

        /// <summary>
        /// Gets whether the font has a glyph of the character (a character without one is drawn as the
        /// <see cref="DefaultCharacter"/>). The default is true; a font that knows its glyphs gives the real value.
        /// </summary>
        /// <param name="character">The character.</param>
        /// <returns>True when the font has a glyph of the character.</returns>
        public virtual bool HasCharacter(char character)
        {
            return true;
        }

        /// <summary>
        /// Gets or sets the spacing.
        /// </summary>
        /// <value>
        /// The spacing.
        /// </value>
        public abstract float Spacing { get; set; }

        /// <summary>
        /// Gets or sets the type of the effect.
        /// </summary>
        /// <value>
        /// The type of the effect.
        /// </value>
        public abstract FontEffectType EffectType { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="FontBase"/> class.
        /// </summary>
        /// <param name="nativeFont">The native font.</param>
        public FontBase(object nativeFont)
        {
        }

        /// <summary>
        /// Gets the native font.
        /// </summary>
        /// <returns></returns>
        public abstract object GetNativeFont();

        /// <summary>
        /// Measures the string.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="dpiScaleX">The dpi scale x.</param>
        /// <param name="dpiScaleY">The dpi scale y.</param>
        /// <returns></returns>
        public abstract Size MeasureString(string text, float dpiScaleX, float dpiScaleY);

        /// <summary>
        /// Measures the string.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="dpiScaleX">The dpi scale x.</param>
        /// <param name="dpiScaleY">The dpi scale y.</param>
        /// <returns></returns>
        public abstract Size MeasureString(StringBuilder text, float dpiScaleX, float dpiScaleY);
    }
}

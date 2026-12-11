using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EmptyKeys.UserInterface.Media
{
    /// <summary>
    /// Implements MonoGame specific font
    /// </summary>
    public class MonoGameFont : FontBase
    {
        private SpriteFont font;
        private float baseline = -1;
        private readonly Dictionary<char, bool> characters = new Dictionary<char, bool>();

        /// <summary>
        /// Gets the line spacing.
        /// </summary>
        /// <value>
        /// The line spacing.
        /// </value>
        public override int LineSpacing
        {
            get { return font.LineSpacing; }
        }

        /// <summary>
        /// Gets the distance from the top of a line to its baseline: where a capital with a flat bottom and no
        /// descender (H) stands. A font without that glyph keeps the default share of the line spacing.
        /// </summary>
        /// <value>
        /// The baseline.
        /// </value>
        public override float Baseline
        {
            get
            {
                if (baseline < 0)
                {
                    baseline = ComputeBaseline();
                }

                return baseline;
            }
        }

        private float ComputeBaseline()
        {
            SpriteFont.Glyph glyph;
            Dictionary<char, SpriteFont.Glyph> glyphs = font.GetGlyphs();
            if (glyphs.TryGetValue('H', out glyph) && glyph.BoundsInTexture.Height > 0)
            {
                // Cropping.Y is the offset of the glyph bitmap from the line top
                return glyph.Cropping.Y + glyph.BoundsInTexture.Height;
            }

            return LineSpacing * DefaultBaselineRatio;
        }

        /// <summary>
        /// Gets the default character.
        /// </summary>
        /// <value>
        /// The default character.
        /// </value>
        public override char? DefaultCharacter
        {
            get { return font.DefaultCharacter; }
        }

        /// <summary>
        /// Gets whether the sprite font has a glyph of the character.
        /// </summary>
        /// <param name="character">The character.</param>
        /// <returns>True when the font has a glyph of the character.</returns>
        public override bool HasCharacter(char character)
        {
            bool hasCharacter;
            if (!characters.TryGetValue(character, out hasCharacter))
            {
                // Characters is a list, the answer is kept
                hasCharacter = font.Characters.Contains(character);
                characters[character] = hasCharacter;
            }

            return hasCharacter;
        }

        /// <summary>
        /// Gets or sets the spacing.
        /// </summary>
        /// <value>
        /// The spacing.
        /// </value>
        public override float Spacing
        {
            get
            {
                return font.Spacing;
            }
            set
            {
                font.Spacing = value;
            }
        }

        /// <summary>
        /// Gets or sets the type of the effect.
        /// </summary>
        /// <value>
        /// The type of the effect.
        /// </value>
        public override FontEffectType EffectType
        {
            get
            {
                return FontEffectType.None;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MonoGameFont" /> class.
        /// </summary>
        /// <param name="nativeFont">The native font.</param>
        public MonoGameFont(object nativeFont)
            : base(nativeFont)
        {
            font = nativeFont as SpriteFont;
        }

        /// <summary>
        /// Gets the native font.
        /// </summary>
        /// <returns></returns>
        public override object GetNativeFont()
        {
            return font;
        }

        /// <summary>
        /// Measures the string.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="dpiScaleX">The dpi scale x.</param>
        /// <param name="dpiScaleY">The dpi scale y.</param>
        /// <returns></returns>
        public override Size MeasureString(string text, float dpiScaleX, float dpiScaleY)
        {
            Vector2 result = font.MeasureString(text);
            result.X /= dpiScaleX;
            result.Y /= dpiScaleY;
            return new Size(result.X, result.Y);
        }

        /// <summary>
        /// Measures the string.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="dpiScaleX">The dpi scale x.</param>
        /// <param name="dpiScaleY">The dpi scale y.</param>
        /// <returns></returns>
        public override Size MeasureString(StringBuilder text, float dpiScaleX, float dpiScaleY)
        {
            Vector2 result = font.MeasureString(text);
            result.X /= dpiScaleX;
            result.Y /= dpiScaleY;
            return new Size(result.X, result.Y);
        }              
    }
}
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EmptyKeys.UserInterface.Media
{
    /// <summary>
    /// Implements MonoGame specific texture. A texture the renderer created is released on the game thread, also when
    /// it is not disposed (see <see cref="GraphicsResourceReleaser"/>); a texture of the content manager stays its own.
    /// </summary>
    public class MonoGameTexture : TextureBase
    {
        private Texture2D texture;

        // the renderer created the native texture: it releases it, the content manager does not
        private bool ownsTexture;

        /// <summary>
        /// Gets the width.
        /// </summary>
        /// <value>
        /// The width.
        /// </value>
        public override int Width
        {
            get { return texture == null ? 0 : texture.Width; }
        }

        /// <summary>
        /// Gets the height.
        /// </summary>
        /// <value>
        /// The height.
        /// </value>
        public override int Height
        {
            get { return texture == null ? 0 : texture.Height; }
        }

        /// <summary>
        /// Gets the format.
        /// </summary>
        /// <value>
        /// The format.
        /// </value>
        public override TextureSurfaceFormat Format
        {
            get { return (TextureSurfaceFormat)(int)texture.Format; }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MonoGameTexture"/> class.
        /// </summary>
        /// <param name="nativeTexture">The native texture.</param>
        public MonoGameTexture(object nativeTexture)
            : base(nativeTexture)
        {
            texture = nativeTexture as Texture2D;
        }

        /// <summary>
        /// Queues the native texture of a texture the renderer created that was not disposed: the renderer disposes it
        /// on the game thread.
        /// </summary>
        ~MonoGameTexture()
        {
            if (ownsTexture)
            {
                GraphicsResourceReleaser.Release(texture);
            }
        }

        /// <summary>
        /// A texture of a native texture the renderer created and owns.
        /// </summary>
        internal static MonoGameTexture CreateOwned(Texture2D nativeTexture)
        {
            MonoGameTexture result = new MonoGameTexture(GraphicsResourceReleaser.Own(nativeTexture));
            result.ownsTexture = true;
            return result;
        }

        /// <summary>
        /// Gets the native texture.
        /// </summary>
        /// <returns></returns>
        public override object GetNativeTexture()
        {
            return texture;
        }

        /// <summary>
        /// Generates the one to one white texture
        /// </summary>
        public override void GenerateOneToOne()
        {
            if (Height != 1 || Width != 1)
            {
                return;
            }

            texture.SetData<Color>(new Color[] { Color.White });
        }

        /// <summary>
        /// Generates the solid color texture content
        /// </summary>
        /// <param name="borderThickness">The border thickness.</param>
        /// <param name="isBorder">if set to <c>true</c> [is border].</param>
        public override void GenerateSolidColor(Thickness borderThickness, bool isBorder)
        {
            Color[] data = new Color[Width * Height];

            for (int i = 0; i < data.Length; i++)
            {
                int y = (i / Width);
                int x = i - (y * Width);
                if ((borderThickness.Top > y || borderThickness.Bottom >= Height - y) ||
                    (borderThickness.Left > x || borderThickness.Right >= Width - x))
                {
                    data[i] = new Color { PackedValue = uint.MaxValue };
                }
                else
                {
                    data[i] = new Color { PackedValue = 0 };
                }
            }

            texture.SetData<Color>(data);
        }

        /// <summary>
        /// Generates the linear gradient texture content
        /// </summary>
        /// <param name="lineStart">The line start.</param>
        /// <param name="lineEnd">The line end.</param>
        /// <param name="borderThickness">The border thickness.</param>
        /// <param name="sortedStops">The sorted stops.</param>
        /// <param name="spread">The spread.</param>
        /// <param name="isBorder">if set to <c>true</c> [is border].</param>
        public override void GenerateLinearGradient(PointF lineStart, PointF lineEnd, Thickness borderThickness, List<GradientStop> sortedStops,
            GradientSpreadMethod spread, bool isBorder)
        {
            Color[] data = new Color[Width * Height];
            Color startColor = Color.Transparent;
            Color endColor = Color.Transparent;
            PointF point = new PointF();

            // the offset of a point is how far along the line its projection is, negative before the start
            double lineX = (double)lineEnd.X - lineStart.X;
            double lineY = (double)lineEnd.Y - lineStart.Y;
            double lineLength = lineX * lineX + lineY * lineY;

            int index = 0;
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    point.Y = y;
                    point.X = x;
                    if ((borderThickness.Top > point.Y || borderThickness.Bottom >= Height - point.Y) ||
                        (borderThickness.Left > point.X || borderThickness.Right >= Width - point.X)
                        || !isBorder)
                    {
                        // the color of a pixel is the one at its center
                        double offset = lineLength > 0 ? ((x + 0.5 - lineStart.X) * lineX + (y + 0.5 - lineStart.Y) * lineY) / lineLength : 1;
                        float finalOffset = (float)Spread(offset, spread);

                        GradientStop startStop = GetStartStop(finalOffset, sortedStops);
                        startColor = startStop != null ? new Color { PackedValue = startStop.Color.PackedValue } : Color.Transparent;
                        GradientStop endStop = GetEndStop(finalOffset, sortedStops, spread);
                        endColor = endStop != null ? new Color { PackedValue = endStop.Color.PackedValue } : Color.Transparent;
                        if (endStop != null && startStop != null)
                        {
                            finalOffset = (finalOffset - startStop.Offset) * (1f / (endStop.Offset - startStop.Offset));
                        }

                        if (float.IsInfinity(finalOffset))
                        {
                            finalOffset = 0;
                        }

                        if (float.IsNaN(finalOffset))
                        {
                            finalOffset = 1;
                        }

                        // the stops are interpolated as they are, the texture holds premultiplied colors (how they
                        // are blended)
                        Color finalColor = Color.Lerp(startColor, endColor, finalOffset);
                        data[index] = finalColor.A == 255 ? finalColor : Color.FromNonPremultiplied(finalColor.R, finalColor.G, finalColor.B, finalColor.A);
                    }
                    else
                    {
                        data[index] = Color.Transparent;
                    }

                    index++;
                }
            }

            texture.SetData<Color>(data);
        }

        /// <summary>
        /// Generates the radial gradient texture content.
        /// </summary>
        /// <param name="center">The center of the ellipse.</param>
        /// <param name="gradientOrigin">The point the gradient starts at.</param>
        /// <param name="radiusX">The horizontal radius of the ellipse.</param>
        /// <param name="radiusY">The vertical radius of the ellipse.</param>
        /// <param name="textureToGradient">Maps a point of the texture to the units of the center, the origin and the
        /// radii.</param>
        /// <param name="sortedStops">The stops, sorted by offset.</param>
        /// <param name="spread">The spread method.</param>
        public override void GenerateRadialGradient(PointF center, PointF gradientOrigin, float radiusX, float radiusY, MatrixF textureToGradient,
            List<GradientStop> sortedStops, GradientSpreadMethod spread)
        {
            Color[] data = new Color[Width * Height];
            if (sortedStops.Count == 0)
            {
                texture.SetData<Color>(data);
                return;
            }

            double cx = center.X;
            double cy = center.Y;
            double rx = radiusX;
            double ry = radiusY;
            double m11 = textureToGradient.M11;
            double m12 = textureToGradient.M12;
            double m21 = textureToGradient.M21;
            double m22 = textureToGradient.M22;
            double offsetX = textureToGradient.OffsetX;
            double offsetY = textureToGradient.OffsetY;

            // in the space where the ellipse is the unit circle
            double focusX = rx != 0 ? (gradientOrigin.X - cx) / rx : 0;
            double focusY = ry != 0 ? (gradientOrigin.Y - cy) / ry : 0;
            double focusLength = focusX * focusX + focusY * focusY;
            Func<double, double, double> offsetAt = (x, y) =>
            {
                if (rx == 0 || ry == 0)
                {
                    return 1;
                }

                double gx = x * m11 + y * m21 + offsetX;
                double gy = x * m12 + y * m22 + offsetY;

                // the point P = F + (Q - F) * offset with Q on the unit circle, on the ray from F through P
                double dx = (gx - cx) / rx - focusX;
                double dy = (gy - cy) / ry - focusY;
                double dd = dx * dx + dy * dy;
                if (dd == 0)
                {
                    return 0;
                }

                double fd = focusX * dx + focusY * dy;
                double discriminant = fd * fd - dd * (focusLength - 1);
                double s = discriminant < 0 ? 0 : (-fd + Math.Sqrt(discriminant)) / dd;
                return s > 0 ? 1 / s : 1;
            };

            int index = 0;
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (spread == GradientSpreadMethod.Repeat && WrapsInPixel(offsetAt, x, y))
                    {
                        // the color jumps from the last stop to the first inside the pixel: its share of each
                        data[index++] = AverageColor(sortedStops, offsetAt, x, y);
                        continue;
                    }

                    ColorW color = StopColor(sortedStops, Spread(offsetAt(x + 0.5, y + 0.5), spread));
                    data[index++] = Color.FromNonPremultiplied(color.R, color.G, color.B, color.A);
                }
            }

            texture.SetData<Color>(data);
        }

        // the offset inside the stops: Pad keeps the ends, Repeat starts again, Reflect goes back and forth
        private static double Spread(double offset, GradientSpreadMethod spread)
        {
            switch (spread)
            {
                case GradientSpreadMethod.Repeat:
                    return offset - Math.Floor(offset);
                case GradientSpreadMethod.Reflect:
                    double cycle = offset - 2 * Math.Floor(offset / 2);
                    return cycle > 1 ? 2 - cycle : cycle;
                default:
                    return Math.Max(0, Math.Min(1, offset));
            }
        }

        private static bool WrapsInPixel(Func<double, double, double> offsetAt, int x, int y)
        {
            double cycle = Math.Floor(offsetAt(x, y));
            return Math.Floor(offsetAt(x + 1, y)) != cycle || Math.Floor(offsetAt(x, y + 1)) != cycle || Math.Floor(offsetAt(x + 1, y + 1)) != cycle;
        }

        // the average of 4x4 points in the pixel (a Repeat gradient), premultiplied
        private static Color AverageColor(List<GradientStop> stops, Func<double, double, double> offsetAt, int x, int y)
        {
            const int Samples = 4;
            double r = 0;
            double g = 0;
            double b = 0;
            double a = 0;
            for (int sy = 0; sy < Samples; sy++)
            {
                for (int sx = 0; sx < Samples; sx++)
                {
                    double offset = offsetAt(x + (sx + 0.5) / Samples, y + (sy + 0.5) / Samples);
                    ColorW color = StopColor(stops, Spread(offset, GradientSpreadMethod.Repeat));
                    r += color.R * color.A / 255.0;
                    g += color.G * color.A / 255.0;
                    b += color.B * color.A / 255.0;
                    a += color.A;
                }
            }

            const double Count = Samples * Samples;
            return new Color((int)Math.Round(r / Count), (int)Math.Round(g / Count), (int)Math.Round(b / Count), (int)Math.Round(a / Count));
        }

        // the color at the offset between the stops (sorted by offset)
        private static ColorW StopColor(List<GradientStop> stops, double offset)
        {
            if (offset <= stops[0].Offset)
            {
                return stops[0].Color;
            }

            for (int i = 1; i < stops.Count; i++)
            {
                GradientStop stop = stops[i];
                if (offset <= stop.Offset)
                {
                    GradientStop previous = stops[i - 1];
                    double span = stop.Offset - previous.Offset;
                    double t = span > 0 ? (offset - previous.Offset) / span : 1;
                    ColorW a = previous.Color;
                    ColorW b = stop.Color;
                    return new ColorW(
                        (int)Math.Round(a.R + (b.R - a.R) * t),
                        (int)Math.Round(a.G + (b.G - a.G) * t),
                        (int)Math.Round(a.B + (b.B - a.B) * t),
                        (int)Math.Round(a.A + (b.A - a.A) * t));
                }
            }

            return stops[stops.Count - 1].Color;
        }

        private static GradientStop GetStartStop(float offset, List<GradientStop> stops)
        {
            for (int i = stops.Count - 1; i >= 0; i--)
            {
                GradientStop stop = stops[i];
                if (offset >= stop.Offset)
                {
                    return stop;
                }
            }

            if (stops.Count != 0)
            {
                return stops[0];
            }

            return null;
        }

        private static GradientStop GetEndStop(float offset, List<GradientStop> stops, GradientSpreadMethod spreadMethod)
        {
            foreach (var gStop in stops)
            {
                if (gStop.Offset > offset)
                {
                    return gStop;
                }
            }

            if (stops.Count != 0)
            {
                return stops[stops.Count - 1];
            }

            return null;
        }

        /// <summary>
        /// Sets the color data.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <exception cref="System.ArgumentException">Wrong data size</exception>
        public override void SetColorData(uint[] data)
        {
            if (data.Length != Width * Height)
            {
                throw new ArgumentException("Wrong data size");
            }

            Color[] buffer = new Color[Width * Height];
            for (int i = 0; i < data.Length; i++)
            {
                buffer[i] = new Color { PackedValue = data[i] };
            }

            texture.SetData<Color>(buffer);
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public override void Dispose()
        {
            if (!texture.IsDisposed)
            {
                texture.Dispose();
            }

            GC.SuppressFinalize(this);
        }
    }
}
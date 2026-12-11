using System;
using System.Globalization;

namespace EmptyKeys.UserInterface
{
    /// <summary>
    /// The radii of the four corners of a rectangle. A radius is measured at the middle of the border line.
    /// </summary>
    public struct CornerRadius : IEquatable<CornerRadius>
    {
        /// <summary>
        /// The radius of the top left corner.
        /// </summary>
        public float TopLeft;

        /// <summary>
        /// The radius of the top right corner.
        /// </summary>
        public float TopRight;

        /// <summary>
        /// The radius of the bottom right corner.
        /// </summary>
        public float BottomRight;

        /// <summary>
        /// The radius of the bottom left corner.
        /// </summary>
        public float BottomLeft;

        /// <summary>
        /// Initializes a new instance of the <see cref="CornerRadius"/> struct with the same radius for all corners.
        /// </summary>
        /// <param name="uniformRadius">The radius of every corner.</param>
        public CornerRadius(float uniformRadius)
        {
            TopLeft = TopRight = BottomRight = BottomLeft = uniformRadius;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CornerRadius"/> struct.
        /// </summary>
        /// <param name="topLeft">The radius of the top left corner.</param>
        /// <param name="topRight">The radius of the top right corner.</param>
        /// <param name="bottomRight">The radius of the bottom right corner.</param>
        /// <param name="bottomLeft">The radius of the bottom left corner.</param>
        public CornerRadius(float topLeft, float topRight, float bottomRight, float bottomLeft)
        {
            TopLeft = topLeft;
            TopRight = topRight;
            BottomRight = bottomRight;
            BottomLeft = bottomLeft;
        }

        /// <summary>
        /// Gets a value indicating whether no corner is rounded (every radius is zero, negative or NaN).
        /// </summary>
        public bool IsZero
        {
            get { return !(TopLeft > 0) && !(TopRight > 0) && !(BottomRight > 0) && !(BottomLeft > 0); }
        }

        /// <summary>
        /// Indicates whether the radii are equal to those of another corner radius.
        /// </summary>
        /// <param name="other">The other corner radius.</param>
        /// <returns>true when all four radii are equal.</returns>
        public bool Equals(CornerRadius other)
        {
            return this == other;
        }

        /// <summary>
        /// Determines whether the specified object is a corner radius with equal radii.
        /// </summary>
        /// <param name="obj">The object to compare with.</param>
        /// <returns>true when the object is a <see cref="CornerRadius"/> with equal radii.</returns>
        public override bool Equals(object obj)
        {
            return obj is CornerRadius && this == (CornerRadius)obj;
        }

        /// <summary>
        /// Returns a hash code for this instance.
        /// </summary>
        /// <returns>A hash code of the four radii.</returns>
        public override int GetHashCode()
        {
            return TopLeft.GetHashCode() ^ TopRight.GetHashCode() ^ BottomRight.GetHashCode() ^ BottomLeft.GetHashCode();
        }

        /// <summary>
        /// Returns the radii separated by commas, in the order top left, top right, bottom right, bottom left.
        /// </summary>
        /// <returns>The radii as text.</returns>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3}", TopLeft, TopRight, BottomRight, BottomLeft);
        }

        /// <summary>
        /// Compares two corner radii; NaN radii are equal to each other.
        /// </summary>
        /// <param name="r1">The first corner radius.</param>
        /// <param name="r2">The second corner radius.</param>
        /// <returns>true when all four radii are equal.</returns>
        public static bool operator ==(CornerRadius r1, CornerRadius r2)
        {
            return Same(r1.TopLeft, r2.TopLeft) && Same(r1.TopRight, r2.TopRight)
                && Same(r1.BottomRight, r2.BottomRight) && Same(r1.BottomLeft, r2.BottomLeft);
        }

        /// <summary>
        /// Compares two corner radii; NaN radii are equal to each other.
        /// </summary>
        /// <param name="r1">The first corner radius.</param>
        /// <param name="r2">The second corner radius.</param>
        /// <returns>true when any radius differs.</returns>
        public static bool operator !=(CornerRadius r1, CornerRadius r2)
        {
            return !(r1 == r2);
        }

        private static bool Same(float a, float b)
        {
            return a == b || (float.IsNaN(a) && float.IsNaN(b));
        }
    }
}

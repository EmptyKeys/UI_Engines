using System;
using System.Globalization;

namespace EmptyKeys.UserInterface.Media
{
    /// <summary>
    /// Affine 3x2 matrix of a 2D transform (named MatrixF so it does not clash with the Matrix of the engine). Points are row vectors: x' = x * M11 + y * M21 + OffsetX, y' = x * M12 + y * M22 + OffsetY, so A * B
    /// applies A first and then B. A default MatrixF is all zeros, use Identity.
    /// </summary>
    public struct MatrixF : IEquatable<MatrixF>
    {
        private static readonly MatrixF identity = new MatrixF(1, 0, 0, 1, 0, 0);

        /// <summary>
        /// The M11
        /// </summary>
        public float M11;

        /// <summary>
        /// The M12
        /// </summary>
        public float M12;

        /// <summary>
        /// The M21
        /// </summary>
        public float M21;

        /// <summary>
        /// The M22
        /// </summary>
        public float M22;

        /// <summary>
        /// The offset x
        /// </summary>
        public float OffsetX;

        /// <summary>
        /// The offset y
        /// </summary>
        public float OffsetY;

        /// <summary>
        /// Gets the identity matrix.
        /// </summary>
        public static MatrixF Identity
        {
            get { return identity; }
        }

        /// <summary>
        /// Gets a value indicating whether this matrix is the identity.
        /// </summary>
        public bool IsIdentity
        {
            get { return M11 == 1 && M12 == 0 && M21 == 0 && M22 == 1 && OffsetX == 0 && OffsetY == 0; }
        }

        /// <summary>
        /// Gets the determinant.
        /// </summary>
        public float Determinant
        {
            get { return M11 * M22 - M12 * M21; }
        }

        /// <summary>
        /// Gets a value indicating whether this matrix can be inverted.
        /// </summary>
        public bool HasInverse
        {
            get { return Determinant != 0; }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MatrixF"/> struct.
        /// </summary>
        public MatrixF(float m11, float m12, float m21, float m22, float offsetX, float offsetY)
        {
            M11 = m11;
            M12 = m12;
            M21 = m21;
            M22 = m22;
            OffsetX = offsetX;
            OffsetY = offsetY;
        }

        /// <summary>
        /// Creates a translation.
        /// </summary>
        public static MatrixF CreateTranslation(float offsetX, float offsetY)
        {
            return new MatrixF(1, 0, 0, 1, offsetX, offsetY);
        }

        /// <summary>
        /// Creates a scale around the center point.
        /// </summary>
        public static MatrixF CreateScaling(float scaleX, float scaleY, float centerX = 0, float centerY = 0)
        {
            return new MatrixF(scaleX, 0, 0, scaleY, centerX - scaleX * centerX, centerY - scaleY * centerY);
        }

        /// <summary>
        /// Creates a rotation around the center point, the angle is in degrees, clockwise on screen (y down).
        /// </summary>
        public static MatrixF CreateRotation(float angle, float centerX = 0, float centerY = 0)
        {
            double radians = (angle % 360) * Math.PI / 180;
            float sin = (float)Math.Sin(radians);
            float cos = (float)Math.Cos(radians);
            float offsetX = centerX * (1 - cos) + centerY * sin;
            float offsetY = centerY * (1 - cos) - centerX * sin;
            return new MatrixF(cos, sin, -sin, cos, offsetX, offsetY);
        }

        /// <summary>
        /// Creates a skew around the center point, the angles are in degrees.
        /// </summary>
        public static MatrixF CreateSkew(float angleX, float angleY, float centerX = 0, float centerY = 0)
        {
            float tanX = (float)Math.Tan((angleX % 360) * Math.PI / 180);
            float tanY = (float)Math.Tan((angleY % 360) * Math.PI / 180);
            return new MatrixF(1, tanY, tanX, 1, -centerY * tanX, -centerX * tanY);
        }

        /// <summary>
        /// Multiplies the matrices, the result applies the first matrix and then the second.
        /// </summary>
        public static MatrixF Multiply(MatrixF first, MatrixF second)
        {
            return new MatrixF(
                first.M11 * second.M11 + first.M12 * second.M21,
                first.M11 * second.M12 + first.M12 * second.M22,
                first.M21 * second.M11 + first.M22 * second.M21,
                first.M21 * second.M12 + first.M22 * second.M22,
                first.OffsetX * second.M11 + first.OffsetY * second.M21 + second.OffsetX,
                first.OffsetX * second.M12 + first.OffsetY * second.M22 + second.OffsetY);
        }

        /// <summary>
        /// Multiplies the matrices, the result applies the first matrix and then the second.
        /// </summary>
        public static MatrixF operator *(MatrixF first, MatrixF second)
        {
            return Multiply(first, second);
        }

        /// <summary>
        /// Inverts this matrix.
        /// </summary>
        /// <exception cref="System.InvalidOperationException">The matrix is not invertible.</exception>
        public void Invert()
        {
            float determinant = Determinant;
            if (determinant == 0)
            {
                throw new InvalidOperationException("Transform is not invertible.");
            }

            this = new MatrixF(
                M22 / determinant,
                -M12 / determinant,
                -M21 / determinant,
                M11 / determinant,
                (M21 * OffsetY - OffsetX * M22) / determinant,
                (OffsetX * M12 - M11 * OffsetY) / determinant);
        }

        /// <summary>
        /// Transforms the point.
        /// </summary>
        public PointF Transform(PointF point)
        {
            return new PointF(
                point.X * M11 + point.Y * M21 + OffsetX,
                point.X * M12 + point.Y * M22 + OffsetY);
        }

        /// <summary>
        /// The axis aligned bounds of the transformed rectangle.
        /// </summary>
        public Rect TransformBounds(Rect rect)
        {
            if (rect.IsEmpty)
            {
                return rect;
            }

            PointF p1 = Transform(new PointF(rect.X, rect.Y));
            PointF p2 = Transform(new PointF(rect.X + rect.Width, rect.Y));
            PointF p3 = Transform(new PointF(rect.X, rect.Y + rect.Height));
            PointF p4 = Transform(new PointF(rect.X + rect.Width, rect.Y + rect.Height));
            float left = Math.Min(Math.Min(p1.X, p2.X), Math.Min(p3.X, p4.X));
            float top = Math.Min(Math.Min(p1.Y, p2.Y), Math.Min(p3.Y, p4.Y));
            float right = Math.Max(Math.Max(p1.X, p2.X), Math.Max(p3.X, p4.X));
            float bottom = Math.Max(Math.Max(p1.Y, p2.Y), Math.Max(p3.Y, p4.Y));
            return new Rect(left, top, right - left, bottom - top);
        }

        /// <summary>
        /// Determines whether the specified <see cref="System.Object" />, is equal to this instance.
        /// </summary>
        public override bool Equals(object obj)
        {
            return obj is MatrixF && Equals((MatrixF)obj);
        }

        /// <summary>
        /// Determines whether the specified matrix is equal to this instance.
        /// </summary>
        public bool Equals(MatrixF other)
        {
            return M11 == other.M11 && M12 == other.M12 && M21 == other.M21 && M22 == other.M22 &&
                OffsetX == other.OffsetX && OffsetY == other.OffsetY;
        }

        /// <summary>
        /// Returns a hash code for this instance.
        /// </summary>
        public override int GetHashCode()
        {
            return M11.GetHashCode() ^ M12.GetHashCode() ^ M21.GetHashCode() ^ M22.GetHashCode() ^
                OffsetX.GetHashCode() ^ OffsetY.GetHashCode();
        }

        /// <summary>
        /// Returns a <see cref="System.String" /> that represents this instance.
        /// </summary>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3},{4},{5}", M11, M12, M21, M22, OffsetX, OffsetY);
        }

        /// <summary>
        /// Implements the operator ==.
        /// </summary>
        public static bool operator ==(MatrixF matrix1, MatrixF matrix2)
        {
            return matrix1.Equals(matrix2);
        }

        /// <summary>
        /// Implements the operator !=.
        /// </summary>
        public static bool operator !=(MatrixF matrix1, MatrixF matrix2)
        {
            return !matrix1.Equals(matrix2);
        }
    }
}

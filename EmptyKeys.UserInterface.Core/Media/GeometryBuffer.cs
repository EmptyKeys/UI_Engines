using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EmptyKeys.UserInterface.Media
{
    /// <summary>
    /// Implements abstract Geometry Buffer
    /// </summary>
    public abstract class GeometryBuffer : IDisposable
    {
        /// <summary>
        /// Gets or sets the primitive count.
        /// </summary>
        /// <value>
        /// The primitive count.
        /// </value>
        public int PrimitiveCount { get; set; }

        /// <summary>
        /// Gets or sets the type of the primitive.
        /// </summary>
        /// <value>
        /// The type of the primitive.
        /// </value>
        public GeometryPrimitiveType PrimitiveType { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="GeometryBuffer"/> class.
        /// </summary>
        public GeometryBuffer()
        {
        }

        /// <summary>
        /// Fills the color type buffer (VertexPositionColor)
        /// </summary>
        /// <param name="points">The points.</param>
        /// <param name="primitiveType">Type of the primitive.</param>
        public abstract void FillColor(List<PointF> points, GeometryPrimitiveType primitiveType);

        /// <summary>
        /// Fills the texture type buffer (VertexPositionTexture)
        /// </summary>
        /// <param name="points">The points.</param>
        /// <param name="destinationSize">Size of the destination.</param>
        /// <param name="sourceRect">The source rect.</param>
        /// <param name="primitiveType">Type of the primitive.</param>
        public abstract void FillTexture(List<PointF> points, Size destinationSize, Rect sourceRect, GeometryPrimitiveType primitiveType);

        /// <summary>
        /// Gets a value indicating whether the buffer draws every point with its own opacity (the alpha overloads of
        /// FillColor and FillTexture). Shapes then get smooth edges: a thin fringe around them that fades out.
        /// </summary>
        public virtual bool SupportsVertexAlpha
        {
            get { return false; }
        }

        /// <summary>
        /// Fills the color type buffer with an opacity for every point, from 0 to 1, multiplied with the color. A
        /// buffer that does not support it (SupportsVertexAlpha) ignores the opacities.
        /// </summary>
        /// <param name="points">The points.</param>
        /// <param name="alphas">The opacity of every point.</param>
        /// <param name="primitiveType">Type of the primitive.</param>
        public virtual void FillColor(List<PointF> points, List<float> alphas, GeometryPrimitiveType primitiveType)
        {
            FillColor(points, primitiveType);
        }

        /// <summary>
        /// Fills the texture type buffer with an opacity for every point, from 0 to 1, multiplied with the texture. A
        /// buffer that does not support it (SupportsVertexAlpha) ignores the opacities.
        /// </summary>
        /// <param name="points">The points.</param>
        /// <param name="alphas">The opacity of every point.</param>
        /// <param name="destinationSize">Size of the destination.</param>
        /// <param name="sourceRect">The source rect.</param>
        /// <param name="primitiveType">Type of the primitive.</param>
        public virtual void FillTexture(List<PointF> points, List<float> alphas, Size destinationSize, Rect sourceRect, GeometryPrimitiveType primitiveType)
        {
            FillTexture(points, destinationSize, sourceRect, primitiveType);
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public abstract void Dispose();        
    }
}

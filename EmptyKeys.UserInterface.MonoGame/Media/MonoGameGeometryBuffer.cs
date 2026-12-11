using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmptyKeys.UserInterface.Renderers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EmptyKeys.UserInterface.Media
{
    /// <summary>
    /// Implements Mono Game specific geometry buffer. Its vertex buffer is released on the game thread, also when the
    /// buffer is not disposed (see <see cref="GraphicsResourceReleaser"/>).
    /// </summary>
    public class MonoGameGeometryBuffer : GeometryBuffer
    {
        /// <summary>
        /// Gets or sets the vertex buffer.
        /// </summary>
        /// <value>
        /// The vertex buffer.
        /// </value>
        public VertexBuffer VertexBuffer { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="MonoGameGeometryBuffer"/> class.
        /// </summary>
        public MonoGameGeometryBuffer()
            : base()
        {
        }

        /// <summary>
        /// Queues the vertex buffer of a geometry buffer that was not disposed: the renderer disposes it on the game
        /// thread.
        /// </summary>
        ~MonoGameGeometryBuffer()
        {
            GraphicsResourceReleaser.Release(VertexBuffer);
        }

        /// <summary>
        /// Fills the color type buffer (VertexPositionColor)
        /// </summary>
        /// <param name="points">The points.</param>
        /// <param name="primitiveType">Type of the primitive.</param>
        public override void FillColor(List<PointF> points, GeometryPrimitiveType primitiveType)
        {
            SetPrimitiveCount(primitiveType, points.Count);

            VertexPositionColor[] vertex = new VertexPositionColor[points.Count];
            for (int i = 0; i < points.Count; i++)
            {
                var point = points[i];
                vertex[i] = new VertexPositionColor(new Vector3(point.X, point.Y, 0), Color.White);
            }

            ReplaceVertexBuffer(VertexPositionColor.VertexDeclaration, vertex.Length);
            VertexBuffer.SetData<VertexPositionColor>(vertex);
            HasVertexColors = false;
        }

        private void SetPrimitiveCount(GeometryPrimitiveType primitiveType, int pointCount)
        {
            PrimitiveType = primitiveType;
            switch (primitiveType)
            {
                case GeometryPrimitiveType.TriangleList:
                    PrimitiveCount = pointCount / 3;
                    break;
                case GeometryPrimitiveType.TriangleStrip:
                    PrimitiveCount = pointCount - 2;
                    break;
                case GeometryPrimitiveType.LineList:
                    PrimitiveCount = pointCount / 2;
                    break;
                case GeometryPrimitiveType.LineStrip:
                    PrimitiveCount = pointCount - 1;
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Fills the texture type buffer (VertexPositionTexture)
        /// </summary>
        /// <param name="points">The points.</param>
        /// <param name="destinationSize">Size of the destination.</param>
        /// <param name="sourceRect">The source rect.</param>
        /// <param name="primitiveType">Type of the primitive.</param>
        public override void FillTexture(List<PointF> points, Size destinationSize, Rect sourceRect, GeometryPrimitiveType primitiveType)
        {
            SetPrimitiveCount(primitiveType, points.Count);

            VertexPositionTexture[] vertex = new VertexPositionTexture[points.Count];
            for (int i = 0; i < points.Count; i++)
            {
                var point = points[i];
                Vector2 uv = new Vector2(sourceRect.X + ((point.X + 0.5f) / destinationSize.Width) * sourceRect.Width,
                                         sourceRect.Y + ((point.Y + 0.5f) / destinationSize.Height) * sourceRect.Height);
                vertex[i] = new VertexPositionTexture(new Vector3(point.X, point.Y, 0), uv);
            }

            ReplaceVertexBuffer(VertexPositionTexture.VertexDeclaration, vertex.Length);
            VertexBuffer.SetData<VertexPositionTexture>(vertex);
            HasVertexColors = false;
        }

        /// <summary>
        /// Gets a value indicating whether the vertices have colors (an opacity for every point).
        /// </summary>
        public bool HasVertexColors { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the buffer draws every point with its own opacity: only without
        /// multisampling. A multisampled back buffer smooths the edges already, a fringe on top of it would make them
        /// too heavy.
        /// </summary>
        public override bool SupportsVertexAlpha
        {
            get
            {
                GraphicsDevice device = MonoGameRenderer.GraphicsDevice;
                return device == null || device.PresentationParameters.MultiSampleCount <= 1;
            }
        }

        // the colors are premultiplied, like the output of BasicEffect
        private static Color AlphaColor(float alpha)
        {
            return new Color(alpha, alpha, alpha, alpha);
        }

        /// <summary>
        /// Fills the color type buffer (VertexPositionColor) with an opacity for every point, from 0 to 1, multiplied
        /// with the color. Without opacities (null) it fills the buffer like the overload without them.
        /// </summary>
        /// <param name="points">The points.</param>
        /// <param name="alphas">The opacity of every point, or null.</param>
        /// <param name="primitiveType">Type of the primitive.</param>
        public override void FillColor(List<PointF> points, List<float> alphas, GeometryPrimitiveType primitiveType)
        {
            if (alphas == null)
            {
                FillColor(points, primitiveType);
                return;
            }

            SetPrimitiveCount(primitiveType, points.Count);
            VertexPositionColor[] vertex = new VertexPositionColor[points.Count];
            for (int i = 0; i < points.Count; i++)
            {
                var point = points[i];
                vertex[i] = new VertexPositionColor(new Vector3(point.X, point.Y, 0), AlphaColor(alphas[i]));
            }

            ReplaceVertexBuffer(VertexPositionColor.VertexDeclaration, vertex.Length);
            VertexBuffer.SetData<VertexPositionColor>(vertex);
            HasVertexColors = true;
        }

        /// <summary>
        /// Fills the texture type buffer (VertexPositionColorTexture) with an opacity for every point, from 0 to 1,
        /// multiplied with the texture. Without opacities (null) it fills the buffer like the overload without them
        /// (VertexPositionTexture).
        /// </summary>
        /// <param name="points">The points.</param>
        /// <param name="alphas">The opacity of every point, or null.</param>
        /// <param name="destinationSize">Size of the destination.</param>
        /// <param name="sourceRect">The source rect.</param>
        /// <param name="primitiveType">Type of the primitive.</param>
        public override void FillTexture(List<PointF> points, List<float> alphas, Size destinationSize, Rect sourceRect, GeometryPrimitiveType primitiveType)
        {
            if (alphas == null)
            {
                FillTexture(points, destinationSize, sourceRect, primitiveType);
                return;
            }

            SetPrimitiveCount(primitiveType, points.Count);
            VertexPositionColorTexture[] vertex = new VertexPositionColorTexture[points.Count];
            for (int i = 0; i < points.Count; i++)
            {
                var point = points[i];
                Vector2 uv = new Vector2(sourceRect.X + ((point.X + 0.5f) / destinationSize.Width) * sourceRect.Width,
                                         sourceRect.Y + ((point.Y + 0.5f) / destinationSize.Height) * sourceRect.Height);
                vertex[i] = new VertexPositionColorTexture(new Vector3(point.X, point.Y, 0), AlphaColor(alphas[i]), uv);
            }

            ReplaceVertexBuffer(VertexPositionColorTexture.VertexDeclaration, vertex.Length);
            VertexBuffer.SetData<VertexPositionColorTexture>(vertex);
            HasVertexColors = true;
        }

        private void ReplaceVertexBuffer(VertexDeclaration declaration, int count)
        {
            if (VertexBuffer != null && !VertexBuffer.IsDisposed)
            {
                VertexBuffer.Dispose();
            }

            VertexBuffer = GraphicsResourceReleaser.Own(new VertexBuffer(MonoGameRenderer.GraphicsDevice, declaration, count, BufferUsage.WriteOnly));
        }

        /// <summary>
        /// Disposes the vertex buffer.
        /// </summary>
        public override void Dispose()
        {
            if (VertexBuffer != null && !VertexBuffer.IsDisposed)
            {
                VertexBuffer.Dispose();
            }

            GC.SuppressFinalize(this);
        }
    }
}

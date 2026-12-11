using System;
using System.Collections.Generic;
using EmptyKeys.UserInterface.Media;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EmptyKeys.UserInterface.Renderers
{
    /// <summary>
    /// Implements Mono Game renderer
    /// </summary>
    public class MonoGameRenderer : Renderer
    {
        /// <summary>
        /// The graphics device
        /// </summary>
        /// <value>
        /// The graphics device.
        /// </value>
        public static GraphicsDevice GraphicsDevice
        {
            get;
            private set;
        }

        private RasterizerState clippingRasterizeState = new RasterizerState { ScissorTestEnable = true, CullMode = CullMode.None };
        private RasterizerState previousState;
        private SpriteBatch spriteBatch;

        private bool isClipped;
        private Rectangle testRectangle;
        private Stack<Rectangle> clipRectanges;
        private Vector2 vecPosition;        
        private Vector2 vecScale;
        private Color vecColor;
        private Rectangle sourceRect;
        private Rectangle clipRectangle;

        private Stack<Effect> activeEffects;
        private Effect currentActiveEffect;

        private BasicEffect basicEffect;
        private RasterizerState rasterizeStateGeometry = new RasterizerState { ScissorTestEnable = false, CullMode = CullMode.CullCounterClockwiseFace, FillMode = FillMode.Solid };
        private SamplerState textureGeometrySamplerState = new SamplerState { Filter = TextureFilter.Point, AddressU = TextureAddressMode.Border, AddressV = TextureAddressMode.Border, AddressW = TextureAddressMode.Border, BorderColor = Color.Transparent };
        private bool isSpriteRenderInProgress;
        // CurrentTransform for sprite batches and geometry
        private Matrix transformMatrix = Matrix.Identity;

        /// <summary>
        /// Gets a value indicating whether is full screen.
        /// </summary>
        /// <value>
        /// <c>true</c> if is full screen; otherwise, <c>false</c>.
        /// </value>
        public override bool IsFullScreen
        {
            get { return GraphicsDevice.PresentationParameters.IsFullScreen; }
        }

        /// <summary>
        /// Gets or sets the projection.
        /// </summary>
        /// <value>
        /// The projection.
        /// </value>
        /// <exception cref="System.NotImplementedException">
        /// </exception>
        public Matrix Projection
        {
            get;
            set;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MonoGameRenderer" /> class.
        /// </summary>
        /// <param name="graphicsDevice">The graphics device.</param>
        /// <param name="nativeScreenWidth">Width of the native screen.</param>
        /// <param name="nativeScreenHeight">Height of the native screen.</param>
        public MonoGameRenderer(GraphicsDevice graphicsDevice, int nativeScreenWidth, int nativeScreenHeight)
        {
            spriteBatch = new SpriteBatch(graphicsDevice);
            GraphicsDevice = graphicsDevice;

            if (graphicsDevice.PresentationParameters.IsFullScreen)
            {
                NativeScreenWidth = nativeScreenWidth;
                NativeScreenHeight = nativeScreenHeight;
            }
            else
            {
                NativeScreenWidth = graphicsDevice.PresentationParameters.BackBufferWidth;
                NativeScreenHeight = graphicsDevice.PresentationParameters.BackBufferHeight;
            }

            clipRectanges = new Stack<Rectangle>();
            activeEffects = new Stack<Effect>();
        }

        /// <inheritdoc />
        public override void StartRender()
        {
            // on the game thread: the resources of buffers and textures the garbage collector took
            GraphicsResourceReleaser.DisposePending();
        }

        /// <summary>
        /// Stops render, this is the last call when UI is done rendering
        /// </summary>
        public override void StopRender()
        {
        }

        /// <summary>
        /// Begins the rendering
        /// </summary>        
        public override void Begin()
        {
            Begin(null);
        }

        /// <summary>
        /// Begins the rendering with custom effect
        /// </summary>
        /// <param name="effect">The effect.</param>
        public override void Begin(EffectBase effect)
        {
            isClipped = false;
            isSpriteRenderInProgress = true;
            UpdateCurrentEffect(effect);
            if (previousState != null)
            {
                spriteBatch.GraphicsDevice.RasterizerState = previousState;
                previousState = null;
            }

            if (clipRectanges.Count == 0)
            {
                spriteBatch.Begin(effect: currentActiveEffect, transformMatrix: transformMatrix);
            }
            else
            {
                Rectangle previousClip = clipRectanges.Pop();
                BeginClipped(previousClip);
            }
        }

        /// <inheritdoc />
        protected override void OnTransformChanged()
        {
            MatrixF transform = CurrentTransform;
            Matrix matrix = new Matrix(
                transform.M11, transform.M12, 0, 0,
                transform.M21, transform.M22, 0, 0,
                0, 0, 1, 0,
                transform.OffsetX, transform.OffsetY, 0, 1);
            if (matrix == transformMatrix)
            {
                // an identity transform (an animation that ended at 0) or a pop back to the same matrix
                return;
            }

            transformMatrix = matrix;
            if (isSpriteRenderInProgress)
            {
                // a sprite batch takes the transform when it begins
                spriteBatch.End();
                if (isClipped)
                {
                    spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, clippingRasterizeState, currentActiveEffect, transformMatrix);
                }
                else
                {
                    spriteBatch.Begin(effect: currentActiveEffect, transformMatrix: transformMatrix);
                }
            }
        }

        /// <summary>
        /// The screen rectangle covered by what is drawn at the position, under the current transform its bounds.
        /// </summary>
        private Rectangle ScreenBounds(PointF position, Size renderSize)
        {
            Rect rect = CurrentTransform.TransformBounds(new Rect(position.X, position.Y, renderSize.Width, renderSize.Height));
            return new Rectangle((int)rect.X, (int)rect.Y, (int)rect.Width, (int)rect.Height);
        }

        private void UpdateCurrentEffect(EffectBase effect)
        {
            Effect effectInstance = effect != null ? effect.GetNativeEffect() as Effect : null;
            if (effectInstance != null)
            {
                if (currentActiveEffect != null)
                {
                    activeEffects.Push(currentActiveEffect);
                }

                currentActiveEffect = effectInstance;
            }

            if (currentActiveEffect == null && activeEffects.Count > 0)
            {
                currentActiveEffect = activeEffects.Pop();
            }
        }

        /// <summary>
        /// Draws the text.
        /// </summary>
        /// <param name="font">The font.</param>
        /// <param name="text">The text.</param>
        /// <param name="position">The position.</param>
        /// <param name="renderSize">Size of the render.</param>
        /// <param name="color">The color.</param>
        /// <param name="scale">The scale.</param>
        /// <param name="depth">The depth.</param>
        public override void DrawText(FontBase font, string text, PointF position, Size renderSize, ColorW color, PointF scale, float depth)
        {           
            if (isClipped && IsClipped(position, renderSize))
            {
                return;
            }

            vecPosition.X = position.X;
            vecPosition.Y = position.Y;
            vecScale.X = scale.X;
            vecScale.Y = scale.Y;
            SetColor(color);
            SpriteFont native = font.GetNativeFont() as SpriteFont;
            if (scale.X == 1 && scale.Y == 1)
            {
                spriteBatch.DrawString(native, text, vecPosition, vecColor);
            }
            else
            {
                spriteBatch.DrawString(native, text, vecPosition, vecColor, 0, Vector2.Zero, vecScale, SpriteEffects.None, 0);
            }
        }

        // The sprite batch blends premultiplied colors (BlendState.AlphaBlend), the colors of the core are straight:
        // the color channels are multiplied by the alpha. The textures and the fonts are premultiplied already.
        private void SetColor(ColorW color)
        {
            int alpha = color.A;
            if (alpha == byte.MaxValue)
            {
                vecColor.PackedValue = color.PackedValue;
                return;
            }

            vecColor = new Color((color.R * alpha + 127) / 255, (color.G * alpha + 127) / 255, (color.B * alpha + 127) / 255, alpha);
        }

        /// <summary>
        /// Draws the specified texture.
        /// </summary>
        /// <param name="texture">The texture.</param>
        /// <param name="position">The position.</param>
        /// <param name="renderSize">Size of the render.</param>
        /// <param name="color">The color.</param>
        /// <param name="centerOrigin">if set to <c>true</c> [center origin].</param>
        public override void Draw(TextureBase texture, PointF position, Size renderSize, ColorW color, bool centerOrigin)
        {
            if (isClipped && IsClipped(position, renderSize))
            {
                return;
            }

            testRectangle.X = (int)position.X;
            testRectangle.Y = (int)position.Y;
            testRectangle.Width = (int)renderSize.Width;
            testRectangle.Height = (int)renderSize.Height;

            SetColor(color);
            Texture2D native = texture.GetNativeTexture() as Texture2D;
            spriteBatch.Draw(native, testRectangle, vecColor);
        }

        /// <summary>
        /// Draws the specified texture.
        /// </summary>
        /// <param name="texture">The texture.</param>
        /// <param name="position">The position.</param>
        /// <param name="renderSize">Size of the render.</param>
        /// <param name="color">The color.</param>
        /// <param name="source">The source.</param>
        /// <param name="centerOrigin">if set to <c>true</c> [center origin].</param>
        public override void Draw(TextureBase texture, PointF position, Size renderSize, ColorW color, Rect source, bool centerOrigin)
        {
            if (isClipped && IsClipped(position, renderSize))
            {
                return;
            }

            testRectangle.X = (int)position.X;
            testRectangle.Y = (int)position.Y;
            testRectangle.Width = (int)renderSize.Width;
            testRectangle.Height = (int)renderSize.Height;

            sourceRect.X = (int)source.X;
            sourceRect.Y = (int)source.Y;
            sourceRect.Width = (int)source.Width;
            sourceRect.Height = (int)source.Height;
            SetColor(color);
            Texture2D native = texture.GetNativeTexture() as Texture2D;
            spriteBatch.Draw(native, testRectangle, sourceRect, vecColor, 0, Vector2.Zero, SpriteEffects.None, 0);
        }

        /// <summary>
        /// Ends rendering
        /// </summary>
        public override void End(bool endEffect = false)
        {
            isClipped = false;
            isSpriteRenderInProgress = false;
            if (endEffect)
            {
                currentActiveEffect = null;
            }
            else
            {
                activeEffects.Push(currentActiveEffect);
                currentActiveEffect = null;
            }

            spriteBatch.End();
        }

        /// <summary>
        /// Begins the clipped.
        /// </summary>
        /// <param name="clipRect">The clip rect.</param>        
        public override void BeginClipped(Rect clipRect)
        {            
            BeginClipped(clipRect, null);
        }

        /// <summary>
        /// Begins the clipped rendering with custom effect
        /// </summary>
        /// <param name="clipRect">The clip rect.</param>
        /// <param name="effect">The effect.</param>        
        public override void BeginClipped(Rect clipRect, EffectBase effect)
        {
            if (HasTransform)
            {
                // the scissor rectangle is on the screen, a rotated clip becomes its bounds
                clipRect = CurrentTransform.TransformBounds(clipRect);
            }

            clipRectangle.X = (int)clipRect.X;
            clipRectangle.Y = (int)clipRect.Y;
            clipRectangle.Width = (int)clipRect.Width;
            clipRectangle.Height = (int)clipRect.Height;

            UpdateCurrentEffect(effect);

            BeginClipped(clipRectangle);
        }

        /// <summary>
        /// Begins the clipped.
        /// </summary>
        /// <param name="clipRect">The clip rect.</param>
        private void BeginClipped(Rectangle clipRect)
        {
            isClipped = true;
            isSpriteRenderInProgress = true;

            if (clipRectanges.Count > 0)
            {
                Rectangle previousClip = clipRectanges.Pop();
                if (previousClip.Intersects(clipRect))
                {
                    clipRect = Rectangle.Intersect(previousClip, clipRect);
                }
                else
                {
                    clipRect = previousClip;
                }

                clipRectanges.Push(previousClip);
            }

            spriteBatch.GraphicsDevice.ScissorRectangle = clipRect;
            previousState = spriteBatch.GraphicsDevice.RasterizerState;
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, clippingRasterizeState, currentActiveEffect, transformMatrix);
            clipRectanges.Push(clipRect);
        }

        /// <summary>
        /// Ends the clipped drawing
        /// </summary>
        public override void EndClipped(bool endEffect = false)
        {
            isClipped = false;
            isSpriteRenderInProgress = false;
            if (endEffect)
            {
                currentActiveEffect = null;
            }
            else
            {
                activeEffects.Push(currentActiveEffect);
                currentActiveEffect = null;
            }

            spriteBatch.End();
            clipRectanges.Pop();
        }

        /// <summary>
        /// Gets the viewport.
        /// </summary>
        /// <returns></returns>
        public override Rect GetViewport()
        {
            Viewport viewport = GraphicsDevice.Viewport;
            return new Rect(viewport.X, viewport.Y, viewport.Width, viewport.Height);
        }

        /// <summary>
        /// Creates the texture.
        /// </summary>
        /// <param name="nativeTexture">The native texture.</param>
        /// <returns></returns>
        public override TextureBase CreateTexture(object nativeTexture)
        {
            if (nativeTexture == null)
            {
                return null;
            }

            return new MonoGameTexture(nativeTexture);
        }

        /// <summary>
        /// Creates the texture.
        /// </summary>
        /// <param name="width">The width.</param>
        /// <param name="height">The height.</param>
        /// <param name="mipmap">if set to <c>true</c> [mipmap].</param>
        /// <param name="dynamic">if set to <c>true</c> [dynamic].</param>
        /// <returns></returns>
        public override TextureBase CreateTexture(int width, int height, bool mipmap, bool dynamic)
        {
            if (width == 0 || height == 0)
            {
                return null;
            }

            return MonoGameTexture.CreateOwned(new Texture2D(GraphicsDevice, width, height, false, SurfaceFormat.Color));
        }

        /// <summary>
        /// Creates the font.
        /// </summary>
        /// <param name="nativeFont">The native font.</param>
        /// <returns></returns>
        /// <exception cref="System.NotImplementedException"></exception>
        public override FontBase CreateFont(object nativeFont)
        {
            return new MonoGameFont(nativeFont);
        }

        /// <summary>
        /// Resets the size of the native. Sets NativeScreenWidth and NativeScreenHeight based on active back buffer
        /// </summary>
        public override void ResetNativeSize()
        {
            NativeScreenWidth = GraphicsDevice.PresentationParameters.BackBufferWidth;
            NativeScreenHeight = GraphicsDevice.PresentationParameters.BackBufferHeight;
        }

        /// <summary>
        /// Creates the geometry buffer.
        /// </summary>
        /// <returns></returns>
        public override GeometryBuffer CreateGeometryBuffer()
        {
            return new MonoGameGeometryBuffer();
        }

        /// <summary>
        /// Draws the color of the geometry.
        /// </summary>
        /// <param name="buffer">The buffer.</param>
        /// <param name="position">The position.</param>
        /// <param name="color">The color.</param>
        /// <param name="opacity">The opacity.</param>
        /// <param name="depth">The depth.</param>
        public override void DrawGeometryColor(GeometryBuffer buffer, PointF position, ColorW color, float opacity, float depth)
        {
            if (basicEffect == null)
            {
                basicEffect = new BasicEffect(GraphicsDevice);                
            }

            basicEffect.Alpha = color.A / (float)byte.MaxValue * opacity;
            //color = color * effect.Alpha;
            basicEffect.DiffuseColor = new Vector3(color.R / (float)byte.MaxValue, color.G / (float)byte.MaxValue, color.B / (float)byte.MaxValue);
            basicEffect.TextureEnabled = false;
            basicEffect.VertexColorEnabled = true;

            DrawGeometry(buffer, position, depth);
        }

        private void DrawGeometry(GeometryBuffer buffer, PointF position, float depth)
        {
            MonoGameGeometryBuffer monoGameBuffer = buffer as MonoGameGeometryBuffer;
            if (monoGameBuffer == null || monoGameBuffer.VertexBuffer == null || monoGameBuffer.PrimitiveCount <= 0)
            {
                // nothing to draw, for example a shape without size never fills its buffer
                return;
            }

            if (isSpriteRenderInProgress)
            {
                spriteBatch.End();
            }

            GraphicsDevice device = GraphicsDevice;

            RasterizerState rasState = device.RasterizerState;
            BlendState blendState = device.BlendState;
            DepthStencilState stencilState = device.DepthStencilState;

            device.BlendState = BlendState.AlphaBlend;
            device.DepthStencilState = DepthStencilState.DepthRead;

            if (basicEffect.TextureEnabled)
            {
                //device.SamplerStates[0] = textureGeometrySamplerState;
            }
            
            if (isClipped)
            {
                device.RasterizerState = clippingRasterizeState;
            }
            else
            {
                device.RasterizerState = rasterizeStateGeometry;
            }
            
            basicEffect.World = Matrix.CreateTranslation(position.X, position.Y, depth) * transformMatrix;
            basicEffect.View = Matrix.CreateLookAt(new Vector3(0.0f, 0.0f, 1f), Vector3.Zero, Vector3.Up);
            basicEffect.Projection = Matrix.CreateOrthographicOffCenter(0, (float)device.Viewport.Width, (float)device.Viewport.Height, 0, 1.0f, 1000.0f);
            
            device.SetVertexBuffer(monoGameBuffer.VertexBuffer);
            foreach (EffectPass pass in basicEffect.CurrentTechnique.Passes)
            {
                pass.Apply();

                switch (buffer.PrimitiveType)
                {
                    case GeometryPrimitiveType.TriangleList:
                        device.DrawPrimitives(PrimitiveType.TriangleList, 0, monoGameBuffer.PrimitiveCount);
                        break;
                    case GeometryPrimitiveType.TriangleStrip:
                        device.DrawPrimitives(PrimitiveType.TriangleStrip, 0, monoGameBuffer.PrimitiveCount);
                        break;
                    case GeometryPrimitiveType.LineList:
                        device.DrawPrimitives(PrimitiveType.LineList, 0, monoGameBuffer.PrimitiveCount);
                        break;
                    case GeometryPrimitiveType.LineStrip:
                        device.DrawPrimitives(PrimitiveType.LineStrip, 0, monoGameBuffer.PrimitiveCount);
                        break;
                    default:
                        break;
                }                
            }

            device.DepthStencilState = stencilState;
            device.BlendState = blendState;
            device.RasterizerState = rasState;

            if (isSpriteRenderInProgress)
            {
                if (isClipped)
                {
                    spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, clippingRasterizeState, currentActiveEffect, transformMatrix);
                }
                else
                {
                    spriteBatch.Begin(effect: currentActiveEffect, transformMatrix: transformMatrix);
                }
            }
        }

        /// <summary>
        /// Draws the geometry texture.
        /// </summary>
        /// <param name="buffer">The buffer.</param>
        /// <param name="position">The position.</param>
        /// <param name="texture">The texture.</param>
        /// <param name="color">The color the texture is multiplied by.</param>
        /// <param name="opacity">The opacity.</param>
        /// <param name="depth">The depth.</param>
        public override void DrawGeometryTexture(GeometryBuffer buffer, PointF position, TextureBase texture, ColorW color, float opacity, float depth)
        {
            if (basicEffect == null)
            {
                basicEffect = new BasicEffect(GraphicsDevice);
            }

            // the effect premultiplies the diffuse color by the alpha, the texture is premultiplied
            basicEffect.Alpha = color.A / (float)byte.MaxValue * opacity;
            basicEffect.DiffuseColor = new Vector3(color.R / (float)byte.MaxValue, color.G / (float)byte.MaxValue, color.B / (float)byte.MaxValue);
            basicEffect.Texture = texture.GetNativeTexture() as Texture2D;
            MonoGameGeometryBuffer monoGameBuffer = buffer as MonoGameGeometryBuffer;
            basicEffect.VertexColorEnabled = monoGameBuffer != null && monoGameBuffer.HasVertexColors;
            basicEffect.TextureEnabled = true;

            DrawGeometry(buffer, position, depth);
        }

        /// <summary>
        /// Determines whether the specified rectangle is outside of clip bounds
        /// </summary>
        /// <param name="position">The position.</param>
        /// <param name="renderSize">Size of the render.</param>
        /// <returns></returns>
        public override bool IsClipped(PointF position, Size renderSize)
        {
            if (isClipped)
            {
                Rectangle bounds;
                if (HasTransform)
                {
                    bounds = ScreenBounds(position, renderSize);
                }
                else
                {
                    bounds = new Rectangle((int)position.X, (int)position.Y, (int)renderSize.Width, (int)renderSize.Height);
                }

                if (!spriteBatch.GraphicsDevice.ScissorRectangle.Intersects(bounds))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Creates the effect.
        /// </summary>
        /// <param name="nativeEffect">The native effect.</param>
        /// <returns></returns> 
        public override EffectBase CreateEffect(object nativeEffect)
        {
            return new MonoGameEffect(nativeEffect);
        }

        /// <summary>
        /// Gets the SDF font effect.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="System.NotImplementedException"></exception>
        public override EffectBase GetSDFFontEffect()
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc />
        public override void CreateElement(long hash, Rect elementRect, bool layoutDirty, bool renderDirty)
        {
        }

        /// <inheritdoc />
        public override void CloseElement()
        {
        }
    }
}
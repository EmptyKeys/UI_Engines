using EmptyKeys.UserInterface.Media;
using System;
using System.Collections.Generic;

namespace EmptyKeys.UserInterface.Renderers
{
    /// <summary>
    /// Implements abstract Renderer
    /// </summary>
    public abstract class Renderer
    {
        private readonly Stack<MatrixF> transforms = new Stack<MatrixF>();
        private MatrixF currentTransform = MatrixF.Identity;

        /// <summary>
        /// Gets the transform of everything drawn now (render transforms of the elements being drawn, combined), it maps
        /// the positions the elements give to the screen.
        /// </summary>
        public MatrixF CurrentTransform
        {
            get { return currentTransform; }
        }

        /// <summary>
        /// Gets a value indicating whether a transform is pushed.
        /// </summary>
        public bool HasTransform
        {
            get { return transforms.Count > 0; }
        }

        /// <summary>
        /// Pushes a transform, it applies to everything drawn until PopTransform, before the transforms pushed earlier.
        /// </summary>
        /// <param name="transform">The transform.</param>
        public void PushTransform(MatrixF transform)
        {
            transforms.Push(currentTransform);
            currentTransform = transform * currentTransform;
            OnTransformChanged();
        }

        /// <summary>
        /// Removes the transform pushed last.
        /// </summary>
        public void PopTransform()
        {
            currentTransform = transforms.Pop();
            OnTransformChanged();
        }

        /// <summary>
        /// Removes all pushed transforms (a draw that threw left them pushed).
        /// </summary>
        public void ResetTransform()
        {
            if (transforms.Count > 0)
            {
                transforms.Clear();
                currentTransform = MatrixF.Identity;
                OnTransformChanged();
            }
        }

        /// <summary>
        /// Called when CurrentTransform changed, a renderer that supports transforms applies it to what it draws next.
        /// </summary>
        protected virtual void OnTransformChanged()
        {
        }

        /// <summary>
        /// Gets or sets the width of the native screen.
        /// </summary>
        /// <value>
        /// The width of the native screen.
        /// </value>
        public float NativeScreenWidth
        {
            get;
            protected set;
        }

        /// <summary>
        /// Gets or sets the height of the native screen.
        /// </summary>
        /// <value>
        /// The height of the native screen.
        /// </value>
        public float NativeScreenHeight
        {
            get;
            protected set;
        }

        /// <summary>
        /// Gets a value indicating whether is full screen.
        /// </summary>
        /// <value>
        /// <c>true</c> if is full screen; otherwise, <c>false</c>.
        /// </value>
        public abstract bool IsFullScreen
        {
            get;
        }

        /// <summary>
        /// Starts render, this is the first call when UI starts rendering
        /// </summary>
        public abstract void StartRender();

        /// <summary>
        /// Stops render, this is the last call when UI is done rendering
        /// </summary>
        public abstract void StopRender();

        /// <summary>
        /// Begins the rendering
        /// </summary>        
        public abstract void Begin();

        /// <summary>
        /// Begins the rendering with custom effect
        /// </summary>
        /// <param name="effect">The effect.</param>        
        public abstract void Begin(EffectBase effect);

        /// <summary>
        /// Ends rendering
        /// </summary>
        public abstract void End(bool endEffect = false);

        /// <summary>
        /// Begins the clipped rendering
        /// </summary>
        /// <param name="clipRect">The clip rect.</param>        
        public abstract void BeginClipped(Rect clipRect);

        /// <summary>
        /// Begins the clipped rendering with custom effect
        /// </summary>
        /// <param name="clipRect">The clip rect.</param>
        /// <param name="effect">The effect.</param>        
        public abstract void BeginClipped(Rect clipRect, EffectBase effect);

        /// <summary>
        /// Ends the clipped rendering
        /// </summary>
        public abstract void EndClipped(bool endEffect = false);

        /// <summary>
        /// Determines whether the specified rectangle is outside of clip bounds
        /// </summary>
        /// <param name="position">The position.</param>
        /// <param name="renderSize">Size of the render.</param>
        /// <returns></returns>
        public abstract bool IsClipped(PointF position, Size renderSize);

        /// <summary>
        /// Draws the text.
        /// </summary>
        /// <param name="font">The font.</param>
        /// <param name="text">The text.</param>
        /// <param name="position">The position.</param>
        /// <param name="renderSize">Size of the render.</param>
        /// <param name="color">The color of the text, not premultiplied: its alpha includes the opacity it is drawn
        /// with. A renderer that blends premultiplied colors converts it.</param>
        /// <param name="scale">The scale.</param>
        /// <param name="depth">The depth.</param>
        public abstract void DrawText(FontBase font, string text, PointF position, Size renderSize, ColorW color, PointF scale, float depth);

        /// <summary>
        /// Draws the specified texture.
        /// </summary>
        /// <param name="texture">The texture.</param>
        /// <param name="position">The position.</param>
        /// <param name="renderSize">Size of the render.</param>
        /// <param name="color">The color the texture is multiplied by, channel by channel, not premultiplied: its
        /// alpha includes the opacity it is drawn with. A renderer that blends premultiplied colors converts it.</param>
        /// <param name="centerOrigin">if set to <c>true</c> [center origin].</param>
        public abstract void Draw(TextureBase texture, PointF position, Size renderSize, ColorW color, bool centerOrigin);

        /// <summary>
        /// Draws the specified texture.
        /// </summary>
        /// <param name="texture">The texture.</param>
        /// <param name="position">The position.</param>
        /// <param name="renderSize">Size of the render.</param>
        /// <param name="color">The color the texture is multiplied by, channel by channel, not premultiplied: its
        /// alpha includes the opacity it is drawn with. A renderer that blends premultiplied colors converts it.</param>
        /// <param name="source">The source.</param>
        /// <param name="centerOrigin">if set to <c>true</c> [center origin].</param>
        public abstract void Draw(TextureBase texture, PointF position, Size renderSize, ColorW color, Rect source, bool centerOrigin);

        /// <summary>
        /// Gets the viewport.
        /// </summary>
        /// <returns></returns>
        public abstract Rect GetViewport();

        /// <summary>
        /// Creates the texture.
        /// </summary>
        /// <param name="nativeTexture">The native texture.</param>
        /// <returns></returns>
        public abstract TextureBase CreateTexture(object nativeTexture);

        /// <summary>
        /// Creates the texture.
        /// </summary>
        /// <param name="width">The width.</param>
        /// <param name="height">The height.</param>
        /// <param name="mipmap">if set to <c>true</c> [mipmap].</param>
        /// <param name="dynamic">if set to <c>true</c> [dynamic].</param>
        /// <returns></returns>
        public abstract TextureBase CreateTexture(int width, int height, bool mipmap, bool dynamic);

        /// <summary>
        /// Creates the geometry buffer.
        /// </summary>
        /// <returns></returns>
        public abstract GeometryBuffer CreateGeometryBuffer();

        /// <summary>
        /// Draws the color of the geometry.
        /// </summary>
        /// <param name="buffer">The buffer.</param>
        /// <param name="position">The position.</param>
        /// <param name="color">The color.</param>
        /// <param name="opacity">The opacity.</param>
        /// <param name="depth">The depth.</param>
        public abstract void DrawGeometryColor(GeometryBuffer buffer, PointF position, ColorW color, float opacity, float depth);

        /// <summary>
        /// Draws the geometry texture.
        /// </summary>
        /// <param name="buffer">The buffer.</param>
        /// <param name="position">The position.</param>
        /// <param name="texture">The texture.</param>
        /// <param name="opacity">The opacity.</param>
        /// <param name="depth">The depth.</param>
        public virtual void DrawGeometryTexture(GeometryBuffer buffer, PointF position, TextureBase texture, float opacity, float depth)
        {
            DrawGeometryTexture(buffer, position, texture, ColorW.White, opacity, depth);
        }

        /// <summary>
        /// Draws the geometry with a texture whose colors are multiplied by a color, channel by channel (white draws
        /// the texture as it is).
        /// </summary>
        /// <param name="buffer">The buffer.</param>
        /// <param name="position">The position.</param>
        /// <param name="texture">The texture, with premultiplied alpha.</param>
        /// <param name="color">The color the texture is multiplied by, not premultiplied.</param>
        /// <param name="opacity">The opacity.</param>
        /// <param name="depth">The depth.</param>
        public abstract void DrawGeometryTexture(GeometryBuffer buffer, PointF position, TextureBase texture, ColorW color, float opacity, float depth);

        /// <summary>
        /// Creates the font.
        /// </summary>
        /// <param name="nativeFont">The native font.</param>
        /// <returns></returns>
        public abstract FontBase CreateFont(object nativeFont);

        /// <summary>
        /// Resets the size of the native. Sets NativeScreenWidth and NativeScreenHeight based on active back buffer
        /// </summary>
        public abstract void ResetNativeSize();

        /// <summary>
        /// Creates the effect.
        /// </summary>
        /// <param name="nativeEffect">The native effect.</param>
        /// <returns></returns>
        public abstract EffectBase CreateEffect(object nativeEffect);

        /// <summary>
        /// Gets the SDF font effect.
        /// </summary>
        /// <returns></returns>
        public abstract EffectBase GetSDFFontEffect();

        /// <summary>
        /// Creates element for render purposes
        /// </summary>
        /// <param name="hash">hash of the element</param>
        /// <param name="elementRect">position and size of the element</param>
        /// <param name="layoutDirty">if layout is dirty</param>
        /// <param name="renderDirty">fi render is dirty</param>
        public abstract void CreateElement(long hash, Rect elementRect, bool layoutDirty, bool renderDirty);

        /// <summary>
        /// Closes element for render purposes
        /// </summary>        
        public abstract void CloseElement();
    }
}

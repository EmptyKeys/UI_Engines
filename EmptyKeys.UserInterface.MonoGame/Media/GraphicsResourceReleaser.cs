using System;
using System.Collections.Concurrent;
using Microsoft.Xna.Framework.Graphics;

namespace EmptyKeys.UserInterface.Media
{
    /// <summary>
    /// Releases the graphics resources the renderer created on the game thread, also when their owners are not
    /// disposed (an element that left the tree keeps its vertex buffers and gradient textures until the garbage
    /// collector takes them). MonoGame's finalizer of a resource releases the native resource on the finalizer thread,
    /// while the game thread renders: the native backends (Vulkan, DirectX 12) do not allow that and their memory
    /// gets corrupted. So the renderer takes its resources from MonoGame's finalizer, the finalizers of their owners
    /// queue them, and the renderer disposes the queue at the start of its next render.
    /// </summary>
    internal static class GraphicsResourceReleaser
    {
        private static readonly ConcurrentQueue<GraphicsResource> pending = new ConcurrentQueue<GraphicsResource>();

        /// <summary>
        /// Takes a resource the renderer created from MonoGame's finalizer: its owner disposes it, or queues it with
        /// <see cref="Release"/> from its own finalizer.
        /// </summary>
        internal static T Own<T>(T resource) where T : GraphicsResource
        {
            GC.SuppressFinalize(resource);
            return resource;
        }

        /// <summary>
        /// Queues a resource whose owner was not disposed, for the game thread; called from the owner's finalizer.
        /// </summary>
        internal static void Release(GraphicsResource resource)
        {
            if (resource != null)
            {
                pending.Enqueue(resource);
            }
        }

        /// <summary>
        /// Disposes the queued resources; called on the game thread.
        /// </summary>
        internal static void DisposePending()
        {
            GraphicsResource resource;
            while (pending.TryDequeue(out resource))
            {
                if (!resource.IsDisposed)
                {
                    resource.Dispose();
                }
            }
        }
    }
}

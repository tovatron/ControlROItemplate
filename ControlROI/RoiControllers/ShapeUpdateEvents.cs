using System.Drawing;
using System;

namespace RoiControllers
{
    /// <summary>
    /// Event manager for shape updates.
    /// </summary>
    public class ShapeUpdateEvents : IDisposable
    {
        /// <summary> Shape selected </summary>
        protected Action<ShapeBase, PointF> SelectedEvents;
        /// <summary> Shape moved </summary>
        protected Action<ShapeBase, PointF> MoveEvents;
        /// <summary> Shape rotated </summary>
        protected Action<ShapeBase, PointF> RotateEvents;
        /// <summary> Shape resized </summary>
        protected Action<ShapeBase, PointF> ResizeEvents;
        /// <summary> Shape attached </summary>
        protected Action<ShapeBase, PointF> AttachEvents;
        /// <summary> Shape detached </summary>
        protected Action<ShapeBase, PointF> DetachEvents;

        #region Event Methods
        #region Subscribe
        /// <summary> Subscribe: selected event </summary>
        public void OnSelected(Action<ShapeBase, PointF> callback)
        {
            SelectedEvents += callback;
        }
        /// <summary> Subscribe: move event </summary>
        public void OnMove(Action<ShapeBase, PointF> callback)
        {
            MoveEvents += callback;
        }
        /// <summary> Subscribe: rotate event </summary>
        public void OnRotate(Action<ShapeBase, PointF> callback)
        {
            RotateEvents += callback;
        }
        /// <summary> Subscribe: resize event </summary>
        public void OnResize(Action<ShapeBase, PointF> callback)
        {
            ResizeEvents += callback;
        }
        /// <summary> Subscribe: attach event </summary>
        public void OnAttach(Action<ShapeBase, PointF> callback)
        {
            AttachEvents += callback;
        }
        /// <summary> Subscribe: detach event </summary>
        public void OnDetach(Action<ShapeBase, PointF> callback)
        {
            DetachEvents += callback;
        }
        #endregion

        #region Unsubscribe
        /// <summary> Unsubscribe: selected event </summary>
        public void UnSelected(Action<ShapeBase, PointF> callback)
        {
            SelectedEvents -= callback;
        }
        /// <summary> Unsubscribe: move event </summary>
        public void UnMove(Action<ShapeBase, PointF> callback)
        {
            MoveEvents -= callback;
        }
        /// <summary> Unsubscribe: rotate event </summary>
        public void UnRotate(Action<ShapeBase, PointF> callback)
        {
            RotateEvents -= callback;
        }
        /// <summary> Unsubscribe: resize event </summary>
        public void UnResize(Action<ShapeBase, PointF> callback)
        {
            ResizeEvents -= callback;
        }
        /// <summary> Unsubscribe: attach event </summary>
        public void UnAttach(Action<ShapeBase, PointF> callback)
        {
            AttachEvents -= callback;
        }
        /// <summary> Unsubscribe: detach event </summary>
        public void UnDetach(Action<ShapeBase, PointF> callback)
        {
            DetachEvents -= callback;
        }
        #endregion

        #endregion
        public void Dispose() { }
    }
}

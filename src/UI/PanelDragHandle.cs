using ColossalFramework.UI;
using UnityEngine;

namespace ModsLibCS1.UI
{
    /// <summary>
    /// The title bar's drag handle (Builder.AddFrame): the game's, but the top of the window always
    /// wins. It also keeps the window on the screen while it is open, whatever moved it there.
    /// </summary>
    /// <remarks>
    /// Read from the game's IL (2026-12-15): UIDragHandle.OnMouseMove holds the window's left, right,
    /// top and then BOTTOM edge to the screen, each over the one before. A window taller than the
    /// screen therefore snapped to the screen's bottom at the first drag, its title bar above the top:
    /// nothing left to drag it back by. A player lost Volumetric Weather's panel that way. The game's
    /// handle marks its event as used before it passes it on, so eventMouseMove never fires for it:
    /// hence a handle of our own rather than a listener.
    /// </remarks>
    public sealed class PanelDragHandle : UIDragHandle
    {
        internal Frame Frame;

        /// <summary>The screen, in UI units, the window was last laid out for.</summary>
        internal Vector2 LaidFor;

        protected override void OnMouseMove(UIMouseEventParameter p)
        {
            base.OnMouseMove(p);

            if (target != null)
                Builder.KeepOnScreen(target);
        }

        /// <summary>
        /// Another resolution, another UI size (the UI Resolution mod), a window opened again after
        /// either: the window is told (Frame.ScreenChanged) and brought back on the screen.
        /// </summary>
        public override void LateUpdate()
        {
            base.LateUpdate();

            UIComponent window = target;
            if (window == null || !window.isVisible)
                return;

            Vector2 screen = Builder.ScreenSize(window);
            if (screen.x < 1f || screen.y < 1f)
                return;

            if (screen != LaidFor)
            {
                Vector2 was = LaidFor;
                LaidFor = screen;
                LibLog.Msg("the screen is " + screen.x.ToString("F0") + " x " + screen.y.ToString("F0") + " units now (it was " +
                           was.x.ToString("F0") + " x " + was.y.ToString("F0") + "): '" + window.name + "' is fitted to it");
                if (Frame != null)
                    Frame.OnScreenChanged();
            }

            Builder.KeepOnScreen(window);
        }
    }
}

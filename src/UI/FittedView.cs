using ColossalFramework.UI;
using UnityEngine;

namespace ModsLibCS1.UI
{
    /// <summary>
    /// A window as tall as the page it shows, up to the screen (Builder.AddFittedView): only a page
    /// the screen has no room for scrolls. While a page fits, nothing differs from a page placed on
    /// the window itself: no bar, nothing clipped, and a slider under the mouse takes the wheel.
    /// </summary>
    /// <remarks>
    /// The window is the component the pages sit on (the one Builder.AddFrame dressed). Its height is
    /// set here, every time a page is shown or its content changes, and again when the screen does.
    /// </remarks>
    public sealed class FittedView
    {
        /// <summary>Left free above and below a window whose page scrolls.</summary>
        public const float ScreenRoom = 20f;

        /// <summary>Scrolls the page while it doesn't fit.</summary>
        public ScrollView Scroll;

        /// <summary>The least the page's part of the window is high, whatever the page holds.</summary>
        public float MinHeight;

        internal UIComponent Window;
        internal float Top;
        internal float Bottom;

        private UIComponent _page;
        private float _content;

        /// <summary>Whether the page shown is taller than the screen allows.</summary>
        public bool Scrolls
        {
            get { return Scroll.MaxOffset > 0.5f; }
        }

        /// <summary>A page: as wide as the window's inside, at its top. The caller shows it and hides the others.</summary>
        public UIPanel AddPage()
        {
            return Scroll.AddPage();
        }

        /// <summary>
        /// The page shown now and how tall its content is: the window takes that height, as far as the
        /// screen allows, and stays on the screen. Call it again whenever the content's height changes.
        /// </summary>
        public void Show(UIComponent page, float content)
        {
            _page = page;
            _content = content;
            Fit();
        }

        /// <summary>
        /// Scrolls just enough for the stretch from <paramref name="top"/> to <paramref name="bottom"/>
        /// (in the page) to show. Nothing while the page fits.
        /// </summary>
        public void Reveal(float top, float bottom)
        {
            if (Scrolls)
                Scroll.Reveal(top, bottom);
        }

        /// <summary>The window's height for its page and the screen as they are now.</summary>
        public void Fit()
        {
            if (_page == null || Window == null)
                return;

            float height = WindowHeight(Mathf.Max(MinHeight, _content), Builder.ScreenSize(Window).y - Top - Bottom);
            Scroll.Resize(height);
            _page.height = Mathf.Max(_content, height);
            Scroll.Show(_page, _content);
            Window.height = Top + height + Bottom;
            Builder.KeepOnScreen(Window);
        }

        /// <summary>
        /// How high the pages' part is for a page <paramref name="wanted"/> high where the screen has
        /// <paramref name="room"/>: all of it when it fits, else the room less what is left free. (Pure.)
        /// </summary>
        public static float WindowHeight(float wanted, float room)
        {
            return wanted <= room ? wanted : Mathf.Max(1f, Mathf.Floor(room - 2f * ScreenRoom));
        }
    }
}

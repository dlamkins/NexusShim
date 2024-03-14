using Blish_HUD.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NexusShim {
    internal class LeftOffsetTrick : Control {

        /*
         * For some reason `LeftOffset` was left exposed on CornerIcon, but the overlay
         * service updates it every frame anyways.  We slip in after the update loop by
         * placing a control that renders before anything else (via zindex) and then
         * using that as an opportunity to set the LeftOffset before the CornerIcons render.
         * 
         * Dirty? Yes. Works? Yes.
         * 
         */

        public uint IconCount { get; set; }

        public LeftOffsetTrick() {
            this.ZIndex = int.MinValue;
        }

        protected override void Paint(SpriteBatch spriteBatch, Rectangle bounds) {
            // the icons measure 39x39 when UI size is set to Largest making them
            // approximately 35.3 when UI size is set to Large.
            CornerIcon.LeftOffset = (int)(35.3 * (this.IconCount + 1)) + 2;
        }
    }
}

using Blish_HUD.Controls;
using Blish_HUD.Graphics.UI;
using Blish_HUD.Modules;
using Microsoft.Xna.Framework;
using NexusShim.Nexus;
using NexusShim.UI;
using System;
using System.ComponentModel.Composition;
using System.Threading.Tasks;

namespace NexusShim {

    [Export(typeof(Module))]
    public class NexusShim : Module {

        private const int UPDATE_INTERVAL = 750;
        private const int NEXUS_INTERVAL = 5000;
        private double _lastUpdate = 0;

        [ImportingConstructor]
        public NexusShim([Import("ModuleParameters")] ModuleParameters moduleParameters) : base(moduleParameters) { /* NOOP */ }

        private NexusIntegration _nexus;
        private uint _iconCount = 0;
        private int _originalLeftOffset;

        protected override async Task LoadAsync() {
            _nexus = new NexusIntegration();
        }

        protected override void OnModuleLoaded(EventArgs e) {
            base.OnModuleLoaded(e);

            _originalLeftOffset = CornerIcon.LeftOffset;

            _nexus.TryOpen();
        }

        protected override void Update(GameTime gameTime) {
            double tm = gameTime.TotalGameTime.TotalMilliseconds;

            if (_nexus.Active && tm - _lastUpdate > UPDATE_INTERVAL) {
                _nexus.Update();
                UpdateCornerIcons();
                CornerIcon.LeftOffset = (int)(33 * (_iconCount + 2));
                _lastUpdate = tm;
            } else if (!_nexus.Active && tm - _lastUpdate > NEXUS_INTERVAL) {
                _nexus.TryOpen();
                _lastUpdate = tm;
            }
        }

        private void UpdateCornerIcons() {
            if (_nexus.IconMode == IconMode.Extend) {
                _iconCount = _nexus.IconVertical 
                    ? 1 
                    : _nexus.IconQuantity;
            } else {
                _iconCount = 0;
            }
        }

        public override IView GetSettingsView() {
            return new NexusStatusView(_nexus);
        }

        protected override void Unload() {
            _nexus?.Unload();

            CornerIcon.LeftOffset = _originalLeftOffset;
        }
    }
}

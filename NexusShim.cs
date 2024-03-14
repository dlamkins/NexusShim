using Blish_HUD;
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
        private LeftOffsetTrick _lot;

        protected override async Task LoadAsync() {
            _lot = new LeftOffsetTrick() {
                Parent = GameService.Graphics.SpriteScreen
            };

            _nexus = new NexusIntegration();
        }

        protected override void OnModuleLoaded(EventArgs e) {
            base.OnModuleLoaded(e);

            _nexus.TryOpen();
        }

        protected override void Update(GameTime gameTime) {
            double tm = gameTime.TotalGameTime.TotalMilliseconds;

            if (_nexus.Active && tm - _lastUpdate > UPDATE_INTERVAL) {
                _nexus.Update();
                UpdateCornerIcons();
                _lastUpdate = tm;
            } else if (!_nexus.Active && tm - _lastUpdate > NEXUS_INTERVAL) {
                _nexus.TryOpen();
                _lastUpdate = tm;
            }
        }

        private void UpdateCornerIcons() {
            if (_nexus.IconMode == IconMode.Extend) {
                _lot.IconCount = _nexus.IconVertical 
                    ? 1 
                    : _nexus.IconQuantity;
            } else {
                _lot.IconCount = 0;
            }
        }

        public override IView GetSettingsView() {
            return new NexusStatusView(_nexus);
        }

        protected override void Unload() {
            _lot?.Dispose();
            _nexus?.Unload();
        }
    }
}

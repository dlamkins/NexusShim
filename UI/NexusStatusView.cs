using Blish_HUD.Controls;
using Blish_HUD.Graphics.UI;
using NexusShim.Nexus;
using System.Timers;

namespace NexusShim.UI {
    internal class NexusStatusView : View {

        private NexusIntegration _nexus;
        private Timer _updateTimer;

        private Label _statusLable;

        public NexusStatusView(NexusIntegration nexus) {
            _nexus = nexus;
            _updateTimer = new Timer() {
                AutoReset = true,
                Interval = 1000
            };
            _updateTimer.Elapsed += UpdateTimer_Elapsed;
        }

        private void UpdateTimer_Elapsed(object sender, ElapsedEventArgs e) {
            if (_statusLable == null || _nexus == null) {
                return;
            }

            _statusLable.Text = _nexus.Active ? "Connected to Nexus." : "Not connected to Nexus.";
        }

        protected override void Build(Container buildPanel) {
            _statusLable = new Label() {
                Text = "Loading...",
                Width = buildPanel.Width,
                Height = buildPanel.Height,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Middle,
                Parent = buildPanel
            };

            _updateTimer.Enabled = true;
            UpdateTimer_Elapsed(null, null);
        }

        protected override void Unload() {
            _updateTimer.Elapsed -= UpdateTimer_Elapsed;
            _updateTimer.Dispose();
        }

    }
}

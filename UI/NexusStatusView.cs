using Blish_HUD.Controls;
using Blish_HUD.Graphics.UI;
using NexusShim.Nexus;
using System.Timers;

namespace NexusShim.UI {
    internal class NexusStatusView : View {

        private NexusIntegration _nexus;
        private Timer _updateTimer;

        private Label _statusLabel;

        public NexusStatusView(NexusIntegration nexus) {
            _nexus = nexus;
            _updateTimer = new Timer() {
                AutoReset = true,
                Interval = 1000
            };
            _updateTimer.Elapsed += UpdateTimer_Elapsed;
        }

        private void UpdateTimer_Elapsed(object sender, ElapsedEventArgs e) {
            if (_statusLabel == null || _nexus == null) {
                return;
            }

            _statusLabel.Text = _nexus.Active ? "Connected to Nexus." : "Not connected to Nexus.";
        }

        protected override void Build(Container buildPanel) {
            _statusLabel = new Label() {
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

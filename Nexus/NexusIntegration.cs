using Blish_HUD;
using System;
using System.IO;
using System.IO.MemoryMappedFiles;

namespace NexusShim.Nexus {
    internal class NexusIntegration {

        private static readonly Logger Logger = Logger.GetLogger<NexusShim>();

        private const string NEXUS_MM_NAME = "DL_NEXUS_LINK_{0}";

        private MemoryMappedFile _file;
        private MemoryMappedViewAccessor _accessor;

        private string _nexusLinkName;
        private NexusLinkData _rawMem;

        public bool Active { get; private set; } = false;

        public uint IconQuantity => this.Active ? _rawMem.AmountIcons : 0;
        public IconMode IconMode => this.Active ? (IconMode)_rawMem.Mode : IconMode.Custom;
        public bool IconVertical => this.Active ? _rawMem.IsVerticalLayout : false;

        public void TryOpen() {
            // Cleanup
            Close();

            try {
                if (GameService.GameIntegration.Gw2Instance.Gw2Process == null) {
                    // Game isn't running yet.
                    return;
                }

                _nexusLinkName = string.Format(NEXUS_MM_NAME, GameService.GameIntegration.Gw2Instance.Gw2Process.Id);

                _file = MemoryMappedFile.OpenExisting(_nexusLinkName, MemoryMappedFileRights.Read);
                _accessor = _file.CreateViewAccessor(0, 49, MemoryMappedFileAccess.Read);

                this.Active = true;
                Logger.Info($"Opened Nexus' shared memory ({_nexusLinkName}).");
            } catch (FileNotFoundException) {
                // Nexus isn't running
                Close();
            } catch (Exception ex) {
                Logger.Debug(ex, "Failed to open Nexus' shared memory ({0}).", _nexusLinkName);
                Close();
            }
        }

        public void Update() {
            if (!this.Active) {
                return;
            }

            try {
                _rawMem = new NexusLinkData {
                    AmountIcons      = _accessor.ReadUInt32(40),
                    Mode             = _accessor.ReadUInt32(44),
                    IsVerticalLayout = _accessor.ReadBoolean(48)
                };
            } catch (Exception ex) {
                Logger.Warn(ex, $"Failed read Nexus memory ({_nexusLinkName}).");
                Close();
            }
        }

        private void Close() {
            this.Active = false;

            _accessor?.Dispose();
            _accessor = null;

            _file?.Dispose();
            _file = null;
        }

        public void Unload() {
            Close();
        }

    }
}

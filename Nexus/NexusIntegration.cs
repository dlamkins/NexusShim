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
            try {
                if (GameService.GameIntegration.Gw2Instance.Gw2Process == null) {
                    // Game isn't running yet.
                    return;
                }

                _nexusLinkName = string.Format(NEXUS_MM_NAME, GameService.GameIntegration.Gw2Instance.Gw2Process.Id);

                _file = MemoryMappedFile.OpenExisting(_nexusLinkName, MemoryMappedFileRights.Read);
                _accessor = _file.CreateViewAccessor(0, 49, MemoryMappedFileAccess.Read);

                this.Active = true;
                Logger.Info($"Successfully read Nexus' shared memory ({_nexusLinkName}).");
            } catch (FileNotFoundException) {
                // Nexus isn't running
                this.Active = false;
            } catch (Exception) {
                this.Active = false;
            }
        }

        public void Update() {
            if (!this.Active) {
                return;
            }

            try {
                _accessor.Read(40, out _rawMem);
            } catch (Exception ex) {
                Logger.Warn(ex, $"Failed read Nexus memory ({_nexusLinkName}).");
                this.Active = false;
            }
        }

        public void Unload() {
            _accessor?.Dispose();
            _file?.Dispose();
        }

    }
}

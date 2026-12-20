using UnityModManagerNet;

namespace DV_CommsRadioToolkit
{
    public class Settings : UnityModManager.ModSettings, IDrawable
    {
        [Draw("Enable logging")]
        public bool enableLogging = false;

        public bool DisableClearingBehaviour = false;
        public bool DisableCrewVehicleSpawn = false;
        public bool DisableDirectJunctionSwitchingBehaviour = false;

        public void Draw()
        {
            this.Draw(Main.mod);
        }

        public void OnChange()
        {
        }

        public void Save()
        {
            Save(this, Main.mod);
        }
    }
}

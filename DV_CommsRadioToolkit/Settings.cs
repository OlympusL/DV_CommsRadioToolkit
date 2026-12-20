using UnityModManagerNet;

namespace DV_CommsRadioToolkit
{
    public class Settings : UnityModManager.ModSettings, IDrawable
    {
        [Draw("Enable logging")]
        public bool enableLogging = false;

		public bool DisableCrewVehicleSpawn => true;
		public bool DisableClearingBehaviour => true;
		public bool DisableDirectJunctionSwitchingBehaviour => true;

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

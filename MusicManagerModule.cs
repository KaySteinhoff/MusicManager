using System.Diagnostics;
using System.IO;
using MBEasyMod;
using MBEasyMod.Helpers;
using MBEasyMod.Managers;
using MBEasyMod.Notification;
using MusicManager.Managers;
using TaleWorlds.CampaignSystem.ViewModelCollection.GameMenu.Overlay;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace MusicManager
{
    public class MusicManagerModule : MBSubModuleBase
    {
        protected override void OnSubModuleLoad()
        {
            UpdateManager.CheckNewestVersion();
        }

        protected override void OnBeforeInitialModuleScreenSetAsRoot()
        {
            MBConsole.ConsoleColor = new Color(0.7f, 1.0f, 0.7f);
            MBConsole.Log("Music Manager successdully loaded!");
            MBConsole.ConsoleColor = Color.White;
        }

        public override void OnInitialState()
        {
            if(UpdateManager.CanUpdate)
                MBPopup.ShowSimplePopup("New 'Music Manager' version available!", "A new version of 'Music Manager' is available! Do you wish to update?", "Update", "Ignore", UpdateMusicManager, ()=>{});
        }

        private void UpdateMusicManager()
        {
            UpdateManager.Update();
            MBPopup.ShowSimpleNotificationPopup("Update installed", "The newest version of 'Music Manager' has been installed! Please restart the application to apply the update.", "Ok", ()=>{});
        }
    }
}

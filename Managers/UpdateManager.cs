using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using MBEasyMod.Helpers;
using MBEasyMod.Managers;
using MusicManager.Helpers;

namespace MusicManager.Managers
{
    public class UpdateManager
    {
        private static UpdateManager instance = null;
        private string versionPrefix = ConstantsHelper.Version;
        private bool canUpdate = false;

        private static UpdateManager Instance
        {
            get
            {
                if (instance == null)
                    instance = new UpdateManager();
                return instance;
            }
        }

        private UpdateManager() { }

        public static bool CanUpdate { get => Instance.canUpdate; }

        public static void CheckNewestVersion()
        {
            try
            {
                LoggingManager.LogMessage("Fetching current version...");
                RespondBodyHelper resp = new RespondBodyHelper($"https://raw.githubusercontent.com/KaySteinhoff/{ConstantsHelper.Name}/master/MusicManager.csproj");
                byte[] buf = resp.FetchBody();
                string xml = Encoding.UTF8.GetString(buf, 0, buf.Length);
                LoggingManager.LogMessage("*.csproj file fetched! Parsing...");

                XDocument doc = XDocument.Parse(xml);

                LoggingManager.LogMessage("*.csproj file parsed! Checking for higher version...");
                XElement versionNode = doc.Root.Element("PropertyGroup").Element("Version");
                if (new Version(versionNode.Value).CompareTo(new Version(ConstantsHelper.Version)) <= 0)
                    return;

                Instance.canUpdate = true;
                Instance.versionPrefix = versionNode.Value;
            }
            catch (Exception e)
            {
                LoggingManager.LogException(e);
            }
        }

        private void CopyDirectoryContent(string sourceDirectory, string destinationDirectory, string fileMatchRegex)
        {
            string[] files = Directory.GetFiles(sourceDirectory);
            for (int i = 0; i < files.Length; ++i)
                if (Regex.IsMatch(files[i], fileMatchRegex))
                    File.Copy(files[i], destinationDirectory + Path.GetFileName(files[i]));
        }

        public static void Update()
        {
            if (ConstantsHelper.Version == Instance.versionPrefix)
                return;
            try
            {
                // Download zip
                LoggingManager.LogMessage("Downloading zip file of newest version...");
                RespondBodyHelper resp = new RespondBodyHelper($"https://github.com/KaySteinhoff/{ConstantsHelper.Name}/releases/download/{Instance.versionPrefix}/MusicManager.zip");
                Stream target = File.Open($"{ConstantsHelper.ModuleFolder}{Instance.versionPrefix}.zip", FileMode.Create);
                byte[] data = resp.FetchBody(new KeyValuePair<string, string>[] { new KeyValuePair<string, string>("user-agent", "anything") });
                target.Write(data, 0, data.Length);
                target.Close();
                LoggingManager.LogMessage("Newest version downloaded! Extracting...");

                // Extract data
                ZipFile.ExtractToDirectory($"{ConstantsHelper.ModuleFolder}{Instance.versionPrefix}.zip", ConstantsHelper.ModuleFolder + Instance.versionPrefix);
                // Replace existing files with downloaded files(keep old config file)
                Instance.CopyDirectoryContent($"{ConstantsHelper.ModuleFolder}{Instance.versionPrefix}/{ConstantsHelper.Name}/bin/Win64_Shipping_Client", $"{ConstantsHelper.ModuleFolder}/bin/Win64_Shipping_Client/", ".");
                Instance.CopyDirectoryContent($"{ConstantsHelper.ModuleFolder}{Instance.versionPrefix}/{ConstantsHelper.Name}/Module_Data", $"{ConstantsHelper.ModuleFolder}/Module_Data/", "^(?!.+\\/?config\\.dat).+$");
                LoggingManager.LogMessage("Files extracted! Cleaning up...");

                // Clean up
                File.Delete($"{ConstantsHelper.ModuleFolder}{Instance.versionPrefix}.zip");
                Directory.Delete(ConstantsHelper.ModuleFolder + Instance.versionPrefix, true);
            }
            catch (Exception e)
            {
                LoggingManager.LogException(e);
            }
        }
    }
}
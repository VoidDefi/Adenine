using Microsoft.Win32;
using System.Runtime.InteropServices;

namespace Adenine
{
    internal class IconsSetter
    {

        private static string ProgramName => "AdenineLang";

        private static string MainFileExtension => ".adn";

        private static string PlasmidFileExtension => ".plm";

        public static void SetDefaultIcons(bool rewrite)
        {
            string dataDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\Adenine\\";

            if (!Directory.Exists(dataDir))
            {
                Directory.CreateDirectory(dataDir);
            }

            if (!File.Exists(dataDir + "adn.ico"))
            {
                File.Copy("adn.ico", dataDir + "adn.ico");
            }

            using (RegistryKey key = Registry.ClassesRoot.OpenSubKey(MainFileExtension))
            {
                if (key == null || rewrite)
                    SetIcon(MainFileExtension, dataDir + "adn.ico");
            }

            if (!File.Exists(dataDir + "plm.ico"))
            {
                File.Copy("plm.ico", dataDir + "plm.ico");
            }

            using (RegistryKey key = Registry.ClassesRoot.OpenSubKey(PlasmidFileExtension))
            {
                if (key == null || rewrite)
                    SetIcon(PlasmidFileExtension, dataDir + "plm.ico");
            }

            if (!File.Exists(dataDir + "gex.ico"))
            {
                File.Copy("gex.ico", dataDir + "gex.ico");
            }

            using (RegistryKey key = Registry.ClassesRoot.OpenSubKey(".gex"))
            {
                if (key == null || rewrite)
                    SetIcon(".gex", dataDir + "gex.ico");
            }

            ApplyIcons();
        }

        private static void SetIcon(string extension, string iconPath)
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey($@"Software\Classes\{extension}", true))
            {
                key?.SetValue("", ProgramName, RegistryValueKind.String);
            }

            using (RegistryKey skey = Registry.CurrentUser.CreateSubKey($@"Software\Classes\{extension}\DefaultIcon", true))
            {
                skey?.SetValue("", iconPath, RegistryValueKind.String);
            }
        }

        private static uint SHCNE_ASSOCCHANGED = 0x08000000;
        private static uint SHCNF_IDLIST = 0x0000;

        [DllImport("Shell32.dll")]
        private static extern void SHChangeNotify
        (
            uint wEventId,
            uint uFlags,
            IntPtr dwItem1,
            IntPtr dwItem2
        );

        private static void ApplyIcons()
        {
            SHChangeNotify(SHCNE_ASSOCCHANGED, SHCNF_IDLIST, IntPtr.Zero, IntPtr.Zero);
        }
    }
}

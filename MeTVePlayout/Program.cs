using System;
using System.IO;
using System.Windows.Forms;
using MeTVePlayout.Models;
using MeTVePlayout.Services;
using MeTVePlayout.UI;

namespace MeTVePlayout
{
    internal static class Program
    {
        [System.STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string basePath = Application.StartupPath;
            string dataPath = Path.Combine(basePath, "Data", "snapshot.xml");
            string assetPath = Path.Combine(basePath, "Assets");

            var store = new DataStore(dataPath);
            var snapshot = store.Load();
            if (snapshot == null)
            {
                snapshot = DemoDataFactory.CreateDemoSnapshot();
                store.Save(snapshot);
            }

            var branding = new BrandingService(assetPath);
            var accountService = new AccountService(snapshot);
            if (accountService.EnsureBuiltInAccounts())
            {
                store.Save(snapshot);
            }

            OperatorAccount account = null;
            using (var loginForm = new AccountLoginForm(accountService, branding, Environment.UserName))
            {
                if (loginForm.ShowDialog() != DialogResult.OK || loginForm.AuthenticatedAccount == null)
                {
                    return;
                }

                account = loginForm.AuthenticatedAccount;
            }

            store.Save(snapshot);
            var engine = new PlayoutEngine(snapshot);
            Application.Run(new MainForm(engine, store, branding, account));
        }
    }
}

using System.Drawing;
using System.IO;

namespace MeTVePlayout.Services
{
    public class BrandingService
    {
        public BrandingService(string assetPath)
        {
            AssetPath = assetPath;
            Banner = LoadIfPresent("logo-banner.png");
            Background = LoadIfPresent("background.png");
        }

        public string AssetPath { get; private set; }
        public Image Banner { get; private set; }
        public Image Background { get; private set; }

        private Image LoadIfPresent(string fileName)
        {
            string fullPath = Path.Combine(AssetPath, fileName);
            if (!File.Exists(fullPath))
            {
                return null;
            }

            return Image.FromFile(fullPath);
        }
    }
}

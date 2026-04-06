using System.IO;
using System.Xml.Serialization;
using MeTVePlayout.Models;

namespace MeTVePlayout.Services
{
    public class DataStore
    {
        public DataStore(string snapshotPath)
        {
            SnapshotPath = snapshotPath;
        }

        public string SnapshotPath { get; private set; }

        public AppSnapshot Load()
        {
            if (!File.Exists(SnapshotPath))
            {
                return null;
            }

            using (var stream = File.OpenRead(SnapshotPath))
            {
                var serializer = new XmlSerializer(typeof(AppSnapshot));
                var snapshot = serializer.Deserialize(stream) as AppSnapshot;
                if (snapshot != null)
                {
                    snapshot.EnsureInitialized();
                }

                return snapshot;
            }
        }

        public void Save(AppSnapshot snapshot)
        {
            if (snapshot == null)
            {
                return;
            }

            snapshot.EnsureInitialized();

            string directory = Path.GetDirectoryName(SnapshotPath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using (var stream = File.Create(SnapshotPath))
            {
                var serializer = new XmlSerializer(typeof(AppSnapshot));
                serializer.Serialize(stream, snapshot);
            }
        }
    }
}

using System;
using System.IO;
using Penebusan.Campaign;
using UnityEngine;

namespace Penebusan.Persistence
{
    public enum SaveStatus { Missing, Valid, RecoveredBackup, Invalid, Unavailable }

    public sealed class CampaignSaveStore
    {
        private readonly string path;
        public CampaignSaveStore(string directory) => path = Path.Combine(directory, "campaign.json");

        public SaveStatus Load(out CampaignProgress progress)
        {
            var primary = Read(path, out progress);
            if (primary == SaveStatus.Valid) return primary;
            var backup = Read(path + ".bak", out progress);
            if (backup == SaveStatus.Valid) return SaveStatus.RecoveredBackup;
            if (primary == SaveStatus.Unavailable || backup == SaveStatus.Unavailable) return SaveStatus.Unavailable;
            return primary == SaveStatus.Missing && backup == SaveStatus.Missing ? SaveStatus.Missing : SaveStatus.Invalid;
        }

        public bool TrySave(CampaignProgress progress, out string error)
        {
            if (progress == null || !progress.TryCheckpoint(out _))
            {
                error = "The checkpoint is invalid.";
                return false;
            }

            string temporary = path + ".tmp";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                var primary = Read(path, out _);
                if (primary == SaveStatus.Unavailable)
                {
                    error = "The existing save could not be read.";
                    return false;
                }
                using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    byte[] data = System.Text.Encoding.UTF8.GetBytes(JsonUtility.ToJson(progress, true));
                    stream.Write(data, 0, data.Length);
                    stream.Flush(true);
                }
                // A corrupt primary must never replace the last known good backup.
                if (primary == SaveStatus.Missing) File.Move(temporary, path);
                else File.Replace(temporary, path, primary == SaveStatus.Valid ? path + ".bak" : null);
                error = null;
                return true;
            }
            catch (IOException) { error = "The checkpoint could not be written. Check storage and retry."; }
            catch (UnauthorizedAccessException) { error = "The save location is not writable."; }
            return false;
        }

        private static SaveStatus Read(string file, out CampaignProgress progress)
        {
            progress = null;
            try
            {
                using (var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    if (stream.Length == 0 || stream.Length > 64 * 1024) return SaveStatus.Invalid;
                    using (var reader = new StreamReader(stream))
                    {
                        var candidate = JsonUtility.FromJson<CampaignProgress>(reader.ReadToEnd());
                        if (candidate == null || !candidate.TryCheckpoint(out _)) return SaveStatus.Invalid;
                        progress = candidate;
                        return SaveStatus.Valid;
                    }
                }
            }
            catch (FileNotFoundException) { return SaveStatus.Missing; }
            catch (DirectoryNotFoundException) { return SaveStatus.Missing; }
            catch (ArgumentException) { return SaveStatus.Invalid; }
            catch (IOException) { return SaveStatus.Unavailable; }
            catch (UnauthorizedAccessException) { return SaveStatus.Unavailable; }
        }
    }
}

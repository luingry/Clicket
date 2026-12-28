using System;
using System.IO;
using System.Text.RegularExpressions;

namespace Clicket.Core;

/// <summary>
/// The temp files script steps run from. Each is removed when its script ends; one left by a run that could not clean up
/// is removed at a later start.
/// </summary>
public static class ScriptFiles
{
    private static readonly Regex OwnName = new Regex(@"\Ascript-[0-9a-f]{32}\.ps1\z", RegexOptions.CultureInvariant);

    /// <summary>A script started before Clicket restarted may still be running; nothing younger than this is touched.</summary>
    public static readonly TimeSpan StaleAfter = TimeSpan.FromDays(1);

    public static string Folder => Path.Combine(Path.GetTempPath(), "Clicket");

    public static string NewPath() => Path.Combine(Folder, "script-" + Guid.NewGuid().ToString("N") + ".ps1");

    /// <summary>Deletes stale files with Clicket's own naming that nothing has open; returns how many.</summary>
    public static int DeleteStale(string folder, DateTime utcNow)
    {
        var deleted = 0;
        try
        {
            if (!Directory.Exists(folder)) return 0;
            foreach (var path in Directory.GetFiles(folder, "script-*.ps1"))
            {
                if (!OwnName.IsMatch(Path.GetFileName(path))) continue;
                try
                {
                    if (utcNow - File.GetLastWriteTimeUtc(path) < StaleAfter) continue;
                    // Opened without sharing, so a file in use fails here and stays.
                    using (new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None, 1, FileOptions.DeleteOnClose)) { }
                    deleted++;
                }
                catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
                {
                    // In use or protected: left for another start.
                }
            }
        }
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
        {
            // The folder went away or cannot be listed.
        }
        return deleted;
    }
}

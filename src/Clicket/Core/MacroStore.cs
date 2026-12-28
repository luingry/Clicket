using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading;

namespace Clicket.Core;

/// <summary>
/// The macro library on disk (macros.json). Atomic writes keep a .bak; a file that does not parse is quarantined
/// as .corrupt-&lt;timestamp&gt; and the backup is used, so a bad write never silently empties the library. A file that
/// exists but cannot be opened is reported, never taken for an empty library.
/// </summary>
public static class MacroStore
{
    private static readonly DataContractJsonSerializer LibrarySerializer = new DataContractJsonSerializer(typeof(LibraryFile));
    private static readonly DataContractJsonSerializer MacroSerializer = new DataContractJsonSerializer(typeof(Macro));

    /// <summary>
    /// Largest files read, so a wrong file does not exhaust memory. An hour of 1000 Hz mouse movement is about 15 MB and a
    /// full-desktop picture a few tens of MB; an export any bigger than this could not be built in memory either.
    /// </summary>
    public const long MaxImportBytes = 512L * 1024 * 1024, MaxLibraryBytes = 1024L * 1024 * 1024;

    /// <summary>
    /// Reads the library. False when a file is there but could not be opened after <paramref name="attempts"/> tries, 100 ms
    /// apart: the macros are unknown then, and the caller must not save over them. A missing library is an empty one.
    /// </summary>
    public static bool TryLoad(string path, out List<Macro> macros, Action<string>? log = null, int attempts = 1, long maxBytes = MaxLibraryBytes)
    {
        foreach (var candidate in new[] { path, path + ".bak" })
        {
            try
            {
                var bytes = Read(candidate, attempts, maxBytes);
                if (bytes == null || bytes.Length == 0) continue;
                if (!JsonDepth.IsWithin(bytes)) throw new SerializationException("Nested too deeply.");
                using var stream = new MemoryStream(bytes);
                var file = LibrarySerializer.ReadObject(stream) as LibraryFile ?? throw new SerializationException("Not a library.");
                macros = Normalize(file.Macros);
                return true;
            }
            catch (Exception e) when (e is SerializationException || e is System.Xml.XmlException || e is InvalidCastException || e is ArgumentException || e is FormatException)
            {
                log?.Invoke("Library file unreadable, quarantined: " + candidate + " (" + e.GetType().Name + ")");
                Quarantine(candidate);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                log?.Invoke("Library file could not be read: " + candidate + " (" + e.GetType().Name + ")");
                macros = new List<Macro>();
                return false;
            }
        }
        macros = new List<Macro>();
        return true;
    }

    /// <summary>
    /// The library after it became readable again: what the file holds, then the macros made meanwhile.
    /// </summary>
    public static List<Macro> Merge(IEnumerable<Macro> stored, IEnumerable<Macro> made)
    {
        var merged = new List<Macro>(stored);
        merged.AddRange(made);
        return Normalize(merged);
    }

    /// <summary>The bytes of a file, null when there is none. Opened rather than asked about: File.Exists also says no when access is denied.</summary>
    private static byte[]? Read(string path, int attempts, long maxBytes)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                if (stream.Length > maxBytes) throw new IOException("Larger than " + maxBytes + " bytes.");
                var bytes = new byte[stream.Length];
                for (var read = 0; read < bytes.Length;)
                {
                    var count = stream.Read(bytes, read, bytes.Length - read);
                    if (count == 0) throw new EndOfStreamException();
                    read += count;
                }
                return bytes;
            }
            catch (Exception e) when (e is FileNotFoundException || e is DirectoryNotFoundException)
            {
                return null;
            }
            catch (Exception e) when ((e is IOException || e is UnauthorizedAccessException) && attempt < attempts)
            {
                Thread.Sleep(100);
            }
        }
    }

    public static void Save(string path, IEnumerable<Macro> macros)
    {
        var file = new LibraryFile { Macros = new List<Macro>(macros) };
        AtomicFile.WriteAllText(path, Serialize(LibrarySerializer, file));
    }

    public static string ExportMacro(Macro macro) => Serialize(MacroSerializer, macro);

    /// <summary>Reads an exported file (see <see cref="ImportMacro"/>); null when it holds no macro or is over the size limit.</summary>
    public static Macro? ImportFile(string path, long maxBytes = MaxImportBytes) =>
        new FileInfo(path).Length > maxBytes ? null : ImportMacro(File.ReadAllText(path, Encoding.UTF8));

    /// <summary>
    /// A macro read from an exported file, with a fresh id so it never replaces an existing one. It arrives turned off, with
    /// no hotkey and off the pad, whatever the file says: only the user makes a macro live on this PC.
    /// </summary>
    public static Macro? ImportMacro(string json)
    {
        try
        {
            var bytes = Encoding.UTF8.GetBytes(json);
            if (!JsonDepth.IsWithin(bytes)) return null;
            using var stream = new MemoryStream(bytes);
            var list = Normalize(new List<Macro> { (Macro)MacroSerializer.ReadObject(stream) });
            if (list.Count == 0 || list[0].Name.Length == 0 && list[0].Steps.Count == 0) return null;
            var macro = list[0];
            macro.Id = Guid.NewGuid().ToString("N");
            macro.Enabled = false;
            macro.Hotkey = default;
            macro.OnPad = false;
            return macro;
        }
        catch (Exception e) when (e is SerializationException || e is System.Xml.XmlException || e is InvalidCastException || e is ArgumentException || e is FormatException)
        {
            return null;
        }
    }

    /// <summary>True when the macro has keys from a recording: those carry the scan code of the key pressed, keys added in the editor do not.</summary>
    public static bool HasRecordedKeys(Macro macro) => macro.Steps.Exists(step => step.Kind == StepKind.Key && step.Scan != 0);

    private static string Serialize(DataContractJsonSerializer serializer, object value)
    {
        using var stream = new MemoryStream();
        using (var writer = JsonReaderWriterFactory.CreateJsonWriter(stream, new UTF8Encoding(false), ownsStream: false, indent: true))
        {
            serializer.WriteObject(writer, value);
        }
        return Encoding.UTF8.GetString(stream.ToArray());
    }

    /// <summary>Deserialization skips constructors, so missing fields arrive null: give every macro a usable shape.</summary>
    private static List<Macro> Normalize(List<Macro>? macros)
    {
        var result = new List<Macro>();
        var ids = new HashSet<string>();
        if (macros == null) return result;
        foreach (var macro in macros)
        {
            if (macro == null) continue;
            if (string.IsNullOrWhiteSpace(macro.Id) || !ids.Add(macro.Id)) macro.Id = Guid.NewGuid().ToString("N");
            ids.Add(macro.Id);
            macro.Name ??= "";
            macro.Steps.RemoveAll(step => step == null);
            result.Add(macro);
        }
        return result;
    }

    private static void Quarantine(string path)
    {
        try
        {
            File.Move(path, path + ".corrupt-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        }
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
        {
            // Left in place; the backup is still tried.
        }
    }
}

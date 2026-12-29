using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using NoMoreStuckProjectilesRedux.Data;
using NoMoreStuckProjectilesRedux.Diagnostics;

namespace NoMoreStuckProjectilesRedux.Core;

// The only place mod code reads settings from. MCM loaded -> MCM. MCM not loaded -> ModConfiguration.xml.
internal static class ModSettings
{
    private static ModConfiguration _xml = new();
    private static XmlSerializer? _serializer;
    private static McmBridge? _mcm;

    internal static bool OnlyMainHero => _mcm != null ? _mcm.OnlyMainHero() : _xml.General.OnlyMainHero;

    internal static bool AffectShields => _mcm != null ? _mcm.AffectShields() : _xml.General.AffectShields;

    internal static bool FatalHitsAlwaysStick => _mcm != null ? _mcm.FatalHitsAlwaysStick() : _xml.General.FatalHitsAlwaysStick;

    internal static int ArrowLimit => _mcm != null ? _mcm.ArrowLimit() : _xml.CharacterLimits.ArrowLimit;

    internal static int BoltLimit => _mcm != null ? _mcm.BoltLimit() : _xml.CharacterLimits.BoltLimit;

    internal static int ThrowingAxeLimit => _mcm != null ? _mcm.ThrowingAxeLimit() : _xml.CharacterLimits.ThrowingAxeLimit;

    internal static int ThrowingKnifeLimit => _mcm != null ? _mcm.ThrowingKnifeLimit() : _xml.CharacterLimits.ThrowingKnifeLimit;

    internal static int JavelinLimit => _mcm != null ? _mcm.JavelinLimit() : _xml.CharacterLimits.JavelinLimit;

    internal static int ShieldArrowLimit => _mcm != null ? _mcm.ShieldArrowLimit() : _xml.ShieldLimits.ShieldArrowLimit;

    internal static int ShieldBoltLimit => _mcm != null ? _mcm.ShieldBoltLimit() : _xml.ShieldLimits.ShieldBoltLimit;

    internal static int ShieldThrowingAxeLimit => _mcm != null ? _mcm.ShieldThrowingAxeLimit() : _xml.ShieldLimits.ShieldThrowingAxeLimit;

    internal static int ShieldThrowingKnifeLimit => _mcm != null ? _mcm.ShieldThrowingKnifeLimit() : _xml.ShieldLimits.ShieldThrowingKnifeLimit;

    internal static int ShieldJavelinLimit => _mcm != null ? _mcm.ShieldJavelinLimit() : _xml.ShieldLimits.ShieldJavelinLimit;

    internal static bool LoggingEnabled => _mcm != null ? _mcm.LoggingEnabled() : _xml.TechnicalSettings.LoggingEnabled;

    private static XmlSerializer Serializer => _serializer ??= new XmlSerializer(typeof(ModConfiguration));

    // Called on every game start (campaign and custom battle).
    internal static void Reload()
    {
        _mcm = null;
        _xml = new ModConfiguration();

        if (McmBridge.Current is { } mcm)
        {
            if (mcm.HasSettings())
            {
                _mcm = mcm;
                return;
            }

            NmsprLog.Warn("MCM is loaded but returned no settings for this mod. Using " + ModInfo.ConfigurationFileName + " instead.");
        }

        _xml = LoadFromFile();
    }

    private static ModConfiguration LoadFromFile()
    {
        string path = Path.Combine(ModInfo.ModuleRoot, ModInfo.ConfigurationFileName);
        ModConfiguration configuration = new();

        if (!File.Exists(path))
        {
            NmsprLog.Warn(ModInfo.ConfigurationFileName + " was missing. Created it with the default settings.");
            TryWrite(path, configuration);
            return configuration;
        }

        try
        {
            configuration = Read(path);
            if (!HasEverySetting(path, configuration))
            {
                NmsprLog.Warn(ModInfo.ConfigurationFileName + " had missing settings. Added them with their default values.");
                TryWrite(path, configuration);
            }
        }
        catch (Exception ex) when (ex is InvalidOperationException or XmlException)
        {
            NmsprLog.Warn(ModInfo.ConfigurationFileName + " was broken and was replaced with the default settings. Reason: " + (ex.InnerException?.Message ?? ex.Message));
            configuration = new ModConfiguration();
            TryWrite(path, configuration);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            NmsprLog.Warn(ModInfo.ConfigurationFileName + " could not be opened. Using the default settings. Reason: " + ex.Message);
            configuration = new ModConfiguration();
        }

        // Out-of-range values are corrected in memory only; the file keeps what the player typed.
        configuration.Clamp();
        return configuration;
    }

    private static ModConfiguration Read(string path)
    {
        using FileStream stream = File.OpenRead(path);
        return Serializer.Deserialize(stream) as ModConfiguration ?? new ModConfiguration();
    }

    private static void TryWrite(string path, ModConfiguration configuration)
    {
        try
        {
            XmlWriterSettings writerSettings = new() { Indent = true, Encoding = Encoding.UTF8 };
            using XmlWriter writer = XmlWriter.Create(path, writerSettings);
            Serializer.Serialize(writer, configuration, NoNamespaces());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            NmsprLog.Warn(ModInfo.ConfigurationFileName + " could not be written. The settings are kept in memory for this session. Reason: " + ex.Message);
        }
    }

    private static bool HasEverySetting(string path, ModConfiguration configuration)
    {
        XDocument complete = new();
        using (XmlWriter writer = complete.CreateWriter())
        {
            Serializer.Serialize(writer, configuration, NoNamespaces());
        }

        XElement? fileRoot = XDocument.Load(path).Root;
        return fileRoot != null && complete.Root != null && ContainsEveryElement(fileRoot, complete.Root);
    }

    private static bool ContainsEveryElement(XElement actual, XElement expected)
    {
        foreach (XElement expectedChild in expected.Elements())
        {
            XElement? actualChild = actual.Element(expectedChild.Name);
            if (actualChild == null || !ContainsEveryElement(actualChild, expectedChild)) return false;
        }

        return true;
    }

    private static XmlSerializerNamespaces NoNamespaces()
    {
        XmlSerializerNamespaces namespaces = new();
        namespaces.Add(string.Empty, string.Empty);
        return namespaces;
    }
}

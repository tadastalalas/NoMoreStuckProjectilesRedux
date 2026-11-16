using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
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
    private const string McmAssemblyName = "MCMv5";

    private static ModConfiguration _xml = new();
    private static XmlSerializer? _serializer;
    private static bool _useMcm;

    internal static bool OnlyMainHero => _useMcm ? McmOnlyMainHero() : _xml.General.OnlyMainHero;

    internal static bool AffectShields => _useMcm ? McmAffectShields() : _xml.General.AffectShields;

    internal static bool FatalHitsAlwaysStick => _useMcm ? McmFatalHitsAlwaysStick() : _xml.General.FatalHitsAlwaysStick;

    internal static int ArrowLimit => _useMcm ? McmArrowLimit() : _xml.CharacterLimits.ArrowLimit;

    internal static int BoltLimit => _useMcm ? McmBoltLimit() : _xml.CharacterLimits.BoltLimit;

    internal static int ThrowingAxeLimit => _useMcm ? McmThrowingAxeLimit() : _xml.CharacterLimits.ThrowingAxeLimit;

    internal static int ThrowingKnifeLimit => _useMcm ? McmThrowingKnifeLimit() : _xml.CharacterLimits.ThrowingKnifeLimit;

    internal static int JavelinLimit => _useMcm ? McmJavelinLimit() : _xml.CharacterLimits.JavelinLimit;

    internal static int ShieldArrowLimit => _useMcm ? McmShieldArrowLimit() : _xml.ShieldLimits.ShieldArrowLimit;

    internal static int ShieldBoltLimit => _useMcm ? McmShieldBoltLimit() : _xml.ShieldLimits.ShieldBoltLimit;

    internal static int ShieldThrowingAxeLimit => _useMcm ? McmShieldThrowingAxeLimit() : _xml.ShieldLimits.ShieldThrowingAxeLimit;

    internal static int ShieldThrowingKnifeLimit => _useMcm ? McmShieldThrowingKnifeLimit() : _xml.ShieldLimits.ShieldThrowingKnifeLimit;

    internal static int ShieldJavelinLimit => _useMcm ? McmShieldJavelinLimit() : _xml.ShieldLimits.ShieldJavelinLimit;

    internal static bool LoggingEnabled => _useMcm ? McmLoggingEnabled() : _xml.TechnicalSettings.LoggingEnabled;

    private static XmlSerializer Serializer => _serializer ??= new XmlSerializer(typeof(ModConfiguration));

    // Called on every game start (campaign and custom battle).
    internal static void Reload()
    {
        _useMcm = false;
        _xml = new ModConfiguration();

        if (IsMcmLoaded())
        {
            if (McmHasSettings())
            {
                _useMcm = true;
                return;
            }

            NmsprLog.Warn("MCM is loaded but returned no settings for this mod. Using " + ModInfo.ConfigurationFileName + " instead.");
        }

        _xml = LoadFromFile();
    }

    private static bool IsMcmLoaded()
    {
        Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
        for (int i = 0; i < assemblies.Length; i++)
        {
            if (assemblies[i].GetName().Name == McmAssemblyName) return true;
        }

        return false;
    }

    // Every method that touches MCMSettings must be NoInlining and may only be called when MCM is loaded.
    // Otherwise the game tries to load MCM's classes and crashes when MCM is not installed.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmHasSettings() => MCMSettings.Instance != null;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmOnlyMainHero() => MCMSettings.Instance?.OnlyMainHero ?? ModConfiguration.OnlyMainHeroDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmAffectShields() => MCMSettings.Instance?.AffectShields ?? ModConfiguration.AffectShieldsDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmFatalHitsAlwaysStick() => MCMSettings.Instance?.FatalHitsAlwaysStick ?? ModConfiguration.FatalHitsAlwaysStickDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmArrowLimit() => MCMSettings.Instance?.ArrowLimit ?? ModConfiguration.ArrowLimitDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmBoltLimit() => MCMSettings.Instance?.BoltLimit ?? ModConfiguration.BoltLimitDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmThrowingAxeLimit() => MCMSettings.Instance?.ThrowingAxeLimit ?? ModConfiguration.ThrowingAxeLimitDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmThrowingKnifeLimit() => MCMSettings.Instance?.ThrowingKnifeLimit ?? ModConfiguration.ThrowingKnifeLimitDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmJavelinLimit() => MCMSettings.Instance?.JavelinLimit ?? ModConfiguration.JavelinLimitDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmShieldArrowLimit() => MCMSettings.Instance?.ShieldArrowLimit ?? ModConfiguration.ShieldArrowLimitDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmShieldBoltLimit() => MCMSettings.Instance?.ShieldBoltLimit ?? ModConfiguration.ShieldBoltLimitDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmShieldThrowingAxeLimit() => MCMSettings.Instance?.ShieldThrowingAxeLimit ?? ModConfiguration.ShieldThrowingAxeLimitDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmShieldThrowingKnifeLimit() => MCMSettings.Instance?.ShieldThrowingKnifeLimit ?? ModConfiguration.ShieldThrowingKnifeLimitDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmShieldJavelinLimit() => MCMSettings.Instance?.ShieldJavelinLimit ?? ModConfiguration.ShieldJavelinLimitDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmLoggingEnabled() => MCMSettings.Instance?.LoggingEnabled ?? ModConfiguration.LoggingEnabledDefault;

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

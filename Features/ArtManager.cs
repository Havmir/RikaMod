
using System;

namespace RikaMod.Features;

public class ArtManager
{
    // 5 ~ Alternate Rika Build ~ Does not work as of 12/12/2026
    // 4 ~ defualt artwork + icons & an extra icon to show how the Rika card works
    // 3 ~ defualt artwork + icons & the Rika Trait
    // 2 ~ Alpha based artwork | doesn't work as of 04/01/2026 due to me not adding all the custom alpha artwork for this ... yet
    // 1 ~ Alpha based artwork | No longer works after 01/08/2025 due to me swapping out a lot of new cards and refusing to spend the time to make new artwork for each.
    // 0 ~ default artwork
    private static int _artvalue = 3;
    // 5 ~ ProfileSettings._artEnum.BSide
    // 4 ~ ProfileSettings._artEnum.AllActions
    // 3 ~ ProfileSettings._artEnum.Default
    // 2 ~ ProfileSettings._artEnum.AlphaArt
    // 1 ~ ProfileSettings._artEnum.AlphaText
    // 0 ~ ProfileSettings._artEnum.NoIconsNoTraits
    
    
    // This controls the artTint for the default artmode
    // Use 71b9f3 for a sky color
    private static string _hexcodeDefault = "71b9f3";

    // I am mostly using this to control Console.WriteLine happening or not.
    // Set to true if you want things in the console--set to false if you do not.
    private static bool _isplaytester = true;

    // This controls the name of the Kite-ing / Temp Strafe Status
    // Your options are "temp strafe" or "kite-ing"
    private static string _kiteingDisplayName = "temp strafe";

    // This is mostly used to switch if I am logging any artifact procs or card draws or not. Probally should set this to false when you release this.
    // Set to true if you want things log and set to fasle if you do not.
    private static bool _privatelogALotOfThings = true;

    // This is for testing purposes. Should be set to false for final release.
    private static bool _rikasTraitOverride = false;

    // This was orginally added for my NeoEvadeBoosterJankFix to double check that everything was going smoothly and to see if any issues arised.
    private static bool _logSomeExtraChecks = false;
    
    public static int ArtNumber
    {
        get { return _artvalue; }
        set { _artvalue = value; }
    }
    
    public static string ModeDefaultArtTint
    {
        get { return _hexcodeDefault; }
        set { _hexcodeDefault = value; }
    }

    public static bool IsPlayTester
    {
        get { return ModEntry.Instance._settings.ProfileBased.Current.playTesterJsonProperty; }
        set { _isplaytester = value; }
    }
    
    public static string KiteingDisplayName
    {
        get { return _kiteingDisplayName; }
        set { _kiteingDisplayName = value; }
    }

    public static bool LogALotOfThings
    {
        get { return _privatelogALotOfThings; }
        set { _privatelogALotOfThings = ModEntry.Instance._settings.ProfileBased.Current.logALotOfThingsJsonProperty; }
    }
    
    public static bool RikasTraitOverride
    {
        get { return _rikasTraitOverride; }
        set { _rikasTraitOverride = value; }
    }

    public static bool ExtraCheckLog
    {
        get { return _logSomeExtraChecks; }
        set { _logSomeExtraChecks = value; }
    }
}
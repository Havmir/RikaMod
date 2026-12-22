using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Nickel;
using RikaMod.External;

namespace RikaMod;

class Settings
{
    [JsonProperty]
    public ProfileSettings Global = new();

    [JsonIgnore]
    public ProfileBasedValue<IModSettingsApi.ProfileMode, ProfileSettings> ProfileBased;

    public Settings()
    {
        ProfileBased = ProfileBasedValue.Create(
            () => ModEntry.Instance.Helper.ModData.GetModDataOrDefault(MG.inst.g?.state ?? DB.fakeState, "ActiveProfile", IModSettingsApi.ProfileMode.Slot),
            profile => ModEntry.Instance.Helper.ModData.SetModData(MG.inst.g?.state ?? DB.fakeState, "ActiveProfile", profile),
            profile => profile switch
            {
                IModSettingsApi.ProfileMode.Global => Global,
                IModSettingsApi.ProfileMode.Slot => ModEntry.Instance.Helper.ModData.ObtainModData<ProfileSettings>(MG.inst.g?.state ?? DB.fakeState, "ProfileSettings"),
                _ => throw new ArgumentOutOfRangeException(nameof(profile), profile, null)
            },
            (profile, data) =>
            {
                switch (profile)
                {
                    case IModSettingsApi.ProfileMode.Global:
                        Global = data;
                        break;
                    case IModSettingsApi.ProfileMode.Slot:
                        ModEntry.Instance.Helper.ModData.SetModData(MG.inst.g?.state ?? DB.fakeState, "ProfileSettings", data);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(profile), profile, null);
                }
            }
        );
    }
}

class ProfileSettings
{
    [JsonProperty]
    public bool NoCardSleeves;
    
    [JsonProperty]
    public int artModeJsonProperty;


    public _artEnum _artEnumSetting = _artEnum.Default;
    
    [JsonConverter(typeof(StringEnumConverter))]
    public enum _artEnum
    {
        Default,
        NoIconsNoTrait,
        AlphaText,
        AlphaArt,
        AllActions,
        BSide
    }
    
    
    [JsonProperty]
    public bool playTesterJsonProperty;
    
    [JsonProperty]
    public bool logALotOfThingsJsonProperty;
}
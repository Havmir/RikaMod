
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using Microsoft.Extensions.Logging;
using Nanoray.PluginManager;
using Nanoray.Shrike;
using Nanoray.Shrike.Harmony;
using Nickel;
using RikaMod.Features;

namespace RikaMod.Artifacts;

//Special thanks to rft50, Shockah & Fayti1703 for helping me make this work ~ Havmir 26/06/2026

[HarmonyPatch]
public class CardSleeves : Artifact, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Artifacts.RegisterArtifact(new ArtifactConfiguration
        {
            ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new ArtifactMeta
            {
                pools = [ArtifactPool.Boss],
                owner = ModEntry.Instance.RikaDeck.Deck
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "MoralBoost", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "MoralBoost", "desc"]).Localize,
            Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Artifact/QueerSleeves.png")).Sprite
        });
        ModEntry.Instance.Harmony.Patch(
            original: AccessTools.DeclaredMethod(typeof(Card), nameof(Card.Render)),
            transpiler: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(MethodForCardSleeves))
        );
    }
    
    [HarmonyTranspiler]
    [HarmonyPatch(typeof(Card), nameof(Card.Render))]
    
    public static IEnumerable<CodeInstruction> MethodForCardSleeves(IEnumerable<CodeInstruction> instructions, ILGenerator il, MethodBase originalMethod)
    {
        try
        {
            return new SequenceBlockMatcher<CodeInstruction>(instructions)
                .Find(
                    ILMatches.Ldarg(7))
                .Find(
                    ILMatches.Instruction(OpCodes.Ldsfld,
                        AccessTools.DeclaredField(typeof(Colors), nameof(Colors.textMain))))
                .Insert(
                    SequenceMatcherPastBoundsDirection.After,
                    SequenceMatcherInsertionResultingBounds.IncludingInsertion,
                    new CodeInstruction(OpCodes.Ldarg_1),
                    new CodeInstruction(OpCodes.Call,
                        AccessTools.DeclaredMethod(MethodBase.GetCurrentMethod()!.DeclaringType!,
                            nameof(ColorPickingMethod)))
                ).AllElements();
        }
        catch (Exception e)
        {
            Console.WriteLine("[RikaMod: MoralBoost.cs] The MethodForCardSleeves transpiler failed, see next line(s) for more details:");
            Console.WriteLine($"{e}");
            throw;
        }
    }
    
    private static bool didThePlayerPickUpThisArtifact = false;
    private string customColor = "FF0000";
    
    private int hexInt = 161;
    private static int red = 0;
    private static int green = 105;
    private static int blue = 255;
    private static string hexString = "00";
    private static int lowerboundhex = 0;
    private static int upperboundhex = 255;

    private static Color rainbowColor = new Color("81b5ff");
    
    private static Color ColorPickingMethod(Color orgianlColor, G g)
    {
        if (g.state.EnumerateAllArtifacts().Any(a => a is CardSleeves CardSleevesVariable) && ModEntry.Instance._settings.ProfileBased.Current.NoCardSleeves == false)
        {
            didThePlayerPickUpThisArtifact = true;
            var hexInt = $"{red:X2}{green:X2}{blue:X2}";
            if (red == upperboundhex && green < upperboundhex && blue == lowerboundhex)
            {
                green++;
            }
            else if (red <= upperboundhex && green == upperboundhex && blue == lowerboundhex && red != lowerboundhex)
            {
                red--;
            }
            else if (red == lowerboundhex && green == upperboundhex && blue >= lowerboundhex && blue != upperboundhex)
            {
                blue++;
            }
            else if (red == lowerboundhex && green <= upperboundhex && blue == upperboundhex && green != lowerboundhex)
            {
                green--;
            }
            else if (red >= lowerboundhex && green == lowerboundhex && blue == upperboundhex && red != upperboundhex)
            {
                red++;
            }
            else if (red == upperboundhex && green == lowerboundhex && blue > lowerboundhex)
            {
                blue--;
            }

            rainbowColor = new Color($"{hexInt}");
            return rainbowColor;
        }
        else
        {
            return orgianlColor;
        }
    }
    
    private static bool _isplaytester = ArtManager.IsPlayTester;
    private static bool _logALotOfThings = ArtManager.LogALotOfThings;
    
    public override void OnReceiveArtifact(State state)
    {

    }

    private int _shuffledAmount;
    
    public override void OnPlayerDeckShuffle(State state, Combat combat)
    {
        if (_shuffledAmount < 4)
        {
            _shuffledAmount++;
            Combat combat1 = combat;
            ADrawCard a = new ADrawCard();
            a.count = 2;
            combat1.QueueImmediate(a);
            Pulse();
        }
        
        if (_isplaytester)
        {
            Console.WriteLine("[RikaMod] Card Sleeves proc");
        }
        if (_logALotOfThings)
        {
            ModEntry.Instance.Logger.LogDebug($"[RikaMod: CardSleeves.cs] Card Sleeves Proc | Turn: {combat.turn} | _shuffledAmount: {_shuffledAmount}");
        }
    }
    
    public override void OnTurnStart(State state, Combat combat)
    {
        _shuffledAmount = 0;
        
        if (_isplaytester)
        {
            Console.WriteLine("[RikaMod] CardSleeves set _shuffledAmount to 0");
        }
        if (_logALotOfThings)
        {
            ModEntry.Instance.Logger.LogDebug($"[RikaMod: CardSleeves.cs] CardSleeves set _shuffledAmount to 0 | Turn: {combat.turn} | _shuffledAmount: {_shuffledAmount}");
        }
    }
    
    public override int? GetDisplayNumber(State s)
    {
        return _shuffledAmount <= 0 || _shuffledAmount >= 3 ? new int?() : _shuffledAmount;
    }
    
    public override void OnCombatEnd(State state) => _shuffledAmount = 0;
    
    // Naming Guide/Descriptions
    //
    // ColorPickingMethod ~ This should be the method that handles calculating and giving an output for what the outline should be, whether or not I have the artifact.
    // ColorPickingMethodsString ~ This string is what contains the HexCode for what the outline should be
    // orgianlColor ~ used to use the orginal color of textMain in case we need to pretend the method doesn't exist
}


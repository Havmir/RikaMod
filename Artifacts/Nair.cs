using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Microsoft.Extensions.Logging;
using Nanoray.PluginManager;
using Nickel;
using RikaMod.Cards.NeoCards;
using RikaMod.Features;

namespace RikaMod.Artifacts;

public class Nair : Artifact, IRegisterable
{
    //Special thanks to rft50 for helping me make this artifact work :D
    
    public static int ArtifactCount;
    
    private static bool _isplaytester = ArtManager.IsPlayTester;
    private static bool _logALotOfThings = ArtManager.LogALotOfThings;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        
        helper.Content.Artifacts.RegisterArtifact(new ArtifactConfiguration
        {
            ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new ArtifactMeta
            {
                pools = [ArtifactPool.Common],
                owner = ModEntry.Instance.RikaDeck.Deck
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "Nair", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "Nair", "desc"]).Localize,
            Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Artifact/Nair.png")).Sprite
        });
        ModEntry.Instance.Harmony.Patch(
            original: AccessTools.DeclaredMethod(typeof(AMove), nameof(AMove.Begin)),
            prefix: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(RikaNairAMovePrefix)),
            postfix: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(RikaNairAMovePostfix))
        );
    }
    
    public override int? GetDisplayNumber(State s) => ArtifactCount;

    private static int worldPositionPrefix;
    private static int worldPositionPostfix;
    
    
    
    public static void RikaNairAMovePrefix(State s, Combat c)
    {
        if (s.EnumerateAllArtifacts().OfType<Nair>().FirstOrDefault((Nair?) null) is not {} artifact) return;
        worldPositionPrefix = s.ship.x;
    }
    public static void RikaNairAMovePostfix(State s, Combat c)
    {
        if (s.EnumerateAllArtifacts().OfType<Nair>().FirstOrDefault((Nair?) null) is not {} artifact) return;
        worldPositionPostfix = s.ship.x;

        if(worldPositionPostfix - worldPositionPrefix != 0)
        {
            ArtifactCount++;
        }
        else
        {
            return;
        }
        
        if (ArtifactCount < 5)
        {
            return;
        }
        c.QueueImmediate( new AAttack
        {
            fast = true,
            damage = 2
        });
        ArtifactCount = 0;
    }
    

    
   

}

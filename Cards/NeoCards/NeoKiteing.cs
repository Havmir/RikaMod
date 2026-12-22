using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Extensions.Logging;
using Nanoray.PluginManager;
using Nickel;
using RikaMod.Actions;
using RikaMod.Features;

namespace RikaMod.Cards.NeoCards;

public class NeoKiteing: Card, IRegisterable, IHasCustomCardTraits
{
    private static string _kiteingStatusName = ArtManager.KiteingDisplayName;
    
    public static Spr TempPlaceHolderArt;
    public static Spr KiteingCardBackgroundSprite;
    
    private static string _cardName = "Kiteing";
    // Make sure to update rarirty
    private int _cardcostNone = 2;
    private int _cardcostA = 1;
    private int _cardcostB = 2;
    private string _actionOneNone = _kiteingStatusName;
    private string _actionOneA = _kiteingStatusName;
    private string _actionOneB = _kiteingStatusName;
    private int _actionOneAmountNone = 1;
    private int _actionOneAmountA = 1;
    private int _actionOneAmountB = 2;
    private string _descriptionNone = "_descriptionNone = null";
    private string _descriptionA = "_descriptionA = null";
    private string _descriptionB = "_descriptionB = null";
    private bool _haveRikasTraitNone = true;
    private bool _haveRikasTraitA = true;
    private bool _haveRikasTraitB = true;
    private bool _hasRetainNone = true;
    private bool _hasRetainA = true;
    private bool _hasRetainB = true;
    private bool _hasRecycleNone = true;
    private bool _hasRecycleA = true;
    private bool _hasRecycleB = true;
    //private Spr? _artNone => KiteingCardBackgroundSprite; // This leads to a crash if left uncommented for some odd reason. You'll just have to manually put in the art ~ Havmir 1/1/2026
    //private Spr? _artA =>  KiteingCardBackgroundSprite; // Maybe becuase I didn't have => ~ Havmir 15/12/2026
    //private Spr? _artB =>  KiteingCardBackgroundSprite; 
    public static Spr _artAlphaNone;
    public static Spr _artAlphaA;
    public static Spr _artAlphaB;
    
    private ProfileSettings._artEnum _artmode = ModEntry.Instance._settings.ProfileBased.Current._artEnumSetting;
    private string _artTintDefault = ArtManager.ModeDefaultArtTint;
    private bool _rikasTraitOverride = ArtManager.RikasTraitOverride;
    
    public static void
        Register(IPluginPackage<IModManifest> package,
            IModHelper helper)
    {
        // KiteingCardBackgroundSprite = ModEntry.RegisterSprite(package, "assets/Card/KiteingCardBackground.png").Sprite;
        _artAlphaNone = ModEntry.RegisterSprite(package, "assets/NeoAlpha/NeoKiting.png").Sprite;
        _artAlphaB = ModEntry.RegisterSprite(package, "assets/NeoAlpha/NeoKitingB.png").Sprite;
        _artAlphaA = _artAlphaNone;
        
        helper.Content.Cards.RegisterCard(new CardConfiguration
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new CardMeta
            {
                deck = ModEntry.Instance.RikaDeck
                    .Deck,
                rarity = Rarity.uncommon,
                dontOffer = false,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", $"{_cardName}", "name"])
                .Localize,
        });
    }
    
    public override List<CardAction> GetActions(State s, Combat c)
    {
        _artmode = ModEntry.Instance._settings.ProfileBased.Current._artEnumSetting;
        
        if (_artmode == ProfileSettings._artEnum.NoIconsNoTrait || _artmode == ProfileSettings._artEnum.AlphaText || _artmode == ProfileSettings._artEnum.AlphaArt)
        {
            return upgrade switch
            {
                Upgrade.None =>
                [
                    new ToolTipCompitent
                    {
                        _stringString = _actionOneNone,
                        _stringInt = $"{_actionOneAmountNone}"
                    }
                ],
                Upgrade.A =>
                [
                    new ToolTipCompitent
                    {
                        _stringString = $"{_actionOneA}",
                        _stringInt = $"{_actionOneAmountA}"
                    }
                ],
                Upgrade.B =>
                [
                    new ToolTipCompitent
                    {
                        _stringString = $"{_actionOneB}",
                        _stringInt = $"{_actionOneAmountB}"
                    }
                ],
                _ => throw new ArgumentOutOfRangeException()
            };
        }
        else if (_artmode == ProfileSettings._artEnum.Default)
        {
            return upgrade switch
            {
                Upgrade.None =>
                [
                    new FalseIconAStatus
                    {
                        _status = _actionOneNone,
                        _statusAmount = _actionOneAmountNone,
                        _isVanilla = false
                    }
                ],
                Upgrade.A =>
                [
                    new FalseIconAStatus
                    {
                        _status = _actionOneA,
                        _statusAmount = _actionOneAmountA,
                        _isVanilla = false
                    }
                ],
                Upgrade.B =>
                [
                    new FalseIconAStatus
                    {
                        _status = _actionOneB,
                        _statusAmount = _actionOneAmountB,
                        _isVanilla = false
                    }
                ],
                _ => throw new ArgumentOutOfRangeException()
            };
        }
        else if (_artmode == ProfileSettings._artEnum.AllActions)
        {
            return upgrade switch
            {
                Upgrade.None =>
                [
                    new FalseIconRikaCard
                    {
                        cardCost = _cardcostNone
                    },
                    new FalseIconAStatus
                    {
                        _status = _actionOneNone,
                        _statusAmount = _actionOneAmountNone
                    }
                ],
                Upgrade.A =>
                [
                    new FalseIconRikaCard
                    {
                        cardCost = _cardcostA
                    },
                    new FalseIconAStatus
                    {
                        _status = _actionOneA,
                        _statusAmount = _actionOneAmountA
                    }
                ],
                Upgrade.B =>
                [
                    new FalseIconRikaCard
                    {
                        cardCost = _cardcostB
                    },
                    new FalseIconAStatus
                    {
                        _status = _actionOneB,
                        _statusAmount = _actionOneAmountB
                    }
                ],
                _ => throw new ArgumentOutOfRangeException()
            };
        }
        else if (_artmode == ProfileSettings._artEnum.BSide)
        {
            return upgrade switch
            {
                Upgrade.None =>
                [
                    new AMove
                    {
                        dir = -3,
                        targetPlayer = true
                    },
                    new AAttack
                    {
                        damage = GetDmg(s, 1)
                    }
                ],
                Upgrade.A =>
                [
                    new AMove
                    {
                        dir = -3,
                        targetPlayer = true
                    },
                    new AAttack
                    {
                        damage = GetDmg(s, 1)
                    }
                ],
                Upgrade.B =>
                [
                    new AMove
                    {
                    dir = -3,
                    targetPlayer = true
                    },
                    new AAttack
                    {
                        damage = GetDmg(s, 2)
                    }
                ],
                _ => throw new ArgumentOutOfRangeException()
            };
        }
        else
        {
            Console.WriteLine($"[RikaMod: Neo{_cardName}.cs] Please tell Havmir that this card is buggy when ArtMode = {_artmode}.");
        }
        return default!;
    }
    

    
    public override void OnDraw(State s, Combat c)
    {
        _artmode = ModEntry.Instance._settings.ProfileBased.Current._artEnumSetting;
        
        if (s.ship.Get(ModEntry.Instance.Rikamissing.Status) == 0)
        {
            if (upgrade == Upgrade.None)
            {
                c.Queue(new RikaEnergyCost
                {
                    cardCost = _cardcostNone
                });
                c.Queue(new AStatus
                {
                    status = RikaFlightDrawAndKiteingManager.RikaKiteing.Status,
                    statusAmount = _actionOneAmountNone,
                    targetPlayer = true
                });
            }

            if (upgrade == Upgrade.A)
            {
                c.Queue(new RikaEnergyCost
                {
                    cardCost = _cardcostA
                });
                c.Queue(new AStatus
                {
                    status = RikaFlightDrawAndKiteingManager.RikaKiteing.Status,
                    statusAmount = _actionOneAmountA,
                    targetPlayer = true
                });
            }

            if (upgrade == Upgrade.B)
            {
                c.Queue(new RikaEnergyCost
                {
                    cardCost = _cardcostB
                });
                c.Queue(new AStatus
                {
                    status = RikaFlightDrawAndKiteingManager.RikaKiteing.Status,
                    statusAmount = _actionOneAmountB,
                    targetPlayer = true
                });
            }
        }
        if (ModEntry.Instance._settings.ProfileBased.Current.playTesterJsonProperty)
        {
            Console.WriteLine($"[RikaMod] Neo{_cardName} drawn | Upgrade: {upgrade} | Rikamissing.Status = {s.ship.Get(ModEntry.Instance.Rikamissing.Status)}");
        }
        if (ModEntry.Instance._settings.ProfileBased.Current.logALotOfThingsJsonProperty)
        {
            ModEntry.Instance.Logger.LogDebug($"[RikaMod: Neo{_cardName}.cs] {_cardName} drawn | Upgrade: {upgrade} | Rikamissing.Status = {s.ship.Get(ModEntry.Instance.Rikamissing.Status)} | Turn: {c.turn}");
        }
    }
    
    public override CardData GetData(State state)
    {
        _artmode = ModEntry.Instance._settings.ProfileBased.Current._artEnumSetting;
        
        _descriptionNone =
            $"On draw, <c=downside>-{_cardcostNone} energy</c>, but gain {_actionOneAmountNone}      <c=status>{_kiteingStatusName}</c>.";
        _descriptionA =
            $"On draw, <c=downside>-{_cardcostA} energy</c>, but gain {_actionOneAmountA}      <c=status>{_kiteingStatusName}</c>.";
        _descriptionB =
            $"On draw, <c=downside>-{_cardcostB} energy</c>, but gain {_actionOneAmountB}      <c=status>{_kiteingStatusName}</c>.";
        if (_artmode == ProfileSettings._artEnum.NoIconsNoTrait)
        {
            if (upgrade == Upgrade.None)
            {
                return new CardData
                {
                    cost = _cardcostNone,
                    description = _descriptionNone,
                    artTint = _artTintDefault,
                    art = KiteingCardBackgroundSprite,
                    retain = _hasRetainNone,
                    recycle = _hasRecycleNone
                };
            }
            if (upgrade == Upgrade.A)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    description = _descriptionA,
                    artTint = _artTintDefault,
                    art = KiteingCardBackgroundSprite,
                    retain = _hasRetainA,
                    recycle = _hasRecycleA
                };
            }
            if (upgrade == Upgrade.B)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    description = _descriptionB,
                    artTint = _artTintDefault,
                    art = KiteingCardBackgroundSprite,
                    retain = _hasRetainB,
                    recycle = _hasRecycleB
                };
            }
        }
        else if (_artmode == ProfileSettings._artEnum.AlphaText)
        {
            if (upgrade == Upgrade.None)
            {
                return new CardData
                {
                    cost = _cardcostNone,
                    description = _descriptionNone,
                    artTint = "ffffff",
                    art = _artAlphaNone,
                    retain = _hasRetainNone,
                    recycle = _hasRecycleNone
                };
            }
            if (upgrade == Upgrade.A)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    description = _descriptionA,
                    artTint = "ffffff",
                    art = _artAlphaA,
                    retain = _hasRetainA,
                    recycle = _hasRecycleA
                };
            }
            if (upgrade == Upgrade.B)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    description = _descriptionB,
                    artTint = "ffffff",
                    art = _artAlphaB,
                    retain = _hasRetainB,
                    recycle = _hasRecycleB
                };
            }
        }
        else if (_artmode == ProfileSettings._artEnum.AlphaArt)
        {
            if (upgrade == Upgrade.None)
            {
                return new CardData
                {
                    cost = _cardcostNone,
                    artTint = "ffffff",
                    art = _artAlphaNone,
                    retain = _hasRetainNone,
                    recycle = _hasRecycleNone
                };
            }
            if (upgrade == Upgrade.A)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    artTint = "ffffff",
                    art = _artAlphaA,
                    retain = _hasRetainA,
                    recycle = _hasRecycleA
                };
            }
            if (upgrade == Upgrade.B)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    artTint = "ffffff",
                    art = _artAlphaB,
                    retain = _hasRetainB,
                    recycle = _hasRecycleB
                };
            }
        }
        else if (_artmode == ProfileSettings._artEnum.Default)
        {
            if (upgrade == Upgrade.None)
            {
                return new CardData
                {
                    cost = _cardcostNone,
                    artTint = _artTintDefault,
                    art = KiteingCardBackgroundSprite,
                    retain = _hasRetainNone,
                    recycle = _hasRecycleNone
                };
            }
            if (upgrade == Upgrade.A)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    artTint = _artTintDefault,
                    art = KiteingCardBackgroundSprite,
                    retain = _hasRetainA,
                    recycle = _hasRecycleA
                };
            }
            if (upgrade == Upgrade.B)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    artTint = _artTintDefault,
                    art = KiteingCardBackgroundSprite,
                    retain = _hasRetainB,
                    recycle = _hasRecycleB
                };
            }
        }
        else if (_artmode == ProfileSettings._artEnum.AllActions)
        {
            if (upgrade == Upgrade.None)
            {
                return new CardData
                {
                    cost = _cardcostNone,
                    artTint = _artTintDefault,
                    art = KiteingCardBackgroundSprite,
                    retain = _hasRetainNone,
                    recycle = _hasRecycleNone
                };
            }
            if (upgrade == Upgrade.A)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    artTint = _artTintDefault,
                    art = KiteingCardBackgroundSprite,
                    retain = _hasRetainA,
                    recycle = _hasRecycleA
                };
            }
            if (upgrade == Upgrade.B)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    artTint = _artTintDefault,
                    art = KiteingCardBackgroundSprite,
                    retain = _hasRetainB,
                    recycle = _hasRecycleB
                };
            }
        }
        else if (_artmode == ProfileSettings._artEnum.BSide)
        {
            if (upgrade == Upgrade.None)
            {
                return new CardData
                {
                    cost = 1,
                    artTint = _artTintDefault,
                    art = KiteingCardBackgroundSprite,
                    recycle = true
                };
            }
            if (upgrade == Upgrade.A)
            {
                return new CardData
                {
                    cost = 0,
                    artTint = _artTintDefault,
                    art = KiteingCardBackgroundSprite,
                    recycle = true
                };
            }
            if (upgrade == Upgrade.B)
            {
                return new CardData
                {
                    cost = 2,
                    artTint = _artTintDefault,
                    art = KiteingCardBackgroundSprite,
                    recycle = true,
                    flippable = true
                };
            }
        }
        else
        {
            if (upgrade == Upgrade.None)
            {
                return new CardData
                {
                    cost = _cardcostNone,
                    description = _descriptionNone,
                    artTint = _artTintDefault,
                    art = KiteingCardBackgroundSprite,
                    retain = _hasRetainNone,
                    recycle = _hasRecycleNone
                };
            }
            if (upgrade == Upgrade.A)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    description = _descriptionA,
                    artTint = _artTintDefault,
                    art = KiteingCardBackgroundSprite,
                    retain = _hasRetainA,
                    recycle = _hasRecycleA
                };
            }
            if (upgrade == Upgrade.B)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    description = _descriptionB,
                    artTint = _artTintDefault,
                    art = KiteingCardBackgroundSprite,
                    retain = _hasRetainB,
                    recycle = _hasRecycleB
                };
            }
        }
        return default;
    }
    

    public IReadOnlySet<ICardTraitEntry> GetInnateTraits(State state)
    {
        if (_artmode == ProfileSettings._artEnum.Default || _rikasTraitOverride)
        {
            if (upgrade == Upgrade.None && _haveRikasTraitNone || upgrade == Upgrade.A && _haveRikasTraitA || upgrade == Upgrade.B && _haveRikasTraitB)
            {
                return new HashSet<ICardTraitEntry> { ModEntry.Instance.RikasTrait };
            }
        }
        return new HashSet<ICardTraitEntry>();
    }
};
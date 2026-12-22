using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Extensions.Logging;
using Nanoray.PluginManager;
using Nickel;
using RikaMod.Actions;
using RikaMod.Features;

namespace RikaMod.Cards.NeoCards;

public class NeoFeint: Card, IRegisterable, IHasCustomCardTraits
{
    public static Spr TempPlaceHolderArt;
    
    private static string _cardName = "Feint";
    // Make sure to update rarirty
    private int _cardcostNone = 1;
    private int _cardcostA = 1;
    private int _cardcostB = 2;
    private string _actionOneNone = "feintStatusName";
    private string _actionOneA = "feintStatusName";
    private string _actionOneB = "feintStatusName";
    private int _actionOneAmountNone = 2;
    private int _actionOneAmountA = 3;
    private int _actionOneAmountB = 4;
    private string _descriptionNone = "_descriptionNone = null";
    private string _descriptionA = "_descriptionA = null";
    private string _descriptionB = "_descriptionB = null";
    private bool _haveRikasTraitNone = true;
    private bool _haveRikasTraitA = true;
    private bool _haveRikasTraitB = true;
    private bool _isUnplayableNone = false;
    private bool _isUnplayableA = false;
    private bool _isUnplayableB = false;
    private bool _hasRetainNone = false;
    private bool _hasRetainA = false;
    private bool _hasRetainB = true;
    private bool _hasRecycleNone = false;
    private bool _hasRecycleA = false;
    private bool _hasRecycleB = true;
    private Spr? _artNone = StableSpr.cards_Dodge;
    private Spr? _artA =  StableSpr.cards_Dodge;
    private Spr? _artB =  StableSpr.cards_Dodge;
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
        _artAlphaNone = ModEntry.RegisterSprite(package, "assets/NeoAlpha/NeoFeint.png").Sprite;
        _artAlphaA = ModEntry.RegisterSprite(package, "assets/NeoAlpha/NeoFeintA.png").Sprite;
        _artAlphaB = ModEntry.RegisterSprite(package, "assets/NeoAlpha/NeoFeintB.png").Sprite;
        
        helper.Content.Cards.RegisterCard(new CardConfiguration
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new CardMeta
            {
                deck = ModEntry.Instance.RikaDeck
                    .Deck,
                rarity = Rarity.common,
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
                    new AStatus
                    {
                        status = Status.evade,
                        targetPlayer = true,
                        statusAmount = 1
                    },
                    new AStatus
                    {
                        status = RikaFlightDrawAndKiteingManager.RikaFeint.Status,
                        statusAmount = 1,
                        targetPlayer = true
                    }
                ],
                Upgrade.A =>
                [
                    new AStatus
                    {
                        status = Status.evade,
                        targetPlayer = true,
                        statusAmount = 1
                    },
                    new AStatus
                    {
                        status = RikaFlightDrawAndKiteingManager.RikaFeint.Status,
                        statusAmount = 1,
                        targetPlayer = true
                    }
                ],
                Upgrade.B =>
                [
                    new FalseIconAStatus
                    {
                        _status = "status.evade",
                        _statusAmount = 1
                    },
                    new FalseIconAStatus
                    {
                        _status = "feintStatusName",
                        _statusAmount = 2,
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
            if (_artmode != ProfileSettings._artEnum.BSide)
            {
                if (upgrade == Upgrade.None)
                {
                    c.Queue(new RikaEnergyCost
                    {
                        cardCost = _cardcostNone
                    });
                    c.Queue(new AStatus
                    {
                        status = RikaFlightDrawAndKiteingManager.RikaFeint.Status,
                        statusAmount = _actionOneAmountNone,
                        targetPlayer = true
                    });
                }
                if (upgrade == Upgrade.A)
                {
                    c.Queue(new AStatus
                    {
                        status = RikaFlightDrawAndKiteingManager.RikaFeint.Status,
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
                        status = RikaFlightDrawAndKiteingManager.RikaFeint.Status,
                        statusAmount = _actionOneAmountB,
                        targetPlayer = true
                    });
                } 
            }
            if (_artmode == ProfileSettings._artEnum.BSide && upgrade == Upgrade.B)
            {
                c.Queue(new RikaEnergyCost
                {
                    cardCost = 1
                });
                c.Queue(new AStatus
                {
                    status = Status.evade,
                    statusAmount = 1,
                    targetPlayer = true
                });
                c.Queue(new AStatus
                {
                    status = RikaFlightDrawAndKiteingManager.RikaFeint.Status,
                    statusAmount = 2,
                    targetPlayer = true
                });
            }
            
        }
        if (ModEntry.Instance._settings.ProfileBased.Current.playTesterJsonProperty)
        {
            Console.WriteLine($"[RikaMod] FlightDraw drawn | Upgrade: {upgrade} | Rikamissing.Status = {s.ship.Get(ModEntry.Instance.Rikamissing.Status)}");
        }
        if (ModEntry.Instance._settings.ProfileBased.Current.logALotOfThingsJsonProperty)
        {
            ModEntry.Instance.Logger.LogDebug($"[RikaMod: FlightDraw.cs] FlightDraw drawn | Upgrade: {upgrade} | Rikamissing.Status = {s.ship.Get(ModEntry.Instance.Rikamissing.Status)} | Turn: {c.turn}");
        }
    }
    

    
    public override CardData GetData(State state)
    {
        _artmode = ModEntry.Instance._settings.ProfileBased.Current._artEnumSetting;
        
        _descriptionNone =
            $"On draw, <c=downside>-{_cardcostNone} energy</c>, but gain {_actionOneAmountNone}      <c=status>feint</c>.";
        _descriptionA =
            $"On draw, <c=downside>-{_cardcostNone} energy</c>, but gain {_actionOneAmountA}     <c=status>feint</c>.";
        _descriptionB =
            $"On draw, <c=downside>-{_cardcostB} energy</c>, but gain {_actionOneAmountB}      <c=status>feint</c>.";
        if (_artmode == ProfileSettings._artEnum.NoIconsNoTrait)
        {
            if (upgrade == Upgrade.None)
            {
                return new CardData
                {
                    cost = _cardcostNone,
                    description = _descriptionNone,
                    artTint = _artTintDefault,
                    art = _artNone,
                    unplayable = _isUnplayableNone,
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
                    art = _artA,
                    unplayable = _isUnplayableA,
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
                    art = _artB,
                    unplayable = _isUnplayableB,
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
                    unplayable = _isUnplayableNone,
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
                    unplayable = _isUnplayableA,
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
                    unplayable = _isUnplayableB,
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
                    unplayable = _isUnplayableNone,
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
                    unplayable = _isUnplayableA,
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
                    unplayable = _isUnplayableB,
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
                    art = _artNone,
                    unplayable = _isUnplayableNone,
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
                    art = _artA,
                    unplayable = _isUnplayableA,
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
                    art = _artB,
                    unplayable = _isUnplayableB,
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
                    art = _artNone,
                    unplayable = _isUnplayableNone,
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
                    art = _artA,
                    unplayable = _isUnplayableA,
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
                    art = _artB,
                    unplayable = _isUnplayableB,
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
                    art = _artNone
                };
            }
            if (upgrade == Upgrade.A)
            {
                return new CardData
                {
                    cost = 0,
                    artTint = _artTintDefault,
                    art = _artA
                };
            }
            if (upgrade == Upgrade.B)
            {
                return new CardData
                {
                    cost = 1,
                    artTint = _artTintDefault,
                    art = _artB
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
                    art = _artNone,
                    unplayable = _isUnplayableNone,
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
                    art = _artA,
                    unplayable = _isUnplayableA,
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
                    art = _artB,
                    unplayable = _isUnplayableB,
                    retain = _hasRetainB,
                    recycle = _hasRecycleB
                };
            }
        }
        return default;
    }
    

    public IReadOnlySet<ICardTraitEntry> GetInnateTraits(State state)
    {
        if (_artmode == ProfileSettings._artEnum.Default || (_artmode == ProfileSettings._artEnum.BSide && upgrade == Upgrade.B) || _rikasTraitOverride)
        {
            if (upgrade == Upgrade.None && _haveRikasTraitNone || upgrade == Upgrade.A && _haveRikasTraitA || upgrade == Upgrade.B && _haveRikasTraitB)
            {
                return new HashSet<ICardTraitEntry> { ModEntry.Instance.RikasTrait };
            }
        }
        return new HashSet<ICardTraitEntry>();
    }
};
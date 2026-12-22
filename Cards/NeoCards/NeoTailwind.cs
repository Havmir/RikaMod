using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Extensions.Logging;
using Nanoray.PluginManager;
using Nickel;
using RikaMod.Actions;
using RikaMod.Features;

namespace RikaMod.Cards.NeoCards;

public class NeoTailwind : Card, IRegisterable, IHasCustomCardTraits
{
    public static Spr TempPlaceHolderArt;
        
    private static string _kiteingStatusName = ArtManager.KiteingDisplayName;
    
    private static string _cardName = "Tailwind";
    private int _cardcostNone = 1;
    private int _cardcostA = 1;
    private int _cardcostB = 1;
    private string _actionOneNone = "action.drawCard";
    private string _actionOneA = "action.drawCard";
    private string _actionOneB = "status.drawNextTurn";
    private int _actionOneAmountNone = 3;
    private int _actionOneAmountA = 4;
    private int _actionOneAmountB = 4;
    private string _descriptionNone = "_descriptionNone = null";
    private string _descriptionA = "_descriptionA = null";
    private string _descriptionB = "_descriptionB = null";
    private bool _haveRikasTraitNone = true;
    private bool _haveRikasTraitA = true;
    private bool _haveRikasTraitB = true;
    private Spr? _artNone = StableSpr.cards_Ace;
    private Spr? _artA = StableSpr.cards_Ace;
    private Spr? _artB = StableSpr.cards_Ace;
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
        _artAlphaNone = ModEntry.RegisterSprite(package, "assets/Alpha/Card/Tailwind.png").Sprite;
        _artAlphaA = ModEntry.RegisterSprite(package, "assets/NeoAlpha/NeoTailwindA.png").Sprite;
        _artAlphaB = ModEntry.RegisterSprite(package, "assets/NeoAlpha/NeoTailwindB.png").Sprite;
        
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
                        _stringString = _actionOneA,
                        _stringInt = $"{_actionOneAmountA}"
                    }
                ],
                Upgrade.B =>
                [
                    new ToolTipCompitent
                    {
                        _stringString = _actionOneB,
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
                    new FalseIconADrawCard
                    {
                        _drawNumber = _actionOneAmountNone
                    }
                ],
                Upgrade.A =>
                [
                    new FalseIconADrawCard
                    {
                        _drawNumber = _actionOneAmountA
                    }
                ],
                Upgrade.B =>
                [
                    new FalseIconAStatus
                    {
                        _status = _actionOneB,
                        _statusAmount = _actionOneAmountB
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
                    new FalseIconADrawCard
                    {
                        _drawNumber = _actionOneAmountNone
                    }
                ],
                Upgrade.A =>
                [
                    new FalseIconRikaCard
                    {
                        cardCost = _cardcostA
                    },
                    new FalseIconADrawCard
                    {
                        _drawNumber = _actionOneAmountA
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
                    new FalseIconAStatus
                    {
                        _status = "status.evade",
                        _statusAmount = 1,
                    },
                    new FalseIconADrawCard
                    {
                        _drawNumber = 2
                    },
                    new FalseIconAStatus
                    {
                        _status = "status.drawNextTurn",
                        _statusAmount = 1,
                    }
                ],
                Upgrade.A =>
                [
                    new FalseIconAStatus
                    {
                        _status = "status.evade",
                        _statusAmount = 1,
                    },
                    new FalseIconADrawCard
                    {
                        _drawNumber = 2
                    },
                    new FalseIconAStatus
                    {
                        _status = "status.drawNextTurn",
                        _statusAmount = 2,
                    }
                ],
                Upgrade.B =>
                [
                    new FalseIconAStatus
                    {
                        _status = "status.evade",
                        _statusAmount = 2,
                    },
                    new FalseIconADrawCard
                    {
                        _drawNumber = 1
                    },
                    new FalseIconAStatus
                    {
                        _status = "status.drawNextTurn",
                        _statusAmount = 3,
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
                    c.Queue(new ADrawCard
                    {
                        count = _actionOneAmountNone
                    });
                }
                if (upgrade == Upgrade.A)
                {
                    c.Queue(new RikaEnergyCost
                    {
                        cardCost = _cardcostA
                    });
                    c.Queue(new ADrawCard
                    {
                        count = _actionOneAmountA
                    });
                }
                if (upgrade == Upgrade.B)
                {
                    c.Queue(new RikaEnergyCost
                    {
                        cardCost = _cardcostB
                    });
                    c.Queue(new AStatus()
                    {
                        status = Status.drawNextTurn,
                        statusAmount = _actionOneAmountB,
                        targetPlayer = true
                    });
                }
            }
            if (_artmode == ProfileSettings._artEnum.BSide)
            {
                if (upgrade == Upgrade.None)
                {
                    c.Queue(new RikaEnergyCost
                    {
                        cardCost = 2
                    });
                    c.Queue(new AStatus
                    {
                        status = Status.evade,
                        targetPlayer = true,
                        statusAmount = 1
                    });
                    c.Queue(new ADrawCard
                    {
                        count = 2
                    });
                    c.Queue(new AStatus
                    {
                        status = Status.drawNextTurn,
                        targetPlayer = true,
                        statusAmount = 1
                    });
                }
                if (upgrade == Upgrade.A)
                {
                    c.Queue(new RikaEnergyCost
                    {
                        cardCost = 2
                    });
                    c.Queue(new AStatus
                    {
                        status = Status.evade,
                        targetPlayer = true,
                        statusAmount = 1
                    });
                    c.Queue(new ADrawCard
                    {
                        count = 2
                    });
                    c.Queue(new AStatus
                    {
                        status = Status.drawNextTurn,
                        targetPlayer = true,
                        statusAmount = 2
                    });
                }
                if (upgrade == Upgrade.B)
                {
                    c.Queue(new RikaEnergyCost
                    {
                        cardCost = 2
                    });
                    c.Queue(new AStatus
                    {
                        status = Status.evade,
                        targetPlayer = true,
                        statusAmount = 2
                    });
                    c.Queue(new ADrawCard
                    {
                        count = 1
                    });
                    c.Queue(new AStatus
                    {
                        status = Status.drawNextTurn,
                        targetPlayer = true,
                        statusAmount = 3
                    });
                }
            }
            
        }
        if (ModEntry.Instance._settings.ProfileBased.Current.playTesterJsonProperty)
        {
            Console.WriteLine($"[RikaMod] Neo{_cardName} drawn | Upgrade: {upgrade} | Rikamissing.Status = {s.ship.Get(ModEntry.Instance.Rikamissing.Status)}");
        }
        if (ModEntry.Instance._settings.ProfileBased.Current.logALotOfThingsJsonProperty)
        {
            ModEntry.Instance.Logger.LogDebug($"[RikaMod: Neo{_cardName}.cs] Neo{_cardName} drawn | Upgrade: {upgrade} | Rikamissing.Status = {s.ship.Get(ModEntry.Instance.Rikamissing.Status)} | Turn: {c.turn}");
        }
    }
    

    
    public override CardData GetData(State state)
    {
        _artmode = ModEntry.Instance._settings.ProfileBased.Current._artEnumSetting;
        
        _descriptionNone =
            $"On draw, <c=downside>-1 energy</c> but draw {_actionOneAmountNone}.";
        _descriptionA =
            $"On draw, <c=downside>-1 energy</c> but draw {_actionOneAmountA}.";
        _descriptionB =
            $"On draw, <c=downside>-1 energy</c> but gain <c=status>{_actionOneAmountB} Draw Next Turn</c>.";
        if (_artmode == ProfileSettings._artEnum.NoIconsNoTrait)
        {
            if (upgrade == Upgrade.None)
            {
                return new CardData
                {
                    cost = _cardcostNone,
                    description = _descriptionNone,
                    artTint = _artTintDefault,
                    art = _artNone
                };
            }
            if (upgrade == Upgrade.A)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    description = _descriptionA,
                    artTint = _artTintDefault,
                    art = _artA
                };
            }
            if (upgrade == Upgrade.B)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    description = _descriptionB,
                    artTint = _artTintDefault,
                    art = _artB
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
                    art = _artAlphaNone
                };
            }
            if (upgrade == Upgrade.A)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    description = _descriptionA,
                    artTint = "ffffff",
                    art = _artAlphaA
                };
            }
            if (upgrade == Upgrade.B)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    description = _descriptionB,
                    artTint = "ffffff",
                    art = _artAlphaB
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
                    art = _artAlphaNone
                };
            }
            if (upgrade == Upgrade.A)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    artTint = "ffffff",
                    art = _artAlphaA
                };
            }
            if (upgrade == Upgrade.B)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    artTint = "ffffff",
                    art = _artAlphaB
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
                    art = _artNone
                };
            }
            if (upgrade == Upgrade.A)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    artTint = _artTintDefault,
                    art = _artA
                };
            }
            if (upgrade == Upgrade.B)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    artTint = _artTintDefault,
                    art = _artB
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
                    art = _artNone
                };
            }
            if (upgrade == Upgrade.A)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    artTint = _artTintDefault,
                    art = _artA
                };
            }
            if (upgrade == Upgrade.B)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    artTint = _artTintDefault,
                    art = _artB
                };
            }
        }
        else if (_artmode == ProfileSettings._artEnum.BSide)
        {
            if (upgrade == Upgrade.None)
            {
                return new CardData
                {
                    cost = 2,
                    artTint = _artTintDefault,
                    art = _artNone,
                };
            }
            if (upgrade == Upgrade.A)
            {
                return new CardData
                {
                    cost = 2,
                    artTint = _artTintDefault,
                    art = _artA
                };
            }
            if (upgrade == Upgrade.B)
            {
                return new CardData
                {
                    cost = 2,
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
                    art = _artNone
                };
            }
            if (upgrade == Upgrade.A)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    description = _descriptionA,
                    artTint = _artTintDefault,
                    art = _artA
                };
            }
            if (upgrade == Upgrade.B)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    description = _descriptionB,
                    artTint = _artTintDefault,
                    art = _artB
                };
            }
        }
        return default;
    }
    
    public override string Name()
    {
        if (_artmode == ProfileSettings._artEnum.BSide)
        {
            return "HeadWind";
        }
        return "Tailwind";
    }

    public IReadOnlySet<ICardTraitEntry> GetInnateTraits(State state)
    {
        if (_artmode == ProfileSettings._artEnum.Default || _artmode == ProfileSettings._artEnum.BSide || _rikasTraitOverride)
        {
            if (upgrade == Upgrade.None && _haveRikasTraitNone || upgrade == Upgrade.A && _haveRikasTraitA || upgrade == Upgrade.B && _haveRikasTraitB)
            {
                return new HashSet<ICardTraitEntry> { ModEntry.Instance.RikasTrait };
            }
        }
        return new HashSet<ICardTraitEntry>();
    }
};
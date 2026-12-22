using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Extensions.Logging;
using Nanoray.PluginManager;
using Nickel;
using RikaMod.Actions;
using RikaMod.Features;

namespace RikaMod.Cards.NeoCards;

public class NeoDive : Card, IRegisterable, IHasCustomCardTraits
{
    public static Spr TempPlaceHolderArt;
    
    private static string _cardName = "Dive";
    private int _cardcostNone = 1;
    private int _cardcostA = 0;
    private int _cardcostB = 2;
    private int _moveNone = -1;
    private int _moveA = -1;
    private int _moveB = -1;
    private int _damageNone = 1;
    private int _damageA = 1;
    private int _damageB = 1;
    private int _secondMoveNone = -1;
    private int _secondMoveA = -1;
    private int _secondMoveB = -2;
    private int _secondDamageNone = 1;
    private int _secondDamageA = 1;
    private int _secondDamageB = 1;
    private int _thirdMoveB = -1;
    private string _descriptionNone = "_descriptionNone = null";
    private string _descriptionA = "_descriptionA = null";
    private string _descriptionB = "_descriptionB = null";
    private bool _haveRikasTraitNone = true;
    private bool _haveRikasTraitA = true;
    private bool _haveRikasTraitB = true;
    private Spr? _artNone = StableSpr.cards_ScootLeft;
    private Spr? _artA =  StableSpr.cards_ScootLeft;
    private Spr? _artB =  StableSpr.cards_ScootLeft;
    public static Spr _artAlphaNone;
    public static Spr _artAlphaA;
    public static Spr _artAlphaB;
    
    private ProfileSettings._artEnum _artmode = ModEntry.Instance._settings.ProfileBased.Current._artEnumSetting;
    private string _artTintDefault = ArtManager.ModeDefaultArtTint;
    private bool _rikasTraitOverride = ArtManager.RikasTraitOverride;
    private string _kiteingStatusName = ArtManager.KiteingDisplayName;
    
    private bool _flipMemory = false;
    
    public static void
        Register(IPluginPackage<IModManifest> package,
            IModHelper helper)
    {
        _artAlphaNone = ModEntry.RegisterSprite(package, "assets/NeoAlpha/NeoDive.png").Sprite;
        _artAlphaA = _artAlphaNone;
        _artAlphaB = ModEntry.RegisterSprite(package, "assets/NeoAlpha/NeoDiveB.png").Sprite;
        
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
                        _stringString = "action.moveLeft",
                        _stringInt = $"{_moveNone}"
                    },
                    new ToolTipCompitent
                    {
                        _stringString = "action.attack.name"
                        // Do I need a _stringInt = $"{_damageNone}" ?
                    },
                    new ToolTipCompitent
                    {
                        _stringString = "action.moveLeft",
                        _stringInt = $"{_secondMoveNone}"
                    },
                    new ToolTipCompitent
                    {
                        _stringString = "action.attack.name"
                    }
                ],
                Upgrade.A =>
                [
                    new ToolTipCompitent
                    {
                        _stringString = "action.moveLeft",
                        _stringInt = $"{_moveA}"
                    },
                    new ToolTipCompitent
                    {
                        _stringString = "action.attack.name"
                    },
                    new ToolTipCompitent
                    {
                        _stringString = "action.moveLeft",
                        _stringInt = $"{_secondMoveA}"
                    },
                    new ToolTipCompitent
                    {
                        _stringString = "action.attack.name"
                    }
                ],
                Upgrade.B =>
                [
                    new ToolTipCompitent
                    {
                        _stringString = "action.moveLeft",
                        _stringInt = $"{_moveB}"
                    },
                    new ToolTipCompitent
                    {
                        _stringString = "action.attack.name"
                    },
                    new ToolTipCompitent
                    {
                        _stringString = "action.moveLeft",
                        _stringInt = $"{_secondMoveB}"
                    },
                    new ToolTipCompitent
                    {
                        _stringString = "action.attack.name"
                    },
                    new ToolTipCompitent
                    {
                        _stringString = "action.moveLeft",
                        _stringInt = $"{_thirdMoveB}"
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
                    new FalseIconAMove
                    {
                        _moveNumber = _moveNone
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _damageNone)
                    },
                    new FalseIconAMove
                    {
                        _moveNumber = _secondMoveNone
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _secondDamageNone)
                    }
                ],
                Upgrade.A =>
                [
                    new FalseIconAMove
                    {
                        _moveNumber = _moveA
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _damageA)
                    },
                    new FalseIconAMove
                    {
                        _moveNumber = _secondMoveA
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _secondDamageA)
                    }
                ],
                Upgrade.B =>
                [
                    new FalseIconAMove
                    {
                        _moveNumber = _moveB
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _damageB)
                    },
                    new FalseIconAMove
                    {
                        _moveNumber = _secondMoveB
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _secondDamageB)
                    },
                    new FalseIconAMove
                    {
                        _moveNumber = _thirdMoveB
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
                    new FalseIconAMove
                    {
                        _moveNumber = _moveNone
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _damageNone)
                    },
                    new FalseIconAMove
                    {
                    _moveNumber = _secondMoveNone
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _secondDamageNone)
                    }
                ],
                Upgrade.A =>
                [
                    new FalseIconRikaCard
                    {
                        cardCost = _cardcostA
                    },
                    new FalseIconAMove
                    {
                        _moveNumber = _moveA
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _damageA)
                    },
                    new FalseIconAMove
                    {
                        _moveNumber = _secondMoveA
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _secondDamageA)
                    }
                ],
                Upgrade.B =>
                [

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
                        _status = _kiteingStatusName,
                        _statusAmount = 2
                    },
                    new FalseIconAMove
                    {
                        _moveNumber = -1
                    },
                    new FalseIconAMove
                    {
                        _moveNumber = -1
                    },
                    new FalseIconAStatus
                    {
                        _status = _kiteingStatusName,
                        _statusAmount = -2
                    }
                ],
                Upgrade.A =>
                [
                    new FalseIconAStatus
                    {
                        _status = _kiteingStatusName,
                        _statusAmount = 2
                    },
                    new FalseIconAMove
                    {
                        _moveNumber = -1
                    },
                    new FalseIconAMove
                    {
                        _moveNumber = -1
                    },
                    new FalseIconAMove
                    {
                        _moveNumber = -1
                    },
                    new FalseIconAStatus
                    {
                        _status = _kiteingStatusName,
                        _statusAmount = -2
                    }
                ],
                Upgrade.B =>
                [
                    new AStatus
                    {
                        status = RikaFlightDrawAndKiteingManager.RikaKiteing.Status,
                        statusAmount = 2,
                        targetPlayer = true
                    },
                    new AMove
                    {
                        dir = -1,
                        targetPlayer = true
                    },
                    new AStatus
                    {
                        status = RikaFlightDrawAndKiteingManager.RikaKiteing.Status,
                        statusAmount = -2,
                        targetPlayer = true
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
        
        _flipMemory = flipped;
        
        if (s.ship.Get(ModEntry.Instance.Rikamissing.Status) == 0 && _artmode != ProfileSettings._artEnum.BSide)
        {
            if (upgrade == Upgrade.None)
            {
                c.Queue(new RikaEnergyCost
                {
                    cardCost = _cardcostNone
                });
                c.Queue(new AMove
                {
                    dir = _moveNone,
                    targetPlayer = true 
                });
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, _damageNone),
                    fast = true
                });
                c.Queue(new AMove
                {
                    dir = _secondMoveNone,
                    targetPlayer = true 
                });
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, _secondDamageNone),
                    fast = true
                });
            }
            if (upgrade == Upgrade.A)
            {
                c.Queue(new RikaEnergyCost
                {
                    cardCost = _cardcostA
                });
                c.Queue(new AMove
                {
                    dir = _moveA,
                    targetPlayer = true
                });
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, _damageA),
                    fast = true
                });
                c.Queue(new AMove
                {
                    dir = _secondMoveA,
                    targetPlayer = true
                });
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, _secondDamageA),
                    fast = true
                });
            }
            if (upgrade == Upgrade.B)
            {
                c.Queue(new RikaEnergyCost
                {
                    cardCost = _cardcostB
                });
                c.Queue(new AMove
                {
                    dir = _moveB,
                    targetPlayer = true
                });
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, _damageB),
                    fast = true
                });
                c.Queue(new AMove
                {
                    dir = _secondMoveB,
                    targetPlayer = true
                });
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, _secondDamageB),
                    fast = true
                });
                c.Queue(new AMove
                {
                    dir = _thirdMoveB,
                    targetPlayer = true
                });
            }
        }
        if (s.ship.Get(ModEntry.Instance.Rikamissing.Status) == 0 && _artmode == ProfileSettings._artEnum.BSide)
        {
            if (upgrade == Upgrade.None)
            {
                c.Queue(new RikaEnergyCost
                {
                    cardCost = 2
                });
                c.Queue(new AStatus
                {
                    status = RikaFlightDrawAndKiteingManager.RikaKiteing.Status,
                    statusAmount = 2,
                    targetPlayer = true
                });
                c.Queue(new AMove
                {
                    dir = -1,
                    targetPlayer = true 
                });
                c.Queue(new AMove
                {
                    dir = -1,
                    targetPlayer = true 
                });
                c.Queue(new AStatus
                {
                    status = RikaFlightDrawAndKiteingManager.RikaKiteing.Status,
                    statusAmount = -2,
                    targetPlayer = true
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
                    status = RikaFlightDrawAndKiteingManager.RikaKiteing.Status,
                    statusAmount = 2,
                    targetPlayer = true
                });
                c.Queue(new AMove
                {
                    dir = -1,
                    targetPlayer = true 
                });
                c.Queue(new AMove
                {
                    dir = -1,
                    targetPlayer = true 
                });
                c.Queue(new AMove
                {
                    dir = -1,
                    targetPlayer = true 
                });
                c.Queue(new AStatus
                {
                    status = RikaFlightDrawAndKiteingManager.RikaKiteing.Status,
                    statusAmount = -2,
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
            ModEntry.Instance.Logger.LogDebug($"[RikaMod: Neo{_cardName}.cs] Dive drawn | Upgrade: {upgrade} | Rikamissing.Status = {s.ship.Get(ModEntry.Instance.Rikamissing.Status)} | Turn: {c.turn}");
        }
    }
    

    
    public override CardData GetData(State state)
    {
        _artmode = ModEntry.Instance._settings.ProfileBased.Current._artEnumSetting;
        
        _flipMemory = flipped;
        
        _descriptionNone =
            $"On draw, <c=downside>-{_cardcostNone} energy</c> but left move {Math.Abs(_moveNone)}, attack <c=redd>{GetDmg(state, _damageNone)}</c>, left move {Math.Abs(_secondMoveNone)}, attack <c=redd>{GetDmg(state, _secondDamageNone)}</c>.";
        _descriptionA =
            $"On draw, left move {Math.Abs(_moveA)}, attack <c=redd>{GetDmg(state, _damageA)}</c>, left move {Math.Abs(_secondMoveA)}, attack <c=redd>{GetDmg(state, _secondDamageA)}</c>";
        _descriptionB =
            $"On draw, <c=downside>-{_cardcostB} energy</c>, left move {Math.Abs(_moveB)}, atk <c=redd>{GetDmg(state, _damageB)}</c>, left move {Math.Abs(_secondMoveB)}, atk <c=redd>{GetDmg(state, _secondDamageB)}</c>, left move {Math.Abs(_thirdMoveB)}.";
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
                    art = _artB,
                    description = _descriptionB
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
                    art = _artNone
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
                    cost = 1,
                    artTint = _artTintDefault,
                    art = _artB,
                    infinite = true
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
    

    public IReadOnlySet<ICardTraitEntry> GetInnateTraits(State state)
    {
        if (_artmode == ProfileSettings._artEnum.Default || (_artmode == ProfileSettings._artEnum.BSide && (upgrade == Upgrade.None || upgrade == Upgrade.A)) || _rikasTraitOverride)
        {
            if (upgrade == Upgrade.None && _haveRikasTraitNone || upgrade == Upgrade.A && _haveRikasTraitA || upgrade == Upgrade.B && _haveRikasTraitB)
            {
                return new HashSet<ICardTraitEntry> { ModEntry.Instance.RikasTrait };
            }
        }
        return new HashSet<ICardTraitEntry>();
    }
    
    public override void OnFlip(G g)
    {
        _artmode = ModEntry.Instance._settings.ProfileBased.Current._artEnumSetting;
        
        _flipMemory = flipped;
        
        if (ModEntry.Instance._settings.ProfileBased.Current.playTesterJsonProperty)
        {
            Console.WriteLine($"[RikaMod Neo{_cardName}.cs] OnFlip | _flipMemory = {_flipMemory} | uuid = {uuid} | flipped = {flipped} | upgrade = {upgrade}");
        }
        if (ModEntry.Instance._settings.ProfileBased.Current.logALotOfThingsJsonProperty)
        {
            ModEntry.Instance.Logger.LogDebug($"[RikaMod: Neo{_cardName}.cs] OnFlip | _flipMemory = {_flipMemory} | uuid = {uuid} | flipped = {flipped} | upgrade = {upgrade}");
        }
    }
    
    public override void OnExitCombat(State s, Combat c)
    {
        flipped = _flipMemory;
        if (ModEntry.Instance._settings.ProfileBased.Current.playTesterJsonProperty)
        {
            Console.WriteLine($"[RikaMod Neo{_cardName}.cs] OnExitCombat | _flipMemory = {_flipMemory} | uuid = {uuid} | flipped = {flipped} | upgrade = {upgrade}");
        }
        if (ModEntry.Instance._settings.ProfileBased.Current.logALotOfThingsJsonProperty)
        {
            ModEntry.Instance.Logger.LogDebug($"[RikaMod: Neo{_cardName}.cs] OnExitCombat | _flipMemory = {_flipMemory} | uuid = {uuid} | flipped = {flipped} | upgrade = {upgrade}");
        }
    }
};
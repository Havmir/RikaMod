using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Extensions.Logging;
using Nanoray.PluginManager;
using Nickel;
using RikaMod.Actions;
using RikaMod.Features;

namespace RikaMod.Cards.NeoCards;

public class NeoJolt : Card, IRegisterable, IHasCustomCardTraits
{
    public static Spr TempPlaceHolderArt;
    
    private static string _cardName = "Jolt";
    private int _cardcostNone = 1;
    private int _cardcostA = 0;
    private int _cardcostB = 1;
    private int _moveNone = 1;
    private int _moveA = 1;
    private int _moveB = 1;
    private int _damageNone = 1;
    private int _damageA = 1;
    private int _damageB = 1;
    private int _secondDamageB = 1;
    private string _descriptionNone = "_descriptionNone = null";
    private string _descriptionA = "_descriptionA = null";
    private string _descriptionB = "_descriptionB = null";
    private bool _flippableNone = true;
    private bool _flippableA = true;
    private bool _flippableB = true;
    private bool _haveRikasTraitNone = true;
    private bool _haveRikasTraitA = true;
    private bool _haveRikasTraitB = true;
    private Spr? _artNone = StableSpr.cards_ScootRight;
    private Spr? _artA =  StableSpr.cards_ScootRight;
    private Spr? _artB =  StableSpr.cards_ScootRight;
    public static Spr _artAlphaNone;
    public static Spr _artAlphaA;
    public static Spr _artAlphaB;
    
    private ProfileSettings._artEnum _artmode = ModEntry.Instance._settings.ProfileBased.Current._artEnumSetting;
    private string _artTintDefault = ArtManager.ModeDefaultArtTint;
    private bool _rikasTraitOverride = ArtManager.RikasTraitOverride;
    
    private bool _flipMemory = false;
    
    public static void
        Register(IPluginPackage<IModManifest> package,
            IModHelper helper)
    {
        _artAlphaNone = ModEntry.RegisterSprite(package, "assets/NeoAlpha/NeoJolt.png").Sprite;
        _artAlphaB = ModEntry.RegisterSprite(package, "assets/NeoAlpha/NeoJoltB.png").Sprite;
        _artAlphaA = _artAlphaNone;
        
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
                        _stringString = "action.moveLeft",
                        _stringInt = $"{_moveNone}"
                    },
                    new ToolTipCompitent
                    {
                        _stringString = "action.attack.name"
                        // Do I need a _stringInt = $"{_damageNone}" ?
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
                        _stringString = "action.attack.name"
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
                        _moveNumber = _moveNone,
                        _isflipped = flipped
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _damageNone)
                    }
                ],
                Upgrade.A =>
                [
                    new FalseIconAMove
                    {
                        _moveNumber = _moveA,
                        _isflipped = flipped
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _damageA)
                    }
                ],
                Upgrade.B =>
                [
                    new FalseIconAMove
                    {
                        _moveNumber = _moveB,
                        _isflipped = flipped
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _damageB)
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _secondDamageB)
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
                        _moveNumber = _moveNone,
                        _isflipped = flipped
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _damageNone)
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
                        _moveNumber = _moveA,
                        _isflipped = flipped
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _damageA)
                    }
                ],
                Upgrade.B =>
                [
                    new FalseIconRikaCard
                    {
                        cardCost = _cardcostB
                    },
                    new FalseIconAMove
                    {
                        _moveNumber = _moveB,
                        _isflipped = flipped
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _damageB)
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _secondDamageB)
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
                    new FalseIconAMove
                    {
                        _moveNumber = -2,
                        _isflipped = flipped
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, 2)
                    }
                ],
                Upgrade.A =>
                [
                    new FalseIconAMove
                    {
                        _moveNumber = -2,
                        _isflipped = flipped
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, 2)
                    }
                ],
                Upgrade.B =>
                [
                    new FalseIconAMove
                    {
                        _moveNumber = -3,
                        _isflipped = flipped
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, 2)
                    },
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

    private int _notFlippedMoveNone;
    private int _notFlippedMoveA;
    private int _notFlippedMoveB;
    private int _notFlippedMoveNoneBSide;
    private int _notFlippedMoveABSide;
    private int _notFlippedMoveBBSide;
    
    public override void OnDraw(State s, Combat c)
    {
        _artmode = ModEntry.Instance._settings.ProfileBased.Current._artEnumSetting;

        _flipMemory = flipped;
        
        if (flipped)
        {
            _notFlippedMoveNone = _moveNone * -1;
            _notFlippedMoveA = _moveA * -1;
            _notFlippedMoveB = _moveB * -1;
            _notFlippedMoveNoneBSide = 2;
            _notFlippedMoveABSide = 2;
            _notFlippedMoveBBSide = 3;
        }
        else
        {
            _notFlippedMoveNone = _moveNone;
            _notFlippedMoveA = _moveA;
            _notFlippedMoveB = _moveB;
            _notFlippedMoveNoneBSide = -2;
            _notFlippedMoveABSide = -2;
            _notFlippedMoveBBSide = -3;
        }
        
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
                    dir = _notFlippedMoveNone,
                    targetPlayer = true 
                });
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, _damageNone),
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
                    dir = _notFlippedMoveA,
                    targetPlayer = true
                });
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, _damageA),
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
                    dir = _notFlippedMoveB,
                    targetPlayer = true
                });
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, _damageB),
                    fast = true
                });
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, _secondDamageB),
                    fast = true
                });
            }
        }

        if (s.ship.Get(ModEntry.Instance.Rikamissing.Status) == 0 && _artmode == ProfileSettings._artEnum.BSide)
        {
            if (upgrade == Upgrade.None)
            {
                c.Queue(new RikaEnergyCost
                {
                    cardCost = 1
                });
                c.Queue(new AMove
                {
                    dir = _notFlippedMoveNoneBSide,
                    targetPlayer = true 
                });
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, 2),
                    fast = true
                });
            }
            if (upgrade == Upgrade.A)
            {
                c.Queue(new RikaEnergyCost
                {
                    cardCost = 0
                });
                c.Queue(new AMove
                {
                    dir = _notFlippedMoveABSide,
                    targetPlayer = true
                });
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, 2),
                    fast = true
                });
            }
            if (upgrade == Upgrade.B)
            {
                c.Queue(new RikaEnergyCost
                {
                    cardCost = 1
                });
                c.Queue(new AMove
                {
                    dir = _notFlippedMoveBBSide,
                    targetPlayer = true
                });
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, 2),
                    fast = true
                });
            }
        }
        if (ModEntry.Instance._settings.ProfileBased.Current.playTesterJsonProperty)
        {
            Console.WriteLine($"[RikaMod] Neo{_cardName} drawn | Upgrade: {upgrade} | Rikamissing.Status = {s.ship.Get(ModEntry.Instance.Rikamissing.Status)} | flipped: {flipped}");
        }
        if (ModEntry.Instance._settings.ProfileBased.Current.logALotOfThingsJsonProperty)
        {
            ModEntry.Instance.Logger.LogDebug($"[RikaMod: Neo{_cardName}.cs] Jolt drawn | Upgrade: {upgrade} | Rikamissing.Status = {s.ship.Get(ModEntry.Instance.Rikamissing.Status)} | Turn: {c.turn} | flipped: {flipped}");
        }
    }
    

    // Fix discriptions being not flippable
    public override CardData GetData(State state)
    {
        _artmode = ModEntry.Instance._settings.ProfileBased.Current._artEnumSetting;
        
        _flipMemory = flipped;
        
        if (flipped)
        {
            _descriptionNone =
                $"On draw, <c=downside>-{_cardcostNone} energy</c> but move {Math.Abs(_moveNone)} left and attack for <c=redd>{GetDmg(state, _damageNone)}</c> damage.";
            _descriptionA =
                $"On draw, move {Math.Abs(_moveA)} left and attack for <c=redd>{GetDmg(state, _damageA)}</c> damage";
            _descriptionB =
                $"On draw, <c=downside>-{_cardcostB} energy</c> but move {Math.Abs(_moveB)} left then attack for <c=redd>{GetDmg(state, _damageB)} & </c> <c=redd>{GetDmg(state, _secondDamageB)} & </c>, damage.";
        }
        else
        {
            _descriptionNone =
                $"On draw, <c=downside>-{_cardcostNone} energy</c> but move {Math.Abs(_moveNone)} right and attack for <c=redd>{GetDmg(state, _damageNone)}</c> damage.";
            _descriptionA =
                $"On draw, move {Math.Abs(_moveA)} right and attack for <c=redd>{GetDmg(state, _damageA)}</c> damage";
            _descriptionB =
                $"On draw, <c=downside>-{_cardcostB} energy</c> but move {Math.Abs(_moveB)} right then attack for <c=redd>{GetDmg(state, _damageB)} & </c> <c=redd>{GetDmg(state, _secondDamageB)}</c>, damage.";
        }
        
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
                    flippable = _flippableNone,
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
                    flippable = _flippableA,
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
                    flippable = _flippableB,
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
                    flippable = _flippableNone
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
                    flippable = _flippableA,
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
                    flippable = _flippableB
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
                    flippable = _flippableNone
                };
            }
            if (upgrade == Upgrade.A)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    artTint = "ffffff",
                    art = _artAlphaA,
                    flippable = _flippableA
                };
            }
            if (upgrade == Upgrade.B)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    artTint = "ffffff",
                    art = _artAlphaB,
                    flippable = _flippableB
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
                    flippable = _flippableNone
                };
            }
            if (upgrade == Upgrade.A)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    artTint = _artTintDefault,
                    art = _artA,
                    flippable = _flippableA
                };
            }
            if (upgrade == Upgrade.B)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    artTint = _artTintDefault,
                    art = _artB,
                    flippable = _flippableB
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
                    flippable = _flippableNone
                };
            }
            if (upgrade == Upgrade.A)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    artTint = _artTintDefault,
                    art = _artA,
                    flippable = _flippableA
                };
            }
            if (upgrade == Upgrade.B)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    artTint = _artTintDefault,
                    art = _artB,
                    flippable = _flippableB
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
                    art = _artNone,
                    flippable = _flippableNone
                };
            }
            if (upgrade == Upgrade.A)
            {
                return new CardData
                {
                    cost = 0,
                    artTint = _artTintDefault,
                    art = _artA,
                    flippable = _flippableA
                };
            }
            if (upgrade == Upgrade.B)
            {
                return new CardData
                {
                    cost = 1,
                    artTint = _artTintDefault,
                    art = _artB,
                    flippable = _flippableB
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
                    flippable = _flippableNone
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
                    flippable = _flippableA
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
                    flippable = _flippableB
                };
            }
        }
        return default;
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
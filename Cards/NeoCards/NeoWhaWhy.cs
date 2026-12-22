using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Extensions.Logging;
using Nanoray.PluginManager;
using Nickel;
using RikaMod.Actions;
using RikaMod.Features;

namespace RikaMod.Cards.NeoCards;

public class NeoWhaWhy : Card, IRegisterable, IHasCustomCardTraits
{
    private static Spr _customArt;
    
    private static string _cardName = "WhaWhy";
    // Make sure to update rarirty
    private int _cardcostNone = 0;
    private int _cardcostA = 0;
    private int _cardcostB = 0;
    private string _actionOneNone = "ToolTipToothCardNone";
    private string _actionOneA = "ToolTipToothCardA";
    private string _actionOneB = "ToolTipToothCardB";
    private bool _textoverride;
    private string _descriptionNone = "_descriptionNone = null";
    private string _descriptionA = "_descriptionA = null";
    private string _descriptionB = "_descriptionB = null";
    private bool _haveRikasTraitNone = true;
    private bool _haveRikasTraitA = true;
    private bool _haveRikasTraitB = true;
    private Spr? _artNone = _customArt;
    private Spr? _artA =  _customArt;
    private Spr? _artB =  _customArt;
    private Spr? _artAlphaNone = _customArt;
    private Spr? _artAlphaA = _customArt;
    private Spr? _artAlphaB = _customArt;
    
    private ProfileSettings._artEnum _artmode = ModEntry.Instance._settings.ProfileBased.Current._artEnumSetting;
    private string _artTintDefault = "ffffff"; //ArtManager.ModeDefaultArtTint;
    private bool _rikasTraitOverride = ArtManager.RikasTraitOverride;

    public bool BSideOverride;
    
    private bool _flipMemory = false;
    
    public static void
        Register(IPluginPackage<IModManifest> package,
            IModHelper helper)
    {
        _customArt = ModEntry.RegisterSprite(package, "assets/Card/WhaWhyV2.png").Sprite;
        
        helper.Content.Cards.RegisterCard(new CardConfiguration
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new CardMeta
            {
                deck = ModEntry.Instance.RikaDeck
                    .Deck,
                rarity = Rarity.rare,
                dontOffer = true,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", $"{_cardName}", "name"])
                .Localize
        });
    }
    
    public override List<CardAction> GetActions(State s, Combat c)
    {
        _artmode = ModEntry.Instance._settings.ProfileBased.Current._artEnumSetting;

        if (_artmode != ProfileSettings._artEnum.BSide || BSideOverride == true)
        {
            _textoverride = true;
        }
        else
        {
            _textoverride = false;
        }
        
        if (_artmode == ProfileSettings._artEnum.NoIconsNoTrait || _artmode == ProfileSettings._artEnum.AlphaText || _artmode == ProfileSettings._artEnum.AlphaArt || _textoverride)
        {
            return upgrade switch
            {
                Upgrade.None =>
                [
                    new ToolTipCompitent
                    {
                        _stringString = $"{_actionOneNone}",
                        IsWeird = true,
                        WeirdCase = 2
                    }
                ],
                Upgrade.A =>
                [
                    new ToolTipCompitent
                    {
                        _stringString = $"{_actionOneA}",
                        IsWeird = true,
                        WeirdCase = 3
                    }
                ],
                Upgrade.B =>
                [
                    new ToolTipCompitent
                    {
                        _stringString = $"{_actionOneB}",
                        IsWeird = true,
                        WeirdCase = 4
                    }
                ],
                _ => throw new ArgumentOutOfRangeException()
            };
        }
        else if (_artmode == ProfileSettings._artEnum.Default && _textoverride == false)
        {
            return upgrade switch
            {
                _ => throw new ArgumentOutOfRangeException()
            };
        }
        else if (_artmode == ProfileSettings._artEnum.AllActions && _textoverride == false)
        {
            return upgrade switch
            {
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
                        _moveNumber = 3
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
                    }
                ],
                Upgrade.A =>
                [
                    new FalseIconAMove
                    {
                        _moveNumber = 4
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
                    new FalseIconAMove
                    {
                        _moveNumber = -1
                    }
                ],
                Upgrade.B =>
                [
                    new AMove
                    {
                        dir = 4,
                        targetPlayer = true
                    },
                    new AMove
                    {
                        dir = -1,
                        targetPlayer = true
                    },
                    new AMove
                    {
                        dir = -1,
                        targetPlayer = true
                    },
                    new AMove
                    {
                        dir = -1,
                        targetPlayer = true
                    },
                    new AMove
                    {
                    dir = -1,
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
    
    private string _cardRolled = "null";
    
    public override void OnDraw(State s, Combat c)
    {
        _artmode = ModEntry.Instance._settings.ProfileBased.Current._artEnumSetting;
        
        _flipMemory = flipped;
        
        int x = s.rngActions.NextInt();
        x = x % 4;
        x = x + 1;

        if (s.ship.Get(ModEntry.Instance.Rikamissing.Status) == 0 && (_artmode != ProfileSettings._artEnum.BSide || BSideOverride == true))
        {
            if (x == 1 && upgrade == Upgrade.None)
            {
                c.Queue(new AHurt
                {
                    hurtAmount = 1,
                    targetPlayer = true
                });
                c.Queue(new AHeal
                {
                    healAmount = 1,
                    targetPlayer = true
                });
            }

            if (x == 2 && upgrade == Upgrade.None)
            {
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, 0),
                    fast = true
                });
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, 0),
                    fast = true
                });
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, 0),
                    fast = true
                });
            }

            if (x == 3 && upgrade == Upgrade.None)
            {
                c.Queue(new AEnergy
                {
                    changeAmount = 3
                });
            }

            if (x == 4 && upgrade == Upgrade.None)
            {
                c.Queue(new AMove
                {
                    dir = -2,
                    targetPlayer = true
                });
                c.Queue(new AMove
                {
                    dir = 1,
                    targetPlayer = true
                });
                c.Queue(new AMove
                {
                    dir = 1,
                    targetPlayer = true
                });
            }

            if (x == 1 && upgrade == Upgrade.A)
            {
                c.Queue(new AHurt
                {
                    hurtAmount = 1,
                    targetPlayer = true
                });
                c.Queue(new AHeal
                {
                    healAmount = 1,
                    targetPlayer = true
                });
                c.Queue(new AHurt
                {
                    hurtAmount = 1,
                    targetPlayer = true
                });
                c.Queue(new AHeal
                {
                    healAmount = 1,
                    targetPlayer = true
                });
            }

            if (x == 2 && upgrade == Upgrade.A)
            {
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, 0),
                    fast = true
                });
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, 0),
                    fast = true
                });
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, 0),
                    fast = true
                });
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, 0),
                    fast = true
                });
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, 0),
                    fast = true
                });
            }

            if (x == 3 && upgrade == Upgrade.A)
            {
                c.Queue(new AEnergy
                {
                    changeAmount = 3
                });
            }

            if (x == 4 && upgrade == Upgrade.A)
            {
                c.Queue(new AMove
                {
                    dir = -4,
                    targetPlayer = true
                });
                c.Queue(new AMove
                {
                    dir = 1,
                    targetPlayer = true
                });
                c.Queue(new AMove
                {
                    dir = 1,
                    targetPlayer = true
                });
                c.Queue(new AMove
                {
                    dir = 1,
                    targetPlayer = true
                });
                c.Queue(new AMove
                {
                    dir = 1,
                    targetPlayer = true
                });
            }

            if (x == 1 && upgrade == Upgrade.B)
            {
                c.Queue(new AStatus
                {
                    status = Status.perfectShield,
                    statusAmount = 1,
                    targetPlayer = true
                });
                c.Queue(new AHurt
                {
                    hurtAmount = 1,
                    targetPlayer = true
                });
                c.Queue(new AStatus
                {
                    status = Status.perfectShield,
                    statusAmount = -1,
                    targetPlayer = true
                });
            }

            if (x == 2 && upgrade == Upgrade.B)
            {
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, 0),
                    fast = true,
                    piercing = true
                });
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, 0),
                    fast = true,
                    piercing = true
                });
                c.Queue(new AAttack
                {
                    damage = GetDmg(s, 0),
                    fast = true,
                    piercing = true
                });
            }

            if (x == 3 && upgrade == Upgrade.B)
            {
                c.Queue(new AEnergy
                {
                    changeAmount = 3
                });
                c.Queue(new ADrawCard
                {
                    count = 1
                });
            }

            if (x == 4 && upgrade == Upgrade.B)
            {
                c.Queue(new AStatus
                {
                    status = Status.ace,
                    statusAmount = 1,
                    targetPlayer = true
                });
                c.Queue(new AMove
                {
                    dir = -2,
                    targetPlayer = true
                });
                c.Queue(new AMove
                {
                    dir = 1,
                    targetPlayer = true
                });
                c.Queue(new AMove
                {
                    dir = 1,
                    targetPlayer = true
                });
                c.Queue(new AStatus
                {
                    status = Status.ace,
                    statusAmount = -1,
                    targetPlayer = true
                });
            }
        }
        if (s.ship.Get(ModEntry.Instance.Rikamissing.Status) == 0 && _artmode == ProfileSettings._artEnum.BSide && BSideOverride == false)
        {
            if (upgrade == Upgrade.None)
            {
                c.Queue(new AMove
                {
                    dir = 3,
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
            }
            if (upgrade == Upgrade.A)
            {
                c.Queue(new AMove
                {
                    dir = 4,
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
                c.Queue(new AMove
                {
                    dir = -1,
                    targetPlayer = true
                });
            }
        }
        if (x == 5)
        {
            Console.WriteLine(
                "WhaWhy.cs returned a 5 somehow ... probally best to let Havmir know, as this isn't suppose to happen!");
        }
        if (x == 1)
        {
            _cardRolled = "Bruise";
        }
        if (x == 2)
        {
            _cardRolled = "Buckshot";
        }
        if (x == 3)
        {
            _cardRolled = "Lightning in a bottle";
        }
        if (x == 4)
        {
            _cardRolled = "Waltz";
        }
        if (ModEntry.Instance._settings.ProfileBased.Current.playTesterJsonProperty)
        {
            Console.WriteLine($"[RikaMod] Neo Wha ... Why drawn | Upgrade: {upgrade} | Card Rolled: {_cardRolled} | Rikamissing.Status = {s.ship.Get(ModEntry.Instance.Rikamissing.Status)}");
        }
        if (ModEntry.Instance._settings.ProfileBased.Current.logALotOfThingsJsonProperty)
        {
            ModEntry.Instance.Logger.LogDebug($"[RikaMod: Neo{_cardName}.cs] Nwo Wha ... Why drawn | Upgrade: {upgrade} | Card Rolled: {_cardRolled} | Rikamissing.Status = {s.ship.Get(ModEntry.Instance.Rikamissing.Status)} | Turn: {c.turn}");
        }
    }
    

    
    public override CardData GetData(State state)
    {
        _artmode = ModEntry.Instance._settings.ProfileBased.Current._artEnumSetting;
        
        _flipMemory = flipped;
        
        if (_artmode == ProfileSettings._artEnum.AllActions)
        {
            _descriptionNone =
                "On Draw, apply a random <c=tooth>Tooth</c> card effect.";
            _descriptionA =
                "On Draw, apply a random <c=tooth>Tooth</c> A upgraded card effect.";
            _descriptionB =
                "On Draw, apply a random <c=tooth>Tooth</c> B upgraded card effect.";
        }
        else
        {
            _descriptionNone =
                "Apply a random <c=tooth>Tooth</c> card effect.";
            _descriptionA =
                "Apply a random <c=tooth>Tooth</c> A upgraded card effect.";
            _descriptionB =
                "Apply a random <c=tooth>Tooth</c> B upgraded card effect.";
        }
        
        if (_artmode != ProfileSettings._artEnum.BSide || BSideOverride == true)
        {
            _textoverride = true;
        }
        else
        {
            _textoverride = false;
        }
        
        if (_artmode == ProfileSettings._artEnum.NoIconsNoTrait || _textoverride)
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
        else if (_artmode == ProfileSettings._artEnum.Default || BSideOverride == true)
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
                    cost = 5,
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
        else if (_artmode == ProfileSettings._artEnum.BSide && BSideOverride == false)
        {
            if (upgrade == Upgrade.None)
            {
                return new CardData
                {
                    cost = 0,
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
                    art = _artB,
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
                    cost = 6,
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
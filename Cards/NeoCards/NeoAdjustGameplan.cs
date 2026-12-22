using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Microsoft.Extensions.Logging;
using Nanoray.PluginManager;
using Nickel;
using RikaMod.Actions;
using RikaMod.Features;

namespace RikaMod.Cards.NeoCards;

// I'd like to thank Shockah & rft50 for helping me make the Harmony Patch to allow for an interaction where you can preserve the flipped state of Rika Cards :D ~ Havmir 18/01/2026eds

public class NeoAdjustGameplan : Card, IRegisterable, IHasCustomCardTraits
{
    public static Spr TempPlaceHolderArt;
    
    private static string _cardName = "AdjustGameplan";
    private int _cardcostNone = 1;
    private int _cardcostA = 1;
    private int _cardcostB = 1;
    private int _attackDamageNone = 1;
    private int _attackDamageA = 1;
    private int _attackDamageB = 3;
    private string _statusOneNone = "status.shield";
    private string _statusOneA = "status.shield";
    private string _statusOneB = "RikaFlux";
    private string _statusTwoNone = "status.tempShield";
    private string _statusTwoA = "status.tempShield";
    private string _statusTwoB = "status.libra";
    //Remember to change the OnDraw manually ~ Havmir 31/12/2025
    private int _shieldNone = 1;
    private int _shieldA = 2;
    private int _shieldFlowB = 1;
    private int _tempShieldNone = 1;
    private int _tempShieldA = 2;
    private int _fluxB = 1;
    private string _descriptionNotFlippedNone = "_descriptionNotFlippedNone = null";
    private string _descriptionFlippedNone = "_descriptionFlippedNone = null";
    private string _descriptionNotFlippedA = "_descriptionNotFlippedA = null";
    private string _descriptionFlippedA = "_descriptionFlippedA = null";
    private string _descriptionNotFlippedB = "_descriptionNotFlippedB = null";
    private string _descriptionFlippedB = "_descriptionFlippedB = null";
    private bool _haveRikasTraitNone = true;
    private bool _haveRikasTraitA = true;
    private bool _haveRikasTraitB = true;
    private Spr? _artNotFlippedNone = StableSpr.cards_Cannon;
    private Spr? _artFlippedNone = StableSpr.cards_Shield;
    private Spr? _artNotFlippedA =  StableSpr.cards_Cannon;
    private Spr? _artFlippedA =  StableSpr.cards_Shield;
    private Spr? _artNotFlippedB =  StableSpr.cards_Cannon;
    private Spr? _artFlippedB =  StableSpr.cards_Shield;
    public static Spr _artNotFlippedAlphaNone;
    public static Spr _artFlippedAlphaNone;
    public static Spr _artNotFlippedAlphaA;
    public static Spr _artFlippedAlphaA;
    public static Spr _artNotFlippedAlphaB;
    public static Spr _artFlippedAlphaB;
    
    private ProfileSettings._artEnum _artmode = ModEntry.Instance._settings.ProfileBased.Current._artEnumSetting;
    private string _artTintDefault = ArtManager.ModeDefaultArtTint;
    private bool _rikasTraitOverride = ArtManager.RikasTraitOverride;
    
    private int _flippedNumberThisTurn = 0;
    private int _turncount;
    private int _whenused = 9999;
    private bool _hasThisCardsRNGBeenRolled = false;
    private int _thisCardsRNGNumber = -1;
    
    
    private bool _flipMemory = false;
    
    public static void
        Register(IPluginPackage<IModManifest> package,
            IModHelper helper)
    {
        _artNotFlippedAlphaNone = ModEntry.RegisterSprite(package, "assets/NeoAlpha/NeoAlphaAdjustGameplan.png").Sprite;
        _artFlippedAlphaNone = ModEntry.RegisterSprite(package, "assets/NeoAlpha/NeoAlphaAdjustGameplanFlipped.png").Sprite;
        _artNotFlippedAlphaA = ModEntry.RegisterSprite(package, "assets/NeoAlpha/NeoAlphaAdjustGameplanA.png").Sprite;
        _artFlippedAlphaA = ModEntry.RegisterSprite(package, "assets/NeoAlpha/NeoAlphaAdjustGameplanAFlipped.png").Sprite;
        _artNotFlippedAlphaB = ModEntry.RegisterSprite(package, "assets/NeoAlpha/NeoAlphaAdjustGameplanB.png").Sprite;
        _artFlippedAlphaB = ModEntry.RegisterSprite(package, "assets/NeoAlpha/NeoAlphaAdjustGameplanBFlipped.png").Sprite;
        
        helper.Content.Cards.RegisterCard(new CardConfiguration
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new CardMeta
            {
                deck = ModEntry.Instance.RikaDeck
                    .Deck,
                rarity = Rarity.rare,
                dontOffer = false,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", $"{_cardName}", "name"])
                .Localize,
        });
        ModEntry.Instance.Harmony.Patch(
            original: AccessTools.DeclaredMethod(typeof(Combat), nameof(Combat.ReturnCardsToDeck)),
            prefix: new HarmonyMethod(MethodBase.GetCurrentMethod()!.DeclaringType!, nameof(CardRewardEdgeCaseFlip))
        );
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
                        _stringString = "action.attack.name",
                        _stringInt = $"{_attackDamageNone}",
                        disabled = flipped
                    },
                    new ToolTipCompitent
                    {
                        _stringString = $"{_statusOneNone}",
                        _stringInt = $"{_shieldNone}",
                        disabled = !flipped
                    },
                    new ToolTipCompitent
                    {
                        _stringString = $"{_statusTwoNone}",
                        _stringInt = $"{_tempShieldNone}",
                        disabled = !flipped
                    }
                ],
                Upgrade.A =>
                [
                    new ToolTipCompitent
                    {
                        _stringString = "action.attack.name",
                        _stringInt = $"{_attackDamageA}",
                        disabled = flipped
                    },
                    new ToolTipCompitent
                    {
                        _stringString = $"{_statusOneA}",
                        _stringInt = $"{_shieldA}",
                        disabled = !flipped
                    },
                    new ToolTipCompitent
                    {
                        _stringString = $"{_statusTwoA}",
                        _stringInt = $"{_tempShieldA}",
                        disabled = !flipped
                    }
                ],
                Upgrade.B =>
                [
                    new ToolTipCompitent
                    {
                        _stringString = "action.attackPiercing",
                        _stringInt = $"{_attackDamageB}",
                        disabled = flipped
                    },
                    new ToolTipCompitent
                    {
                        _stringString = $"{_statusOneB}",
                        _stringInt = $"{_shieldFlowB}",
                        disabled = !flipped
                    },
                    new ToolTipCompitent
                    {
                        _stringString = $"{_statusTwoB}",
                        _stringInt = $"{_fluxB}",
                        disabled = !flipped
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
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _attackDamageNone),
                        disabled = flipped
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _attackDamageNone),
                        disabled = flipped
                    },
                    new ADummyAction(),
                    new FalseIconAStatus
                    {
                        _status = _statusOneNone,
                        _statusAmount = _shieldNone,
                        disabled = !flipped
                    },
                    new FalseIconAStatus
                    {
                        _status = _statusTwoNone,
                        _statusAmount = _tempShieldNone,
                        disabled = !flipped
                    }
                ],
                Upgrade.A =>
                [
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _attackDamageA),
                        disabled = flipped
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _attackDamageA),
                        disabled = flipped
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _attackDamageA),
                        disabled = flipped
                    },
                    new FalseIconAStatus
                    {
                        _status = _statusOneA,
                        _statusAmount = _shieldA,
                        disabled = !flipped
                    },
                    new FalseIconAStatus
                    {
                        _status = _statusTwoA,
                        _statusAmount = _tempShieldA,
                        disabled = !flipped
                    }
                ],
                Upgrade.B =>
                [
                    new FalseIconAAtack
                    {
                        _isPeirce = true,
                        _damageNumber = GetDmg(s, _attackDamageB),
                        disabled = flipped
                    },
                    new ADummyAction(),
                    new FalseIconAStatus
                    {
                        _status = _statusOneB,
                        _statusAmount = _shieldFlowB,
                        disabled = !flipped,
                        _isVanilla = false
                    },
                    new FalseIconAStatus
                    {
                        _status = _statusTwoB,
                        _statusAmount = _fluxB,
                        disabled = !flipped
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
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _attackDamageNone),
                        disabled = flipped
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _attackDamageNone),
                        disabled = flipped
                    },
                    new FalseIconAStatus
                    {
                        _status = _statusOneNone,
                        _statusAmount = _shieldNone,
                        disabled = !flipped
                    },
                    new FalseIconAStatus
                    {
                        _status = _statusTwoNone,
                        _statusAmount = _tempShieldNone,
                        disabled = !flipped
                    }
                ],
                Upgrade.A =>
                [
                    new FalseIconRikaCard
                    {
                        cardCost = _cardcostA
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _attackDamageA),
                        disabled = flipped
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _attackDamageA),
                        disabled = flipped
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, _attackDamageA),
                        disabled = flipped
                    },
                    new FalseIconAStatus
                    {
                        _status = _statusOneA,
                        _statusAmount = _shieldA,
                        disabled = !flipped
                    },
                    new FalseIconAStatus
                    {
                        _status = _statusTwoA,
                        _statusAmount = _tempShieldA,
                        disabled = !flipped
                    }
                ],
                Upgrade.B =>
                [
                    new FalseIconRikaCard
                    {
                        cardCost = _cardcostB
                    },
                    new FalseIconAAtack
                    {
                        _isPeirce = true,
                        _damageNumber = GetDmg(s, _attackDamageB),
                        disabled = flipped
                    },
                    new FalseIconAStatus
                    {
                        _status = _statusOneB,
                        _statusAmount = _shieldFlowB,
                        disabled = !flipped
                    },
                    new FalseIconAStatus
                    {
                        _status = _statusTwoB,
                        _statusAmount = _fluxB,
                        disabled = !flipped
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
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, 2),
                        disabled = flipped
                    },
                    new ADummyAction(),
                    new FalseIconAStatus
                    {
                        _status = "status.evade",
                        _statusAmount = 1,
                        disabled = !flipped
                    }
                ],
                Upgrade.A =>
                [
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, 2),
                        disabled = flipped
                    },
                    new ADummyAction(),
                    new FalseIconAStatus
                    {
                        _status = "status.evade",
                        _statusAmount = 1,
                        disabled = !flipped
                    }
                ],
                Upgrade.B =>
                [
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, 2),
                        disabled = flipped
                    },
                    new FalseIconAAtack
                    {
                        _damageNumber = GetDmg(s, 2),
                        disabled = flipped
                    },
                    new ADummyAction(),
                    new FalseIconAStatus
                    {
                        _status = "status.evade",
                        _statusAmount = 1,
                        disabled = !flipped
                    },
                    new FalseIconAStatus
                    {
                        _status = "status.evade",
                        _statusAmount = 1,
                        disabled = !flipped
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

        if (_turncount < c.turn)
        {
            _flippedNumberThisTurn = 0;
        }
        _turncount = c.turn;
        if (_hasThisCardsRNGBeenRolled == false)
        {
            _thisCardsRNGNumber = s.rngActions.NextInt();
            _thisCardsRNGNumber %= 100;
        }
        
            if (s.ship.Get(ModEntry.Instance.Rikamissing.Status) == 0 && _artmode != ProfileSettings._artEnum.BSide)
            {
                if (upgrade == Upgrade.None)
                {
                    c.Queue(new RikaEnergyCost
                    {
                        cardCost = _cardcostNone
                    });
                    c.Queue(new AAttack
                    {
                        damage = GetDmg(s, _attackDamageNone),
                        fast = true,
                        disabled = flipped
                    });
                    c.Queue(new AAttack
                    {
                        damage = GetDmg(s, _attackDamageNone),
                        fast = true,
                        disabled = flipped
                    });
                    c.Queue(new AStatus
                    {
                        status = Status.shield,
                        statusAmount = _shieldNone,
                        targetPlayer = true,
                        disabled = !flipped
                    });
                    c.Queue(new AStatus
                    {
                        status = Status.tempShield,
                        statusAmount = _tempShieldNone,
                        targetPlayer = true,
                        disabled = !flipped
                    });
                }

                if (upgrade == Upgrade.A)
                {
                    c.Queue(new RikaEnergyCost
                    {
                        cardCost = _cardcostA
                    });
                    c.Queue(new AAttack
                    {
                        damage = GetDmg(s, 1),
                        fast = true,
                        disabled = flipped
                    });
                    c.Queue(new AAttack
                    {
                        damage = GetDmg(s, 1),
                        fast = true,
                        disabled = flipped
                    });
                    c.Queue(new AAttack
                    {
                        damage = GetDmg(s, 1),
                        fast = true,
                        disabled = flipped
                    });
                    c.Queue(new AStatus
                    {
                        status = Status.shield,
                        statusAmount = 2,
                        targetPlayer = true,
                        disabled = !flipped
                    });
                    c.Queue(new AStatus
                    {
                        status = Status.tempShield,
                        statusAmount = 2,
                        targetPlayer = true,
                        disabled = !flipped
                    });
                }

                if (upgrade == Upgrade.B)
                {
                    c.Queue(new RikaEnergyCost
                    {
                        cardCost = _cardcostB
                    });
                    c.Queue(new AAttack
                    {
                        damage = GetDmg(s, 3),
                        fast = true,
                        disabled = flipped,
                        piercing = true
                    });
                    c.Queue(new AStatus
                    {
                        status = RikaFluxManager.RikaFlux.Status,
                        statusAmount = 1,
                        targetPlayer = true,
                        disabled = !flipped
                    });
                    c.Queue(new AStatus
                    {
                        status = Status.libra,
                        statusAmount = 1,
                        targetPlayer = true,
                        disabled = !flipped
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
                    c.Queue(new AAttack
                    {
                        damage = GetDmg(s, 2),
                        fast = true,
                        disabled = flipped
                    });
                    c.Queue(new AStatus
                    {
                        status = Status.evade,
                        statusAmount = 1,
                        targetPlayer = true,
                        disabled = !flipped
                    });
                }

                if (upgrade == Upgrade.A)
                {
                    c.Queue(new RikaEnergyCost
                    {
                        cardCost = 1
                    });
                    c.Queue(new AAttack
                    {
                        damage = GetDmg(s, 2),
                        fast = true,
                        disabled = flipped
                    });
                    c.Queue(new AStatus
                    {
                        status = Status.evade,
                        statusAmount = 1,
                        targetPlayer = true,
                        disabled = !flipped
                    });
                }

                if (upgrade == Upgrade.B)
                {
                    c.Queue(new RikaEnergyCost
                    {
                        cardCost = 2
                    });
                    c.Queue(new AAttack
                    {
                        damage = GetDmg(s, 2),
                        fast = true,
                        disabled = flipped
                    });
                    c.Queue(new AAttack
                    {
                        damage = GetDmg(s, 2),
                        fast = true,
                        disabled = flipped
                    });
                    c.Queue(new AStatus
                    {
                        status = Status.evade,
                        statusAmount = 1,
                        targetPlayer = true,
                        disabled = !flipped
                    });
                    c.Queue(new AStatus
                    {
                        status = Status.evade,
                        statusAmount = 1,
                        targetPlayer = true,
                        disabled = !flipped
                    });
                }
            }
        if (ModEntry.Instance._settings.ProfileBased.Current.playTesterJsonProperty)
        {
            Console.WriteLine($"[RikaMod] NeoAdjustGameplan drawn | flipped: {flipped} | | Upgrade: {upgrade} | Rikamissing.Status = {s.ship.Get(ModEntry.Instance.Rikamissing.Status)} | _turncount = {_turncount} | c.turn = {c.turn} | _flippedNumberThisTurn = {_flippedNumberThisTurn} | _hasThisCardsRNGBeenRolled = {_hasThisCardsRNGBeenRolled} | _thisCardsRNGNumber = {_thisCardsRNGNumber}");
        }
        if (ModEntry.Instance._settings.ProfileBased.Current.logALotOfThingsJsonProperty)
        {
            ModEntry.Instance.Logger.LogDebug($"[RikaMod: NeoAdjustGameplan.cs] AdjustGameplan drawn | flipped: {flipped} | Upgrade: {upgrade} | Rikamissing.Status = {s.ship.Get(ModEntry.Instance.Rikamissing.Status)} | Turn: {c.turn} | _turncount = {_turncount} | _flippedNumberThisTurn = {_flippedNumberThisTurn} | _hasThisCardsRNGBeenRolled = {_hasThisCardsRNGBeenRolled} | _thisCardsRNGNumber = {_thisCardsRNGNumber}");
        }
    }
    

    
    public override CardData GetData(State state)
    {
        _artmode = ModEntry.Instance._settings.ProfileBased.Current._artEnumSetting;
        
        _flipMemory = flipped;
        _descriptionNotFlippedNone =
            $"On draw, attack for <c=redd>{GetDmg(state, 1)}</c> dmg twice OR gain {_shieldNone} <c=status>shield</c> & {_tempShieldNone} <c=status>temp shield</c>.";
        _descriptionFlippedNone = _descriptionNotFlippedNone;
        _descriptionNotFlippedA =
            $"On draw, attack for <c=redd>{GetDmg(state, 1)}</c> dmg thrice OR gain {_shieldA} <c=status>shield</c> & {_tempShieldA} <c=status>temp shield</c>.";
        _descriptionFlippedA = _descriptionNotFlippedA;
        _descriptionNotFlippedB =
            $"On draw, attack for <c=redd>{GetDmg(state, 3)}</c> <c=keyword>piercing</c> dmg OR gain {_shieldFlowB} <c=status>shield flow</c> & {_fluxB} <c=status>flux</c>.";
        _descriptionFlippedB = _descriptionNotFlippedB;
        if (_artmode == ProfileSettings._artEnum.NoIconsNoTrait)
        {
            if (upgrade == Upgrade.None && flipped == false)
            {
                return new CardData
                {
                    cost = _cardcostNone,
                    description = _descriptionNotFlippedNone,
                    artTint = _artTintDefault,
                    art = _artNotFlippedNone,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.None && flipped)
            {
                return new CardData
                {
                    cost = _cardcostNone,
                    description = _descriptionFlippedNone,
                    artTint = _artTintDefault,
                    art = _artFlippedNone,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.A && flipped == false)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    description = _descriptionNotFlippedA,
                    artTint = _artTintDefault,
                    art = _artNotFlippedA,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.A && flipped)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    description = _descriptionNotFlippedA,
                    artTint = _artTintDefault,
                    art = _artFlippedA,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.B && flipped == false)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    description = _descriptionNotFlippedB,
                    artTint = _artTintDefault,
                    art = _artNotFlippedB,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.B && flipped)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    description = _descriptionNotFlippedB,
                    artTint = _artTintDefault,
                    art = _artFlippedB,
                    floppable = true,
                    unplayable = true
                };
            }
        }
        else if (_artmode == ProfileSettings._artEnum.AlphaText)
        {
            if (upgrade == Upgrade.None && flipped == false)
            {
                return new CardData
                {
                    cost = _cardcostNone,
                    description = _descriptionNotFlippedNone,
                    artTint = "ffffff",
                    art = _artNotFlippedAlphaNone,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.None && flipped)
            {
                return new CardData
                {
                    cost = _cardcostNone,
                    description = _descriptionFlippedNone,
                    artTint = "ffffff",
                    art = _artFlippedAlphaNone,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.A && flipped == false)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    description = _descriptionNotFlippedA,
                    artTint = "ffffff",
                    art = _artNotFlippedAlphaA,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.A && flipped)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    description = _descriptionFlippedA,
                    artTint = "ffffff",
                    art = _artFlippedAlphaA,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.B && flipped == false)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    description = _descriptionNotFlippedB,
                    artTint = "ffffff",
                    art = _artNotFlippedAlphaB,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.B && flipped)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    description = _descriptionFlippedB,
                    artTint = "ffffff",
                    art = _artFlippedAlphaB,
                    floppable = true,
                    unplayable = true
                };
            }
        }
        else if (_artmode == ProfileSettings._artEnum.AlphaArt)
        {
            if (upgrade == Upgrade.None && flipped == false)
            {
                return new CardData
                {
                    cost = _cardcostNone,
                    artTint = "ffffff",
                    art = _artNotFlippedAlphaNone,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.None && flipped)
            {
                return new CardData
                {
                    cost = _cardcostNone,
                    artTint = "ffffff",
                    art = _artFlippedAlphaNone,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.A && flipped == false)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    artTint = "ffffff",
                    art = _artNotFlippedAlphaA,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.A && flipped)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    artTint = "ffffff",
                    art = _artFlippedAlphaA,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.B && flipped == false)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    artTint = "ffffff",
                    art = _artNotFlippedAlphaB,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.B && flipped)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    artTint = "ffffff",
                    art = _artFlippedAlphaB,
                    floppable = true,
                    unplayable = true
                };
            }
        }
        else if (_artmode == ProfileSettings._artEnum.Default || _artmode == ProfileSettings._artEnum.AllActions)
        {
            if (upgrade == Upgrade.None && flipped == false)
            {
                return new CardData
                {
                    cost = _cardcostNone,
                    artTint = _artTintDefault,
                    art = _artNotFlippedNone,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.None && flipped)
            {
                return new CardData
                {
                    cost = _cardcostNone,
                    artTint = _artTintDefault,
                    art = _artFlippedNone,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.A && flipped == false)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    artTint = _artTintDefault,
                    art = _artNotFlippedA,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.A && flipped)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    artTint = _artTintDefault,
                    art = _artFlippedA,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.B && flipped == false)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    artTint = _artTintDefault,
                    art = _artNotFlippedB,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.B && flipped)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    artTint = _artTintDefault,
                    art = _artFlippedB,
                    floppable = true,
                    unplayable = true
                };
            }
        }
        else if (_artmode == ProfileSettings._artEnum.BSide)
        {
            if (upgrade == Upgrade.None && flipped == false)
            {
                return new CardData
                {
                    cost = 1,
                    artTint = _artTintDefault,
                    art = _artNotFlippedNone,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.None && flipped)
            {
                return new CardData
                {
                    cost = _cardcostNone,
                    artTint = _artTintDefault,
                    art = _artFlippedNone,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.A && flipped == false)
            {
                return new CardData
                {
                    cost = 0,
                    artTint = _artTintDefault,
                    art = _artNotFlippedA,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.A && flipped)
            {
                return new CardData
                {
                    cost = 2,
                    artTint = _artTintDefault,
                    art = _artFlippedA,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.B && flipped == false)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    artTint = _artTintDefault,
                    art = _artNotFlippedB,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.B && flipped)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    artTint = _artTintDefault,
                    art = _artFlippedB,
                    floppable = true,
                    unplayable = true
                };
            }
        }
        else
        {
            if (upgrade == Upgrade.None && flipped == false)
            {
                return new CardData
                {
                    cost = _cardcostNone,
                    description = _descriptionNotFlippedNone,
                    artTint = _artTintDefault,
                    art = _artNotFlippedNone,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.None && flipped)
            {
                return new CardData
                {
                    cost = _cardcostNone,
                    description = _descriptionFlippedNone,
                    artTint = _artTintDefault,
                    art = _artFlippedNone,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.A && flipped == false)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    description = _descriptionNotFlippedA,
                    artTint = _artTintDefault,
                    art = _artNotFlippedA,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.A && flipped)
            {
                return new CardData
                {
                    cost = _cardcostA,
                    description = _descriptionNotFlippedA,
                    artTint = _artTintDefault,
                    art = _artFlippedA,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.B && flipped == false)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    description = _descriptionNotFlippedB,
                    artTint = _artTintDefault,
                    art = _artNotFlippedB,
                    floppable = true,
                    unplayable = true
                };
            }
            if (upgrade == Upgrade.B && flipped)
            {
                return new CardData
                {
                    cost = _cardcostB,
                    description = _descriptionNotFlippedB,
                    artTint = _artTintDefault,
                    art = _artFlippedB,
                    floppable = true,
                    unplayable = true
                };
            }
        }
        return default;
    }
    

    public IReadOnlySet<ICardTraitEntry> GetInnateTraits(State s)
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
    
    public static void CardRewardEdgeCaseFlip(State state, Combat __instance)
    {
        foreach (var card in state.deck.Concat(__instance.hand).Concat(__instance.discard).Concat(__instance.exhausted))
        {
            if (card is NeoAdjustGameplan specificCard)
            {
                specificCard._flipMemory = specificCard.flipped;
            }
        }
    }

    private ConsoleKeyInfo test;
    
    public override void OnFlip(G g)
    {
        _artmode = ModEntry.Instance._settings.ProfileBased.Current._artEnumSetting;
        
        _flipMemory = flipped;
        
        _flippedNumberThisTurn++;
        if (_flippedNumberThisTurn > 20 && _artmode == ProfileSettings._artEnum.BSide)
        {
            if (_thisCardsRNGNumber >= 0 && _thisCardsRNGNumber <= 14)
            {
                if (g.state.route is Combat c)
                {   
                    Card? card = g.state.FindCard(uuid);
                    if (card == null || !c.hand.Contains(card))
                        return;
                    card.ExhaustFX();
                    c.hand.Remove(card);
                    c.QueueImmediate(new AAddCard
                    {
                        card = new NeoWhaWhy{upgrade = upgrade, BSideOverride = true},
                        destination = CardDestination.Hand,
                        amount = 1
                    });
                }
            }
        }
        
        if (ModEntry.Instance._settings.ProfileBased.Current.playTesterJsonProperty)
        {
            Console.WriteLine($"[RikaMod Neo{_cardName}.cs] OnFlip | _flipMemory = {_flipMemory} | uuid = {uuid} | flipped = {flipped} | upgrade = {upgrade} | _turncount = {_turncount} | _flippedNumberThisTurn = {_flippedNumberThisTurn} | _hasThisCardsRNGBeenRolled = {_hasThisCardsRNGBeenRolled} | _thisCardsRNGNumber = {_thisCardsRNGNumber}");
        }
        if (ModEntry.Instance._settings.ProfileBased.Current.logALotOfThingsJsonProperty)
        {
            ModEntry.Instance.Logger.LogDebug($"[RikaMod: Neo{_cardName}.cs] OnFlip | _flipMemory = {_flipMemory} | uuid = {uuid} | flipped = {flipped} | upgrade = {upgrade} | _turncount = {_turncount} | _flippedNumberThisTurn = {_flippedNumberThisTurn} | _hasThisCardsRNGBeenRolled = {_hasThisCardsRNGBeenRolled} | _thisCardsRNGNumber = {_thisCardsRNGNumber}");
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
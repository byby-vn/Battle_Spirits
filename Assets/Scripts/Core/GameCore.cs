using UnityEngine;
using System.Collections.Generic;
using System;
using Newtonsoft.Json;
using System.IO;
//Các màu cơ bản
[System.Serializable]
public enum CardColor
{
    None, Red, Blue, Green, Yellow, White, Purple
}
[System.Serializable]
public enum NameFamily
{
    Astral_Deity, Astral_Guardian, Astral_Soul, Astroblazer, Avatar, Birthgem_Deity, Catalyst, Celeste, Chrownos, Clown, Clown_Deity,
    Concluser, Crystalline_Deity, Deified_General, Devotee, Dragon_Emperor, Dragon_Knight, Evil_God, Extreme_Contract, Fencer, Fierce_King,
    Future_Deity, Galaxian, Gekiha, God_King, Great_General, Guardian_General, Heavenly_Demon_God_King, Heavenly_Demon_King, Holies,
    Incarnate, Investigator,Judgment, Lord, Magi_Deity, Mounted_Warrior, Origin_Dragon, Pastwalker, Primal, Proximate, Rouse_Emperor,
    Shinekind, Soldier, Superstar, Supreme_Hero, Ten_Crown, Tri_Disaster_Beast, Tri_Heaven_Deity, Ultimate_Dragon, Vanity_Deity, Vassal,
    Worldswalker, Absolute, Ancient_Dragon, Assault_Contract, Astral_Dragon, Blade_Contract, Creation, Dragon, Dragon_Warrior,
    Emperor_Beast, Flame_Contract, Flying_Fang, Heat_Contract, Lava_Fish, Machine_Dragon, Martial, Reptile_Beast, Ruin_Dragon,
    Scarlet_Flame, Sky_Contract, Terra_Dragon, Tri_Dragon_Deity, Ultimate_Trooper, War_Dragon, Winged_Dragon, Blood_Contract,
    Blood_Crystal, Curse_Contract, Darkling, Dark_Snake, Death_Dragon, Evil_Deity, Evil_Shadow, Hell_Contract, Infernal_Contract,
    Infernal_Lord, Ogre_Wizard, Nightling, Spectral_Contract, Spiritual_Beast, Zombie, Blade_Beast, Blade_Insect, Flower_Contract,
    Gaudy_Trooper, Imp, Jade_Contract, Jade_Thunder, Mystery_Contract, Ninja_Gale, Parasite, Plant_Spirit, Shell_Insect, Shellman,
    Thunder_Contract, Weapon_Insect, Winged_Beast, Android, Armed_Machine, Armored_Beast, Armored_Dragon, Clever_Machine, Deity,
    Flying_Fish, Frostling, Giant_Beast, Glow_Insect, Ice_Princess, Machine, Machine_Beast, Machine_Contract, Silver_Contract,
    Silver_Zero, Steel_Contract, Zero_Contract, Cloudbuilt, Cloud_Contract, Confection, Dark_Artes, Diva, Divine_Spirit,
    Drifting_Spirit, Fairy, Golden_Cloud, Grand_Style, Heaven_Contract, Hunter_Beast, Idol, Imaginary_Beast, Magician,
    Number_Contract, Pen_Contract, Phantom_Contract, Private_Wear, Puppet_Beast, School_Style, Song_Bird, Stage_Style, Toy_Beast,
    War_Princess, Youkai, Artificial_Contractm, Artificial_Soldier, Azure_Contract, Azure_Wave, Beast_Head, Creator, Fighting_Beast,
    Fighting_Spirit, Fusion_Beast, King_Contract, Ocean_Emperor, Roaring_Azure, Scalostle, Wave_Contract, Divine_Weapon, Exalted_Sword,
    Flying_Ship, God_Arms, Imagine, Saga, Spirit_Arms, School_Item, Thing, Toy_Rail, Amahara, Celtica, Egyt, Grandstone, Grandwalker,
    Hindida, Olym, Uru, Vulrica, Magibullet, Accel_Hero, Astronomer, Bunshinm, Cookery, Creation_Deity, Dragon_Rider, Extreme,
    Firing_Squad, Forerunner, Gawdking, Jade_Emperor_Dragon, Master, Moe_Person, Navigator, Negotiator, Sengoku_God, Six_Shield_Emperor,
    Ultimate_Queen, Wanderer, Bike, Enemy, Mothership, Pilot, Ultimate, Demon_Contract, Kamen, Showa, Supreme, Armor, Champion, Fresh,
    Mega, Partner, Rookie, Tamer, A_LAWS, Captain, CB, Compass, Crew, FAITH, Flash, Federation, Foundation, Gundam_Meister, LB, MA,
    Marine, MS, NZ, OMNI, Orb, School, Sleeves, Support_Fighter, Teiwaz, Tekkadan, UNF, ZAFT, Zeon, Codeman, Minion, Angel, NERV, WILLE,
    NEXT, Aeon_Arcana, Chariot_Arcana, Dark_Hour, Death_Arcana, Emperor_Arcana, Empress_Arcana, Fool_Arcana, Fortune_Arcana,
    Hanged_Man_Arcana, Hermit_Arcana, Hierophant_Arcana, Justice_Arcana, Lovers_Arcana, Magician_Arcana, Persona, Priestess_Arcana,
    SEES, Shadow, Strega, Strength_Arcana, Wild,
}
//Dùng cho biểu tượng của lá bài và biểu tượng giảm giá
[System.Serializable]
public class Symbol
{
    public int NumSymbol;
    public CardColor ColorSymbol;
}
//Điều kiện kích hoạt hiệu ứng 1 lần
[System.Serializable]
public enum NameTrigger
{
    None, OnSummon, OnBrave, OnRefreshStep, OnMainStep, OnFlash, OnStartStep, OnAttackStep, OnEndStep, OnDrawStep, OnDraw, PayBySoulCore,
    IncreaseSymbol, IncreaseBP, WhenAttack, WhenBlock, WhenDestroy, WhenLeaveField, WhenCoreRemoved, WhenOpponentSummon,
    WhenOpponentUsesMagic, WhenDestroyedByEffect, WhenLifeReduced, Burst //Nếu là Burst thì xem tiếp BurstTrigger
}
//Điều kiện kích hoạt hiệu ứng duy trì
[System.Serializable]
public enum NameContinuous
{
    None, WhileOnField, WhileBlocking, WhileAttacking, WhileInTrash, WhileInHand, WhileBraveAttached, WhileLifeAboveX,
    WhileCoreOnCardAboveX, WhileLifeBelowX, WhileAdvent, WhileSeal
}
//Các loại hiệu ứng
[System.Serializable]
public enum NameEffect
{
    Destroy, ReturnHand, ReturnDeck, MoveCore, RemoveCore, Exhaust, HeavyExhaust, Refresh, Draw, Discard, DestroyLife, Negate, IncreaseBP,
    DecresaseBP, Awaken, Bombardment, BombardmentZero, Clash, Clash_X, Consecutive_Blade, Consecutive_Dominance, Contract_Awaken,
    Dark_Unleash, Dragon_Awaken, Dragonshot, Emperor_Road, Flame_Unleash, Furious_Charge, Genesis, Grand_Bombardment, Great_Pursuit,
    Infinite_Blade, Infinite_Flame, Martial_Unleash, Phantom_Awaken, Phantom_Return, Pursuit, Pyro_Drive, Shining_Heaven_Unleash, Showdown,
    Sol_Awaken, Super_Boost, Super_Seal, Super_Unleash, Supreme_Clash, Toppa_Awaken, TrueAwaken, TrueClash, TrueConsecutive_Blade,
    TrueDrive, True_Genesis, Twinkle_Awaken, Twinkle_Bombardment, Twinkle_Clash, Ultra_Assault, Ultra_Awaken, Ultra_Clash,
    Curse, Curse_Unleash, Divine_Strike, GodArmy, Grudging_Curse, Hollow_Sky, Illusive_Immortality, Immortality, Mirage_Drain,
    Nether_Unleash, Poison_Blade, Slayer_Unleash, Spellbind, Spell_Blight, TrueCurse, Twinkle_Necromancy, Twinkle_Spellbind,
    Absolute_Sound_Speed, Bunshin, Fierce_Windstorm, Flashing_Swift, Grand_Soar, High_Speed, High_Speed_Seal, High_SpeedMystery, Leap,  
    Mystery_Seal, Sky_Seal, Soar, Soul_Swift, Soul_SwiftLove, Sound_Speed, Thundering_Soar, Thunder_Swift, TrueSoar,
    Twinkle_Body_Substitution, Twinkle_Soar, Violent_High_Speed, Whirlwind, Windstorm, Armor, Aurora_Armor, Barrier, BombardmentD,
    Contract_Armor, Count_Armor, Excite, Fast_Draw, Fortress, Grand_Ice_Wall, Grand_Leap, Heavy_Armor, Ice_Unleash, Ice_Wall,
    Illusive_Armor, Kagemusha, Load, Mirage_Synchro, Moonlight_Seal, Silver_Wheel, Steel_Load, TrueKagemusha, Twinkle_Equip,
    Twinkle_Fortress, Ultra_Armor, Ultra_Excite, Ultra_Heavy_Armor, Brilliance, Chaotic_Holy_Life, Contract_Reload, Dispersion,
    Divine_Holy_Life, Evil_Light, Heavenly_Light, Heaven_Holy_Life, Holy_Life, Mealtiply, Mirage_Flash, Six_Pentan_Rush,
    Twinkle_Revolution, Ultra_Holy_Life, AFO, Assault, ChronoCount_Break, Crush, Draw_Lock, Enchain, Grand_Assault, Great_Assault,
    Great_Crush, Great_Twinkle_Navigation, Plunder, Silver_Arm_Unleash, Stampede, Summon_Bolt, Time_Unleash, Wave_Crush, XV_Crush,
}
[System.Serializable]
public enum NameDeathReason
{
    None, Destroy, CoreRemoved
}
//Kích hoạt hiệu ứng Burst
[System.Serializable]
public class NameBurst
{
    public NameTrigger BurstTrigger; //Trigger==BurstTrigger thực thi BurstEffects
    public List<NameEffect> BurstEffects;
}
[System.Serializable]
public enum NameTarget
{
    Postion, Families, BP, Core, SoulCore, Nexus, Magic, Cost, Life, Brave, Ultimate, Imagine, Deck, Burst, Trash, Hand
}
public enum NamePosition
{
    Hand, Deck, Trash, Burst, Void, Reserved, Card, Life
} 
[System.Serializable]
public class Effect
{
    public NameTrigger TypeTrigger;
    public NameContinuous TypeContinuous;
    public List<NameEffect> TypeEffect;
    public List<NameTarget> Target;
    public int Value;
}
[System.Serializable]
public class LevelInfo
{
    public int Level;
    public int CostUpLevel;
    public int BP;
    public List<Effect> LevelEffect;

}
[System.Serializable]
public enum TypeCard
{
    Spirit, Brave, Imagine, Ultimate, Magic, Nexus
}
[System.Serializable]
public enum TimeEffect
{
    EndTurn,
    Continuous,
}
[System.Serializable]
public class TempEffect
{
    public NameEffect TypeEffect;
    public TimeEffect Time;
}
[System.Serializable]
public class Card
{
    public string ID;
    public string NameCard;
    public List<NameFamily> Families;
    public TypeCard Type { get; set; }
    public List<CardColor> Colors; 
    public int Cost;
    public List<Symbol> ReduceSymbol;
    public bool FaceUp;
    public NameBurst Burst;
    public NamePosition Position;
}
//Các loại bài trong Game
[System.Serializable]
public class Spirit : Card
{
    public List<Symbol> Symbols;
    public List<LevelInfo> Levels;
    public int Core;
    public bool SoulCore;
    public NameDeathReason DeathReason;
    public bool CanAttack = true;
    public Spirit()
    {
        Type = TypeCard.Spirit;
    }
}
[System.Serializable]
public class Brave : Spirit
{
    public int BPUp;
    public List<NameEffect> BraveEffect;
    public Brave()
    {
        Type = TypeCard.Brave;
    }
}
[System.Serializable]
public class Imagine : Spirit
{
    public int BPUp;
    public List<NameEffect> LeftEffect;
    public List<NameEffect> RightEffect;
    public Imagine()
    {
        Type = TypeCard.Imagine;
    }
}
[System.Serializable]
public class Ultimate : Spirit
{
    public string UltimateCondition;
    public Ultimate()
    {
        Type = TypeCard.Ultimate;
    }
}

[System.Serializable]
public class Magic : Card
{
    public List<Effect> MainEffect;
    public List<Effect> FlashEffect;
    public Magic()
    {
        Type = TypeCard.Magic;
    }
}
[System.Serializable]
public class NexusLevelInfo
{
    public int Level;
    public int CostUpLevel;
    public List<Effect> CardEffect;
}
[System.Serializable]
public class Nexus : Card
{
    public List<NexusLevelInfo> Levels;
    public List<Symbol> Symbols;
    public int Core;
    public bool SoulCore;
    public NameDeathReason DeathReason;
    public Nexus()
    {
        Type = TypeCard.Nexus;
    }
}
[System.Serializable]
public class Player
{
    public string Name;
    public int Life;
    public bool Seal;
    public int CoreReserved;
    public int CoreTrash;
    public List<Card> Deck;
    public List<Card> Field;
    public List<Card> Trash;
    public List<Card> Burst;
}
[System.Serializable]
//Gán thuộc tính riêng cho từng loại bài
public static class CardFactory
{
    public static Card AddAttribute(string json)
    {
        var type = JsonConvert.DeserializeObject<Card>(json).Type;
        return type switch
        {
            TypeCard.Spirit => JsonConvert.DeserializeObject<Spirit>(json),
            TypeCard.Brave => JsonConvert.DeserializeObject<Brave>(json),
            TypeCard.Magic => JsonConvert.DeserializeObject<Magic>(json),
            TypeCard.Nexus => JsonConvert.DeserializeObject<Nexus>(json),
            TypeCard.Ultimate => JsonConvert.DeserializeObject<Ultimate>(json),
            _ => throw new ArgumentException($"Unknown card type: {type}")
        };
    }
}
[System.Serializable]
public class Action
{
    //Chuyển đối tượng chỉ định vào Trash, đưa core đối tượng đó về dự trữ
    public void Destroy(Card X, Player Y)
    {
        if (X is Spirit SpiritCard)
        {
            Y.Trash.Add(SpiritCard);
            Y.Field.Remove(SpiritCard);
            SpiritCard.Position = NamePosition.Trash;
            Y.CoreReserved += SpiritCard.Core;
            SpiritCard.Core = 0;
            SpiritCard.DeathReason = NameDeathReason.Destroy;
        }
        else if (X is Nexus NexusCard)
        {
            Y.Trash.Add(NexusCard);
            Y.Field.Remove(NexusCard);
            NexusCard.Position = NamePosition.Trash;
            Y.CoreReserved += NexusCard.Core;
            NexusCard.Core = 0;
            NexusCard.DeathReason = NameDeathReason.Destroy;
        }
    }
    //Chuyển core từ X sang vị trí P nếu X là spirit hết core thì cạn kiệt
    public void MoveCore(Card X, int Value, Player Y, NamePosition P)
    {
        if (Value <= 0) return;
        if (X is Spirit SpiritCard)
        {
            switch (P)
            {
                case NamePosition.Void: SpiritCard.Core -= Value; break;
                case NamePosition.Trash:
                    {
                        Y.CoreTrash += Value;
                        SpiritCard.Core -= Value;
                        break;
                    }
                case NamePosition.Reserved:
                    {
                        Y.CoreReserved += Value;
                        SpiritCard.Core -= Value;
                        break;
                    }
                default: break;
            }
            if (SpiritCard.Core <= 0)
            {
                Y.Trash.Add(SpiritCard);
                Y.Field.Remove(SpiritCard);
                SpiritCard.Position = NamePosition.Trash;
                SpiritCard.DeathReason = NameDeathReason.CoreRemoved;
            }
        }
        if (X is Nexus NexusCard)
        {
            switch (P)
            {
                case NamePosition.Void: NexusCard.Core -= Value; break;
                case NamePosition.Trash:
                    {
                        Y.CoreTrash += Value;
                        NexusCard.Core -= Value;
                        break;
                    }
                case NamePosition.Reserved:
                    {
                        Y.CoreReserved += Value;
                        NexusCard.Core -= Value;
                        break;
                    }
                default: break;
            }
        }
    }
    //Chuyển core từ vị trí A sang vị trí B
    public void AddCore(Player Own, NamePosition A, NamePosition B, int Value)
    {
        string ID2 = null;
        if (B == NamePosition.Card)
            ID2 = Console.ReadLine();
        if (A == NamePosition.Void)
        {
            switch (B)
            {
                case NamePosition.Reserved:
                    {
                        Player.CoreReserved += Value;
                        break;
                    }

                case NamePosition.Card:
                    {
                        foreach (var card in Own.Field)
                        {
                            if (card.ID == ID2)
                            {
                                card.Core += Value;
                                return;
                            }
                        }
                        break;
                    }
                case NamePosition.Trash:
                    {
                        Player.CoreTrash += Value;
                        break;
                    }
                case NamePosition.Life:
                    {
                        Own.Life += Value;
                        if (Own.Life > 6)
                            Own.Life = 6;
                        break;
                    }
            }
        }
        if (A == NamePosition.Reserved)
        {
            switch (B)
            {
                case NamePosition.Void: Own.CoreReserved -= Value; break;
                case NamePosition.Card:
                    {
                        foreach (var card in Own.Field)
                        {
                            if (card.ID == ID2)
                            {
                                card.Core += Value;
                                Own.CoreReserved -= Value;
                                return;
                            }
                        }
                        break;
                    }
                case NamePosition.Trash:
                    {
                        Own.CoreReserved -= Value;
                        Own.CoreTrash += Value;
                        break;
                    }
                case NamePosition.Life:
                    {
                        Own.Life += Value;
                        Own.CoreReserved -= Value;
                        //Đảm bảo mạng không lớn hơn 6
                        if (Own.Life > 6)
                        {
                            Own.Life = 6;
                            Own.CoreReserved += Value - 6;
                        }
                        break;
                    }
            }
        }
        if (A == NamePosition.Card)
        {
            string ID1 = Console.ReadLine();
            foreach (var card1 in Own.Field)
            {
                if (card1.ID == ID1)
                {
                    switch (B)
                    {
                        case NamePosition.Void:
                            {
                                card1.Core -= Value;
                                break;
                            }
                        case NamePosition.Card:
                            {
                                card1.Core -= Value;
                                foreach (var card2 in Own.Field)
                                {
                                    if (card2.ID == ID2)
                                    {
                                        card2.Core += Value;
                                        break;
                                    }
                                }
                                break;
                            }
                        case NamePosition.Trash:
                            {
                                card1.Core -= Value;
                                Own.CoreTrash += Value;
                                break;
                            }
                        case NamePosition.Reserved:
                            {
                                card1.Core -= Value;
                                Own.CoreReserved += Value;
                                break;
                            }
                        case NamePosition.Life:
                            {
                                card1.Core -= Value;
                                Own.Life += Value;
                                break;
                            }
                    }
                    if (card1.Core <= 0 && card1 is Spirit)
                    {
                        Own.Trash.Add(card1);
                        Own.Field.Remove(card1);
                        card1.Position = NamePosition.Trash;
                        card1.DeathReason = NameDeathReason.CoreRemoved;
                    }
                    return;
                }
            }
        }
        if (A == NamePosition.Trash)
        {
            switch (B)
            {
                case NamePosition.Void: Own.CoreTrash -= Value; break;
                case NamePosition.Card:
                    {
                        foreach (var card in Own.Field)
                        {
                            if (card.ID == ID2)
                            {
                                card.Core += Value;
                                Own.CoreTrash -= Value;
                                return;
                            }
                        }
                        break;
                    }
                case NamePosition.Reserved:
                    {
                        Own.CoreTrash -= Value;
                        Own.CoreReserved += Value;
                        break;
                    }
                case NamePosition.Life:
                    {
                        Own.Life += Value;
                        Own.CoreTrash -= Value;
                        //Đảm bảo mạng không lớn hơn 6
                        if (Own.Life > 6)
                        {
                            Own.Life = 6;
                            Own.CoreReserved += Value - 6;
                        }
                        break;
                    }
            }
        }
        if (A == NamePosition.Life)
        {
            switch (B)
            {
                case NamePosition.Void: Own.Life -= Value; break;
                case NamePosition.Card:
                    {
                        foreach (var card in Own.Field)
                        {
                            if (card.ID == ID2)
                            {
                                card.Core += Value;
                                Own.Life -= Value;
                                return;
                            }
                        }
                        break;
                    }
                case NamePosition.Trash:
                    {
                        Own.Life -= Value;
                        Own.CoreTrash += Value;
                        break;
                    }
                case NamePosition.Reserved:
                    {
                        Own.Life -= Value;
                        Own.CoreReserved += Value;
                        break;
                    }
            }
        }
    }
}

[System.Serializable]
public class GameCore : MonoBehaviour
{
    void Start()
    {
            string path = Path.Combine(Application.streamingAssetsPath, "data.json");
            if (File.Exists(path))//xem coi file có tồn tại không
            {
                string json = File.ReadAllText(path);//đọc toàn bộ file
                Card card= CardFactory.AddAttribute(json);
                Debug.Log($"ID: {card.ID}");//Tên biến là card
                Debug.Log($"Tên: {card.NameCard}");
                Debug.Log("Tộc: "+string.Join(", ",card.Families));
                Debug.Log("Màu: "+string.Join(", ",card.Colors));
                Debug.Log($"Giá: {card.Cost}");
                if (card.ReduceSymbol != null)
                {
                    foreach (var symbol in card.ReduceSymbol)
                    {
                        Debug.Log($"Biểu tượng giảm {symbol.ColorSymbol} x{symbol.NumSymbol}");
                    }
                }
                else
                {
                    Debug.Log("Không có ReduceSymbol");
                }
                if(card is Spirit SpiritCard)
                {
                    foreach (var symbol in SpiritCard.Symbols)
                    {
                        Debug.Log($"Biểu tượng: {symbol.ColorSymbol} x{symbol.NumSymbol}");
                    }
                    foreach (var level in SpiritCard.Levels)
                    {
                        Debug.Log($"{level.CostUpLevel}Level {level.Level} {level.BP}BP {level.LevelEffect}\n");
                    }
                    if (SpiritCard.Burst != null)
                    {
                        Debug.Log($"Burst Trigger: {SpiritCard.Burst.BurstTrigger}");
                        if (SpiritCard.Burst.BurstEffects != null && SpiritCard.Burst.BurstEffects.Count > 0)
                        {
                            foreach (var effect in SpiritCard.Burst.BurstEffects)
                            {
                                Debug.Log($"Burst Effect: {effect}");
                            }
                        }
                        else
                        {
                            Debug.Log("Không có BurstEffects");
                        }
                    }
                    else
                    {
                        Debug.Log("Không có Burst");
                    }
                }    
            }
        }
}


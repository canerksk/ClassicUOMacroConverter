namespace ClassicUO.MacroConverter.Utilities;

public static class MacroDefinitions
{

    public static readonly string[] MacroTypeNames = new string[]
    {
        "(NONE)",           // 0
        "Say",              // 1
        "Emote",            // 2
        "Whisper",          // 3
        "Yell",             // 4
        "Walk",             // 5
        "War/Peace",        // 6
        "Paste",            // 7
        "Open",             // 8
        "Close",            // 9
        "Minimize",         // 10
        "Maximize",         // 11
        "OpenDoor",         // 12
        "UseSkill",         // 13
        "LastSkill",        // 14
        "CastSpell",        // 15
        "LastSpell",        // 16
        "LastObject",       // 17
        "Bow",              // 18
        "Salute",           // 19
        "QuitGame",         // 20
        "AllNames",         // 21
        "LastTarget",       // 22
        "TargetSelf",       // 23
        "Arm/Disarm",       // 24
        "WaitForTarg",      // 25
        "TargetNext",       // 26
        "AttackLast",       // 27
        "Delay",            // 28
        "CircleTrans",      // 29
        "CloseGumps",       // 30
        "AlwaysRun",        // 31
        "SaveDesktop",      // 32
        "KillGumpOpen",     // 33
        "PrimaryAbility",   // 34
        "SecondaryAbility", // 35
        "EquipLastWeapon",  // 36
        "SetUpdateRange",   // 37
        "ModifyUpdateRange",// 38
        "IncreaseUpdateRange", // 39
        "DecreaseUpdateRange", // 40
        "MaxUpdateRange",   // 41
        "MinUpdateRange",   // 42
        "DefaultUpdateRange", // 43
        "EnableRangeColor", // 44
        "DisableRangeColor", // 45
        "ToggleRangeColor", // 46
        "InvoreVirture",    // 47 (senin kodunda böyle yazılmış)
        "SelectNext",       // 48
        "SelectPreveous",   // 49 (senin kodunda böyle yazılmış)
        "SelectNearest",    // 50
        "AttackSelectedTarget", // 51
        "UseSelectedTarget", // 52
        "CurrentTarget",    // 53
        "TargetSystemOn/Off", // 54
        "ToggleBuficonWindow", // 55
        "BandageSelf",      // 56
        "BandageTarget",    // 57
        "ToggleGargoyleFlying" // 58
    };


    public static readonly string[] MacroSubTypeNames = new string[]
    {
        "?",                        // 0
        "NW (top)",                 // 1 - Walk group
        "N (topright)",             // 2
        "NE (right)",               // 3
        "E (bottonright)",          // 4
        "SE (bottom)",              // 5
        "S (bottomleft)",           // 6
        "SW (left)",                // 7
        "W (topleft)",              // 8
        "Configuration",            // 9 - Open/Close/Minimize/Maximize group
        "Paperdoll",                // 10
        "Status",                   // 11
        "Journal",                  // 12
        "Skills",                   // 13
        "Mage Spellbook",           // 14
        "Chat",                     // 15
        "Backpack",                 // 16
        "Overview",                 // 17
        "World Map",                // 18
        "Mail",                     // 19
        "Party Manifest",           // 20
        "Party Chat",               // 21
        "Necro Spellbook",          // 22
        "Paladin Spellbook",        // 23
        "Combat Book",              // 24
        "Bushido Spellbook",        // 25
        "Ninjitsu Spellbook",       // 26
        "Guild",                    // 27
        "Spell Weaving Spellbook",  // 28
        "Quest Log",                // 29
        "Mysticism Spellbook",      // 30
        "Racial Abilities Book",    // 31
        "Bard Spellbook",           // 32
        "Anatomy",                  // 33 - Skills group
        "Animal Lore",              // 34
        "Animal Taming",            // 35
        "Arms Lore",                // 36
        "Begging",                  // 37
        "Cartograpy",               // 38
        "Detecting Hidden",         // 39
        "Enticement",               // 40 (Discordance in newer versions)
        "Evaluating Intelligence",  // 41
        "Forensic Evaluation",      // 42
        "Hiding",                   // 43
        "Imbuing",                  // 44
        "Inscription",              // 45
        "Item Identification",      // 46
        "Meditation",               // 47
        "Peacemaking",              // 48
        "Poisoning",                // 49
        "Provocation",              // 50
        "Remove Trap",              // 51
        "Spirit Speak",             // 52
        "Stealing",                 // 53
        "Stealth",                  // 54
        "Taste Identification",     // 55
        "Tracking",                 // 56
        "Left Hand",                // 57 - Arm/Disarm group
        "Right Hand",               // 58
        "Honor",                    // 59 - Invoke Virtue group
        "Sacrifice",                // 60
        "Valor",                    // 61
        "Clumsy",                   // 62 - Cast Spell group (Magery)
        "Create Food",              // 63
        "Feeblemind",               // 64
        "Heal",                     // 65
        "Magic Arrow",              // 66
        "Night Sight",              // 67
        "Reactive Armor",           // 68
        "Weaken",                   // 69
        "Agility",                  // 70
        "Cunning",                  // 71
        "Cure",                     // 72
        "Harm",                     // 73
        "Magic Trap",               // 74
        "Magic Untrap",             // 75
        "Protection",               // 76
        "Strength",                 // 77
        "Bless",                    // 78
        "Fireball",                 // 79
        "Magic Lock",               // 80
        "Poison",                   // 81
        "Telekinesis",              // 82
        "Teleport",                 // 83
        "Unlock",                   // 84
        "Wall of Stone",            // 85
        "Arch Cure",                // 86
        "Arch Protection",          // 87
        "Curse",                    // 88
        "Fire Field",               // 89
        "Greater Heal",             // 90
        "Lightning",                // 91
        "Mana Drain",               // 92
        "Recall",                   // 93
        "Blade Spirits",            // 94
        "Dispell Field",            // 95
        "Incognito",                // 96
        "Magic Reflection",         // 97
        "Mind Blast",               // 98
        "Paralyze",                 // 99
        "Poison Field",             // 100
        "Summon Creature",          // 101
        "Dispel",                   // 102
        "Energy Bolt",              // 103
        "Explosion",                // 104
        "Invisibility",             // 105
        "Mark",                     // 106
        "Mass Curse",               // 107
        "Paralyze Field",           // 108
        "Reveal",                   // 109
        "Chain Lightning",          // 110
        "Energy Field",             // 111
        "Flame Strike",             // 112
        "Gate Travel",              // 113
        "Mana Vampire",             // 114
        "Mass Dispel",              // 115
        "Meteor Swarm",             // 116
        "Polymorph",                // 117
        "Earthquake",               // 118
        "Energy Vortex",            // 119
        "Resurrection",             // 120
        "Air Elemental",            // 121
        "Summon Daemon",            // 122
        "Earth Elemental",          // 123
        "Fire Elemental",           // 124
        "Water Elemental",          // 125
        "Hostile",                  // 126 - Select Next/Previous/Nearest group
        "Party",                    // 127
        "Follower",                 // 128
        "Object",                   // 129
        "Mobile"                    // 130
    };
}
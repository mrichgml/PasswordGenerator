namespace PasswordGenerator.Core;

/// <summary>
/// Curated word lists used by the passphrase generators.
/// </summary>
internal static class WordLists
{
    /// <summary>
    /// A short EFF-style list of common, easy-to-read words for "serious" passphrases.
    /// </summary>
    public static readonly IReadOnlyList<string> CleanWords = new[]
    {
        "anchor", "amber", "arrow", "atlas", "autumn", "banjo", "basil", "beacon", "bison",
        "blossom", "boulder", "brisk", "bubble", "cactus", "candle", "canyon", "cedar",
        "cinder", "citrus", "clover", "cobalt", "comet", "copper", "crystal", "dahlia",
        "daisy", "delta", "denim", "diamond", "dolphin", "ember", "falcon", "fern", "fjord",
        "forest", "fossil", "galaxy", "garnet", "glacier", "granite", "harbor", "harvest",
        "hazel", "horizon", "iris", "ivory", "jasper", "jungle", "juniper", "kayak", "kettle",
        "lagoon", "lantern", "lemon", "lily", "linen", "lotus", "lumber", "maple", "marble",
        "meadow", "mellow", "merlin", "meteor", "midnight", "mocha", "morning", "mosaic",
        "nebula", "nectar", "noble", "north", "ocean", "olive", "onyx", "opal", "orchid",
        "otter", "panda", "pebble", "peony", "pewter", "phoenix", "pine", "plum", "polar",
        "puma", "quartz", "quill", "quiver", "raven", "ribbon", "river", "robin", "rocket",
        "rusty", "sable", "saffron", "sage", "salmon", "satin", "scarlet", "shadow", "silver",
        "sienna", "silk", "sky", "snow", "solar", "spark", "spruce", "stellar", "stone",
        "summit", "sunset", "tangerine", "thistle", "thunder", "tiger", "topaz", "trail",
        "tropic", "tulip", "umber", "vanilla", "velvet", "violet", "vortex", "walnut",
        "willow", "winter", "wolf", "wonder", "xenon", "yarrow", "zephyr"
    };

    /// <summary>
    /// PG-13 silly adjectives. Mild toilet/childish humor, no slurs.
    /// </summary>
    public static readonly IReadOnlyList<string> NaughtyAdjectives = new[]
    {
        "smelly", "soggy", "sloppy", "stinky", "crusty", "sneaky", "fluffy", "grumpy",
        "wobbly", "drippy", "sweaty", "greasy", "moist", "naked", "saucy", "cheeky",
        "hairy", "lumpy", "spicy", "musty", "bouncy", "jiggly", "rancid", "weepy",
        "snorting", "burping", "farting", "drooling", "slurping", "yelping",
        "thicc", "chonky", "feral", "unhinged", "cursed", "haunted", "rabid",
        "swole", "yeeted", "tipsy", "wonky", "drunk", "naughty", "filthy",
        "boozy", "frumpy", "smug", "rowdy", "horny" // mild
    };

    /// <summary>
    /// PG-13 silly nouns. Toilet humor + absurd objects, no slurs.
    /// </summary>
    public static readonly IReadOnlyList<string> NaughtyNouns = new[]
    {
        "fart", "burp", "butt", "bum", "booty", "buttcheek", "armpit", "toenail",
        "earwax", "booger", "snot", "loaf", "dumpling", "meatball", "sausage",
        "pickle", "noodle", "weenie", "wiener", "biscuit", "muffin", "tater",
        "potato", "gremlin", "goblin", "trolls", "ogre", "yeti", "sasquatch",
        "ninja", "pirate", "wizard", "kraken", "gargoyle", "manatee", "platypus",
        "raccoon", "weasel", "possum", "skunk", "donkey", "llama", "alpaca",
        "narwhal", "walrus", "hippo", "warthog", "buffalo", "muskrat",
        "gandalf", "shrek", "karen", "boomer", "chad", "doofus", "yokel",
        "scoundrel", "ruffian", "hooligan", "scallywag", "lunatic",
        "diaper", "toilet", "plunger", "loogie", "wedgie", "swamp",
        "gravy", "mayo", "cheese", "spam", "tofu", "kombucha"
    };

    /// <summary>
    /// Verbs / gerunds that pair well with naughty nouns.
    /// </summary>
    public static readonly IReadOnlyList<string> NaughtyVerbs = new[]
    {
        "slapping", "tickling", "yeeting", "smooching", "wrestling", "ninja-kicking",
        "moonwalking", "twerking", "vibing", "lurking", "haunting", "snorting",
        "biting", "headbutting", "judging", "side-eyeing", "ghosting",
        "roasting", "flexing", "sniffing", "licking", "honking",
        "noogie-ing", "wedgie-ing", "boop-ing", "yelling-at", "scaring",
        "hugging", "high-fiving", "fist-bumping"
    };

    /// <summary>
    /// Filthy-but-tame interjections occasionally sprinkled in.
    /// </summary>
    public static readonly IReadOnlyList<string> NaughtyInterjections = new[]
    {
        "dang", "heck", "yikes", "oof", "bruh", "ugh", "yeet", "oops",
        "blurgh", "wack", "noice", "rip", "bonk", "ouchie"
    };

    // ---------------------------------------------------------------------
    // RUDE — R-rated. Profanity, mild crudeness. No slurs targeting people.
    // ---------------------------------------------------------------------

    /// <summary>R-rated rude adjectives. Profane but not slurs.</summary>
    public static readonly IReadOnlyList<string> RudeAdjectives = new[]
    {
        "damn", "bloody", "freaking", "frickin", "goddamn", "shitty",
        "crappy", "bullshit", "pissy", "lousy", "rotten", "trashy",
        "skanky", "gnarly", "rancid", "vile", "putrid", "nasty",
        "ratchet", "manky", "grotty", "scuzzy", "skeevy", "icky",
        "garbage", "dumpster", "cursed", "unhinged", "feral", "rabid",
        "deranged", "unholy", "godawful", "knackered", "wasted",
        "hammered", "plastered", "smashed", "wankered", "shitfaced"
    };

    /// <summary>R-rated rude nouns. Body parts + insults, no slurs.</summary>
    public static readonly IReadOnlyList<string> RudeNouns = new[]
    {
        "ass", "arse", "butt", "bum", "crap", "shit", "piss", "fart",
        "turd", "dump", "loaf", "stinker", "skidmark", "wedgie",
        "douche", "dingus", "dipshit", "dumbass", "jackass", "smartass",
        "asshat", "asshole", "bastard", "bitch", "bugger", "wanker",
        "tosser", "knob", "knobhead", "twit", "twat", "git",
        "muppet", "plonker", "numpty", "wazzock", "dolt", "donkey",
        "scumbag", "shitbag", "shitshow", "shitstorm", "clusterfuck",
        "fuckwit", "fucker", "motherfucker", "buttmunch", "buttwipe",
        "crapweasel", "shithead", "dickhead", "prick", "tool"
    };

    /// <summary>R-rated rude verbs/gerunds.</summary>
    public static readonly IReadOnlyList<string> RudeVerbs = new[]
    {
        "yeeting", "punting", "smacking", "slapping", "decking",
        "throttling", "wrecking", "obliterating", "destroying",
        "annihilating", "demolishing", "thrashing", "trashing",
        "cussing", "swearing", "ranting", "screaming", "rage-quitting",
        "shit-talking", "trash-talking", "smack-talking",
        "side-eyeing", "ghosting", "roasting", "dragging", "owning",
        "dunking-on", "clowning-on", "biting", "headbutting",
        "yelling-at", "telling-off", "flipping-off", "cussing-out"
    };

    // ---------------------------------------------------------------------
    // INAPPROPRIATE — most explicit. NSFW. No slurs targeting people.
    // ---------------------------------------------------------------------

    /// <summary>NSFW adjectives. Stronger profanity + crude descriptors.</summary>
    public static readonly IReadOnlyList<string> InappropriateAdjectives = new[]
    {
        "fucking", "freakin", "goddamn", "motherfucking", "shitting",
        "pissing", "horny", "thirsty", "slutty", "sleazy", "skanky",
        "kinky", "raunchy", "filthy", "dirty", "naughty", "lewd",
        "perverted", "deviant", "depraved", "obscene", "vulgar",
        "crude", "lascivious", "salacious", "smutty", "trashy",
        "drunk-ass", "dumb-ass", "lazy-ass", "sketchy", "shady",
        "buck-naked", "stark-naked", "balls-deep", "ass-backwards",
        "bat-shit", "bug-fuck", "fuck-all", "shit-tier"
    };

    /// <summary>NSFW nouns. Anatomy + crude insults + sex acts (consenting adults only, vibes-wise).</summary>
    public static readonly IReadOnlyList<string> InappropriateNouns = new[]
    {
        "cock", "dick", "willy", "wanger", "schlong", "wiener",
        "knob", "todger", "junk", "balls", "nuts", "ballsack",
        "boobs", "tits", "titties", "knockers", "jugs", "rack",
        "booty", "buttocks", "cheeks", "rump", "buns",
        "crotch", "groin", "loins", "naughty-bits", "nethers",
        "boner", "stiffy", "chubby", "wood", "morning-wood",
        "orgy", "threesome", "quickie", "booty-call", "hookup",
        "fap", "fapping", "wank", "wanking", "jerk-off", "circle-jerk",
        "fuckboy", "fuckgirl", "manwhore", "thot", "simp",
        "smartass", "jackass", "dumbass", "dipshit", "shithead",
        "asshole", "asshat", "douchecanoe", "douchenozzle",
        "shitstain", "shitstorm", "shitshow", "clusterfuck",
        "fuckup", "fuckery", "fuckwit", "fucknugget", "fucktrumpet",
        "cockwomble", "cockup", "twatwaffle", "buttplug",
        "skidmark", "queef", "smegma", "nutsack"
    };

    /// <summary>NSFW verbs/gerunds.</summary>
    public static readonly IReadOnlyList<string> InappropriateVerbs = new[]
    {
        "fucking", "screwing", "banging", "shagging", "boning",
        "humping", "railing", "smashing", "porking", "diddling",
        "groping", "fondling", "spanking", "twerking", "grinding",
        "tea-bagging", "twerking-on", "thirsting-after",
        "lusting-after", "perving-on", "ogling", "leering-at",
        "sexting", "thirst-trapping", "freaknik-ing",
        "edging", "yiffing", "vibing-hard", "freak-mode-engaging",
        "ass-grabbing", "butt-slapping", "cheek-clapping",
        "shitposting", "trolling", "horny-posting", "doomscrolling"
    };

    // ---------------------------------------------------------------------
    // CAVEMAN — Ugg make password. Short grunty words. SFW.
    // ---------------------------------------------------------------------

    /// <summary>Caveman "subjects": who is doing the thing. SFW.</summary>
    public static readonly IReadOnlyList<string> CavemanSubjects = new[]
    {
        "ugg", "grog", "thag", "krog", "borg", "ogg", "zog", "groot",
        "ungh", "blarg", "thrug", "morg", "gorb", "snorg", "bleb",
        "me", "you", "ug", "og", "tribe", "chief", "shaman", "elder",
        "cousin", "uncle", "baby", "wife", "mate", "dude", "bro",
        "lady", "friend", "neighbor", "stranger"
    };

    /// <summary>Caveman verbs. Grunty present tense.</summary>
    public static readonly IReadOnlyList<string> CavemanVerbs = new[]
    {
        "smash", "hit", "bash", "bonk", "whack", "thump", "clobber",
        "throw", "stomp", "kick", "punch", "club", "spear", "stab",
        "grab", "snatch", "yoink", "carry", "drag", "haul",
        "make", "build", "break", "burn", "boil", "cook", "eat",
        "chew", "gulp", "drink", "lick", "sniff", "smell",
        "see", "watch", "stare", "find", "lose", "want", "need",
        "love", "hate", "fear", "hide", "run", "walk", "jump",
        "sleep", "wake", "dream", "yell", "sing", "dance", "grunt",
        "hunt", "fish", "plant", "dig", "climb", "paint"
    };

    /// <summary>Caveman objects/nouns: the stuff in cave life.</summary>
    public static readonly IReadOnlyList<string> CavemanObjects = new[]
    {
        "rock", "stone", "boulder", "pebble", "stick", "log", "branch",
        "club", "spear", "axe", "knife", "torch", "fire", "smoke",
        "cave", "hut", "fur", "hide", "pelt", "skull", "bone",
        "tooth", "claw", "horn", "tusk", "antler", "tail",
        "berry", "root", "leaf", "mushroom", "fruit", "meat",
        "fish", "egg", "honey", "nut", "seed", "grain",
        "mammoth", "bison", "boar", "bear", "wolf", "tiger", "lion",
        "deer", "elk", "rabbit", "snake", "lizard", "bird", "fish",
        "river", "lake", "pond", "swamp", "hill", "mountain",
        "valley", "forest", "tree", "moon", "sun", "star",
        "rain", "snow", "wind", "thunder", "mud", "dirt", "sand"
    };

    /// <summary>Caveman interjections / one-word grunts.</summary>
    public static readonly IReadOnlyList<string> CavemanGrunts = new[]
    {
        "ugh", "argh", "ungh", "hngh", "yarg", "rarg", "blarg",
        "hrrm", "hng", "ook", "ook-ook", "grunt", "ow", "ouch",
        "oof", "oog", "yum", "blech", "yuck", "wow", "ooh",
        "good", "bad", "big", "small", "hot", "cold", "wet", "dry",
        "yes", "no", "maybe"
    };
}

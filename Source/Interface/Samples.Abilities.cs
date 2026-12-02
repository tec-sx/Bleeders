using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Gameplay.Tags;
using Bleeders.Interface.Hub.Character.Abilities;

namespace Bleeders.Interface;

/// <summary>The stand-in skills, perks and kinks of the character's abilities, until the game has rules for them.</summary>
public static partial class Samples
{
    private static readonly Tag Perception = new("Attribute.Skill.Perception");

    private static readonly Tag Stealth = new("Attribute.Skill.Stealth");

    private static readonly Tag Charisma = new("Attribute.Skill.Charisma");

    /// <summary>The three skills, whose levels are the fox's attributes.</summary>
    public static IReadOnlyList<SkillSample> Skills { get; } =
    [
        new(Perception, Text("Skill.Perception.GrowsBy", "Scanning, picking locks, spotting what is hidden", "What makes Perception grow."), new Tag("Experience.Perception")),
        new(Stealth, Text("Skill.Stealth.GrowsBy", "Passing unseen, taking unnoticed", "What makes Stealth grow."), new Tag("Experience.Stealth")),
        new(Charisma, Text("Skill.Charisma.GrowsBy", "Talking people round, drinking with them", "What makes Charisma grow."), new Tag("Experience.Charisma")),
    ];

    /// <summary>Six perks for each skill: one in tier I, two in tier II under it, three in tier III, the middle one under both of II.</summary>
    public static IReadOnlyList<PerkSample> Perks { get; } =
    [
        Perk("KeenEye", Perception, 1, "Awareness", [], "Keen eye", "Nothing in a room escapes you for long.", "+1 to Perception checks on what is hidden"),
        Perk("CloseLook", Perception, 2, "Magnifier", ["KeenEye"], "Close look", "A second look finds what the first one missed.", "Scans take half as long"),
        Perk(
            "ReadTheRoom",
            Perception,
            2,
            "Vision",
            ["KeenEye"],
            "Read the room",
            "Before anyone notices you, you already know who is watching whom.",
            "+1 to Perception checks on people",
            "Scan mode shows where people look"),
        Perk("SixthSense", Perception, 3, "Radar", ["CloseLook"], "Sixth sense", "You feel a step behind a wall before you hear it.", "Hears who moves behind walls"),
        Perk(
            "SecondSight",
            Perception,
            3,
            "CyberEye",
            ["CloseLook", "ReadTheRoom"],
            "Second sight",
            "Things remember who touched them, and so do you.",
            "Scans show the last hand that touched a thing"),
        Perk("CatsEyes", Perception, 3, "NightVision", ["ReadTheRoom"], "Cat's eyes", "Dark rooms are only dim to you.", "Sees in the dark as at dusk"),
        Perk("SoftStep", Stealth, 1, "Footprint", [], "Soft step", "Boards do not creak under you.", "Footsteps make half the noise"),
        Perk("Faceless", Stealth, 2, "Hood", ["SoftStep"], "Faceless", "People forget your face by the next street.", "Witnesses forget you sooner"),
        Perk("LightTouch", Stealth, 2, "Snatch", ["SoftStep"], "Light touch", "Pockets open for you as doors do for others.", "+1 to Stealth checks on taking"),
        Perk("Ghost", Stealth, 3, "Invisible", ["Faceless"], "Ghost", "Standing still in the dark, you are not there.", "Unseen while still in the dark"),
        Perk(
            "SmokeAndGone",
            Stealth,
            3,
            "SmokeBomb",
            ["Faceless", "LightTouch"],
            "Smoke and gone",
            "A moment's cover is all you need.",
            "Slips away from whoever saw you take"),
        Perk("CleanHands", Stealth, 3, "Robber", ["LightTouch"], "Clean hands", "What you take is never missed.", "Thefts go unnoticed"),
        Perk("SilverTongue", Charisma, 1, "Lips", [], "Silver tongue", "Words come easily, and people believe them.", "+1 to Charisma checks in conversation"),
        Perk("SmallTalk", Charisma, 2, "Talk", ["SilverTongue"], "Small talk", "There is always one more question before people tire of you.", "One more question in every conversation"),
        Perk("FirmHandshake", Charisma, 2, "Hands", ["SilverTongue"], "Firm handshake", "A deal with you feels like a favour.", "Prices drop by a tenth"),
        Perk("StraightFace", Charisma, 3, "Liar", ["SmallTalk"], "Straight face", "Your lies hold up under a second look.", "Lies are believed twice"),
        Perk(
            "CrowdPleaser",
            Charisma,
            3,
            "Megaphone",
            ["SmallTalk", "FirmHandshake"],
            "Crowd pleaser",
            "One word from you can turn a room.",
            "Speaks to everyone in a room at once"),
        Perk("HoldsCourt", Charisma, 3, "Crown", ["FirmHandshake"], "Holds court", "People come to you with what they know.", "Rumours find you first"),
    ];

    /// <summary>Four kinks the fox can pick up.</summary>
    public static IReadOnlyList<KinkSample> Kinks { get; } =
    [
        Kink(
            "Barfly",
            "Stein",
            "Barfly",
            "You think better with a glass in your hand. Without one, less so.",
            "+1 Charisma while drunk",
            "-1 Perception while sober",
            "Drinking in two more places",
            "Drinking every night",
            holdsAfter: 3),
        Kink(
            "NightOwl",
            "Owl",
            "Night owl",
            "The street after dark is yours. Mornings belong to someone else.",
            "+1 Perception from dusk to dawn",
            "-1 Stealth before noon",
            "Seeing three more dawns awake",
            "Staying up past midnight",
            holdsAfter: 3),
        Kink(
            "LightFingers",
            "Snatch",
            "Light fingers",
            "Things find their way into your pockets.",
            "+1 Stealth when taking",
            "-1 Charisma when searched",
            "Taking three more things you do not need",
            "Taking what you do not need",
            holdsAfter: 5),
        Kink(
            "Gambler",
            "Poker",
            "Gambler",
            "Every choice is a bet, and you like the odds.",
            "A failed check can be rolled again, once a day",
            "Money slips away",
            "Winning three more games",
            "Leaving it to the dice",
            holdsAfter: 3),
    ];

    private static IEnumerable<LocalizedText> AbilitySampleTexts()
    {
        foreach (SkillSample skill in Skills)
        {
            yield return skill.GrowsBy;
        }

        foreach (PerkSample perk in Perks)
        {
            yield return perk.Name;
            yield return perk.Description;
            foreach (LocalizedText line in perk.Gives)
            {
                yield return line;
            }
        }

        foreach (KinkSample kink in Kinks)
        {
            yield return kink.Name;
            yield return kink.Description;
            yield return kink.Gain;
            yield return kink.Price;
            yield return kink.DeepensBy;
            yield return kink.Habit;
        }
    }

    private static PerkSample Perk(string id, Tag skill, int tier, string picture, string[] needs, string name, string description, params string[] gives)
    {
        string key = "Sample.Perk." + id;
        string skillName = skill.Name[(skill.Name.LastIndexOf('.') + 1)..];
        LocalizedText[] lines = new LocalizedText[gives.Length];
        for (int index = 0; index < gives.Length; index++)
        {
            lines[index] = new LocalizedText($"{key}.Gives{index + 1}", gives[index], $"What the stand-in {skillName} perk {name} gives.");
        }

        Tag[] needed = [.. needs.Select(need => new Tag("Perk." + need))];
        LocalizedText shownName = new(key + ".Name", name, $"The name of a stand-in {skillName} perk.");
        LocalizedText shownDescription = new(key + ".Description", description, $"What the stand-in {skillName} perk {name} is.");
        return new PerkSample(new Tag("Perk." + id), skill, tier, picture, shownName, shownDescription, lines, needed);
    }

    private static KinkSample Kink(
        string id,
        string picture,
        string name,
        string description,
        string gain,
        string price,
        string deepensBy,
        string habit,
        int holdsAfter)
    {
        string key = "Sample.Kink." + id;
        return new KinkSample(
            new Tag("Kink." + id),
            picture,
            new LocalizedText(key + ".Name", name, "The name of a stand-in kink."),
            new LocalizedText(key + ".Description", description, $"What the stand-in kink {name} is."),
            new LocalizedText(key + ".Gain", gain, $"What the stand-in kink {name} gives."),
            new LocalizedText(key + ".Price", price, $"What the stand-in kink {name} costs."),
            new LocalizedText(key + ".DeepensBy", deepensBy, $"What makes the stand-in kink {name} deepen."),
            new LocalizedText(key + ".Habit", habit, $"The habit that becomes the stand-in kink {name}."),
            holdsAfter,
            DeepensAfter: 3);
    }

    private static LocalizedText Text(string key, string text, string note) => new("Sample." + key, text, note);
}

using FlickerVoid.Engine.Audio.Music;
using FlickerVoid.Engine.Audio.Sounds;
using Bleeders.Interface.Hub;
using Bleeders.Interface.Hub.Character;
using Bleeders.Interface.Hub.Inventory;
using Bleeders.Interface.Hub.Journal;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Tests.Hub;

public sealed class HubViewModelTests : IDisposable
{
    private readonly HubViewModelTestsBuilder _builder = new();

    public void Dispose() => _builder.Dispose();

    [Fact]
    public void OpensOnTheInventorysItemsAndStepsThroughThePagesInARing()
    {
        HubViewModel hub = _builder.Build();

        hub.Open();

        hub.IsOpen.Should().BeTrue();
        hub.Pages.Select(page => page.Title).Should().Equal("Inventory", "Character", "Journal");
        hub.Root.Leaf.Content.Should().BeSameAs(hub.Items);
        hub.Items.IsShown.Should().BeTrue();
        hub.PreviousPage();
        hub.Root.Selected.Should().BeSameAs(hub.Pages[2]);
        hub.NextPage();
        hub.NextPage();
        hub.Root.Selected.Should().BeSameAs(hub.Pages[1]);
        hub.Pages[1].IsSelected.Should().BeTrue();
        hub.Pages[0].IsSelected.Should().BeFalse();
        hub.Items.IsShown.Should().BeFalse();
        hub.Identity.IsShown.Should().BeTrue();
    }

    [Fact]
    public void ReopensWhereItWasLeftAndShowsNothingWhileClosed()
    {
        HubViewModel hub = _builder.Build();
        hub.Open();
        hub.NextPage();
        hub.SelectSection(2);

        hub.Close();
        bool shownClosed = hub.Memory.IsShown;
        hub.Open();

        shownClosed.Should().BeFalse("a closed hub shows nothing");
        hub.Memory.IsShown.Should().BeTrue();
        hub.Path.Should().Be("BLEEDERS  /  CHARACTER  /  MEMORY");
    }

    [Fact]
    public void KeepsCraftingClosedUntilItHasRules()
    {
        HubViewModel hub = _builder.Build();

        hub.Open();
        hub.PreviousPage();

        hub.Pages[0].Children.Select(section => section.Title).Should().Equal("ITEMS", "CRAFTING", "GEAR");
        hub.Pages[0].Children[1].IsEnabled.Should().BeFalse();
        hub.Pages[2].Children.Should().OnlyContain(section => section.IsEnabled);
        hub.Pages[2].Selected!.Content.Should().BeSameAs(hub.Diary, "the journal opens on its first section");
    }

    [Fact]
    public void ShowsTheCarriedStacksInCellsUpToTheCapacity()
    {
        HubViewModel hub = _builder.Build();

        hub.Open();

        ItemsViewModel items = hub.Items;
        items.Cells.Should().HaveCount(6);
        items.Cells[0].Name.Should().Be("Mug of ale");
        items.Cells[0].Picture.Should().Be("Stein");
        items.Cells[0].Quantity.Should().Be("2");
        items.Cells[1].Name.Should().Be("Flat cap");
        items.Cells[1].Quantity.Should().BeEmpty();
        items.Cells[2].IsEmpty.Should().BeTrue();
        items.Weight.Should().Be("1.3 / 20 kg");
        items.Money.Should().Be("12");
    }

    [Fact]
    public void DescribesTheChosenStackAndUsesItKeepingTheCells()
    {
        HubViewModel hub = _builder.Build();
        hub.Open();
        ItemsViewModel items = hub.Items;
        InventoryCellViewModel first = items.Cells[0];

        first.IsSelected = true;

        items.Selected.Should().BeSameAs(first);
        items.SelectedName.Should().Be("MUG OF ALE");
        items.SelectedPicture.Should().Be("Stein");
        items.SelectedCategory.Should().Be("DRINK");
        items.SelectedDescription.Should().Be("Dark and strong.");
        items.SelectedWeight.Should().Be("0.5 kg each, 1 kg");
        items.SelectedWorth.Should().Be("2 each");
        items.SelectedDoes.Should().Be("Intoxication +30, Drunk");
        items.UseLabel.Should().Be("DRINK");
        items.CanUse.Should().BeTrue();
        items.CanWear.Should().BeFalse();
        items.UseCommand.Execute(null);
        _builder.Game.Events.Dispatch();
        items.Cells[0].Should().BeSameAs(first, "the cell with the focus keeps it");
        first.Stack!.Quantity.Should().Be(1);
        items.Selected.Should().BeSameAs(first);
        items.SelectedWeight.Should().Be("0.5 kg");
        items.SelectedWorth.Should().Be("2");
    }

    [Fact]
    public void TheCellInFocusIsTheOneChosenAndItsActionWearsWhatCantBeUsed()
    {
        HubViewModel hub = _builder.Build();
        hub.Open();
        ItemsViewModel items = hub.Items;

        items.Focused = items.Cells[1];
        string chosen = items.SelectedName;
        items.Cells[1].ActCommand.Execute(null);
        _builder.Game.Events.Dispatch();

        chosen.Should().Be("FLAT CAP");
        items.SelectedWorth.Should().BeEmpty("it has no worth");
        items.SelectedDoes.Should().BeEmpty();
        items.Cells[1].IsWorn.Should().BeTrue("a cap's action wears it, as it can't be used");
        items.Focused = items.Cells[3];
        items.Selected.Should().BeSameAs(items.Cells[1], "an empty cell is not chosen");
    }

    [Fact]
    public void ChoosingAnotherCellUnchecksTheOneBefore()
    {
        HubViewModel hub = _builder.Build();
        hub.Open();
        ItemsViewModel items = hub.Items;
        items.Cells[0].IsSelected = true;

        items.Cells[1].SelectCommand.Execute(null);

        items.Cells[0].IsSelected.Should().BeFalse();
        items.Selected.Should().BeSameAs(items.Cells[1]);
        items.SelectedName.Should().Be("FLAT CAP");
    }

    [Fact]
    public void WearsTheChosenStackAndTakesItOff()
    {
        HubViewModel hub = _builder.Build();
        hub.Open();
        ItemsViewModel items = hub.Items;
        items.Cells[1].IsSelected = true;

        items.WearLabel.Should().Be("WEAR");
        items.ToggleWornCommand.Execute(null);
        _builder.Game.Events.Dispatch();
        bool worn = items.Cells[1].IsWorn;
        string label = items.WearLabel;
        items.ToggleWornCommand.Execute(null);
        _builder.Game.Events.Dispatch();

        worn.Should().BeTrue();
        label.Should().Be("TAKE OFF");
        items.Cells[1].IsWorn.Should().BeFalse();
    }

    [Fact]
    public void ListsTheOutfitSlotsThreeASideOfTheStage()
    {
        HubViewModel hub = _builder.Build();
        hub.Open();

        hub.SelectSection(2);

        GearViewModel gear = hub.Gear;
        gear.LeftSlots.Select(slot => slot.Label).Should().Equal("Head", "Upper Body", "Coat");
        gear.RightSlots.Select(slot => slot.Label).Should().Equal("Lower Body", "Shoes", "Storage");
    }

    [Fact]
    public void ChoosingASlotListsWhatItCanTakeWearsItAndTakesItOff()
    {
        HubViewModel hub = _builder.Build();
        hub.Open();
        hub.SelectSection(2);
        GearViewModel gear = hub.Gear;

        gear.Slots[0].SelectCommand.Execute(null);
        IReadOnlyList<string> fitting = [.. gear.Fitting.Select(item => item.Name)];
        string fittingPicture = gear.Fitting[0].Picture;
        gear.Fitting[0].WearCommand.Execute(null);
        _builder.Game.Events.Dispatch();
        string worn = gear.Slots[0].ItemName;
        string wornPicture = gear.Slots[0].ItemPicture;
        bool canTakeOff = gear.CanTakeOff;
        gear.TakeOffCommand.Execute(null);
        _builder.Game.Events.Dispatch();

        fitting.Should().Equal("Flat cap");
        fittingPicture.Should().Be("Cap");
        gear.ChosenSlot.Should().Be("Head");
        worn.Should().Be("Flat cap");
        wornPicture.Should().Be("Cap");
        canTakeOff.Should().BeTrue();
        gear.Slots[0].ItemName.Should().BeEmpty();
        gear.Slots[0].ItemPicture.Should().BeEmpty();
        gear.Slots[0].IsSelected.Should().BeTrue();
        gear.Slots[1].IsSelected.Should().BeFalse();
    }

    [Fact]
    public void ShowsWhoTheProtagonistIsAndItsBodyInItsIdentity()
    {
        HubViewModel hub = _builder.Build();
        hub.Open();

        hub.NextPage();

        IdentityViewModel identity = hub.Identity;
        identity.Name.Should().Be("FOX");
        identity.Vitals.Select(vital => vital.Name).Should().Equal(["HEALTH", "INTOXICATION"], "the skills are for the abilities to show");
        identity.Vitals[0].Value.Should().Be("100 / 100");
        identity.Vitals[0].Fill.Should().Be(1);
        identity.Vitals[1].Value.Should().Be("0 / 100");
        identity.Vitals[1].Fill.Should().Be(0);
        identity.Effects.Should().BeEmpty();
    }

    [Fact]
    public void ShowsTheEffectsOnTheProtagonistWithWhatEachChanges()
    {
        HubViewModel hub = _builder.Build();
        hub.Open();
        hub.Items.Cells[0].IsSelected = true;
        hub.Items.UseCommand.Execute(null);
        _builder.Game.Events.Dispatch();

        hub.NextPage();

        IdentityViewModel identity = hub.Identity;
        identity.Vitals[1].Value.Should().Be("30 / 100");
        identity.Vitals[1].Fill.Should().BeApproximately(0.3, 0.001);
        identity.Effects.Should().ContainSingle();
        EffectViewModel drunk = identity.Effects[0];
        drunk.Name.Should().Be("DRUNK");
        drunk.Description.Should().Be("Bold and loud.");
        drunk.Changes.Select(change => change.Text).Should().Equal("Stealth -2", "Charisma +1");
        drunk.Changes.Select(change => change.IsGain).Should().Equal(false, true);
    }

    [Fact]
    public void ShowsWhatTheProtagonistCanDoAndWhatItLacksForIt()
    {
        HubViewModel hub = _builder.Build();
        hub.Open();
        hub.NextPage();
        CanDoViewModel pickLock = hub.Identity.Abilities.Single();
        bool readyWithout = pickLock.IsReady;
        string statusWithout = pickLock.Status;

        _builder.Give("Items/Lockpick.fvdata");

        pickLock = hub.Identity.Abilities.Single();
        pickLock.Name.Should().Be("PICK LOCK");
        pickLock.Description.Should().Be("Opens a lock without its key.");
        readyWithout.Should().BeFalse();
        statusWithout.Should().Be("I need a lockpick.");
        pickLock.IsReady.Should().BeTrue("a lockpick was given while the identity showed");
        pickLock.Status.Should().Be("READY");
    }

    [Fact]
    public void ListsQuestsInTheJournalAndKnowledgeInMemory()
    {
        HubViewModel hub = _builder.Build();
        _builder.StartQuest("Quest.Cellar");
        _builder.Learn("Knowledge.Cellar");
        hub.Open();

        hub.PreviousPage();
        hub.SelectSection(2);
        bool questsShown = hub.Quests.IsShown;
        hub.PreviousPage();
        hub.SelectSection(2);

        questsShown.Should().BeTrue();
        hub.Memory.IsShown.Should().BeTrue();
        hub.Quests.ActiveQuests.Select(quest => quest.IsShown).Should().Equal(true, false, false);
        hub.Quests.ActiveQuests[0].Name.Should().Be("The cellar key");
        hub.Quests.ActiveQuests[0].Objectives.Should().Equal("Find the cellar key");
        hub.Quests.HasNoActive.Should().BeFalse();
        hub.Quests.HasNoFinished.Should().BeTrue();
        hub.Quests.ActivePages.HasPages.Should().BeFalse();
        hub.Memory.Knowledge.Count(topic => topic.IsShown).Should().Be(1);
        hub.Memory.Knowledge[0].Name.Should().Be("The cellar");
        hub.Memory.Knowledge[0].Description.Should().Be("Locked since spring.");
        hub.Memory.IsEmpty.Should().BeFalse();
    }

    [Fact]
    public void ShowsTheTrackedQuestFirstAndMarked()
    {
        _builder.WithFile("Quests/Room.fvdata", """
            { "type": "quest", "id": "Quest.Room", "display": { "name": { "key": "Test.ARoom", "text": "A room for the night" } }, "objectives": [] }
            """);
        HubViewModel hub = _builder.Build();
        _builder.StartQuest("Quest.Cellar");
        _builder.StartQuest("Quest.Room");
        hub.Open();

        hub.PreviousPage();
        hub.SelectSection(2);

        QuestsViewModel quests = hub.Quests;
        quests.ActiveQuests.Take(2).Select(quest => quest.Name).Should().Equal("A room for the night", "The cellar key");
        quests.ActiveQuests.Select(quest => quest.IsTracked).Should().Equal([true, false, false], "the quest changed last is the one tracked");
    }

    [Fact]
    public void PagesWhatTheProtagonistKnowsSixTopicsAPage()
    {
        for (int topic = 1; topic <= 7; topic++)
        {
            _builder.WithFile($"Knowledge/Topic{topic}.fvdata", $$"""
                { "type": "knowledge", "id": "Knowledge.Topic{{topic}}", "display": { "name": { "key": "Test.Topic{{topic}}", "text": "Topic {{topic}}" } } }
                """);
        }

        HubViewModel hub = _builder.Build();
        for (int topic = 1; topic <= 7; topic++)
        {
            _builder.Learn($"Knowledge.Topic{topic}");
        }

        hub.Open();
        hub.NextPage();
        hub.SelectSection(2);
        MemoryViewModel memory = hub.Memory;
        int firstPage = memory.Knowledge.Count(topic => topic.IsShown);
        string firstText = memory.Pages.Text;

        memory.Pages.NextCommand.Execute(null);

        firstPage.Should().Be(6);
        firstText.Should().Be("1  /  2");
        memory.Pages.Text.Should().Be("2  /  2");
        memory.Knowledge.Select(topic => topic.IsShown).Should().Equal(true, false, false, false, false, false);
    }

    [Fact]
    public void ShowsTheDiaryAsTheJournalOpens()
    {
        HubViewModel hub = _builder.Build();
        hub.Open();

        hub.PreviousPage();

        hub.Diary.IsShown.Should().BeTrue();
        hub.Diary.Entries[0].IsShown.Should().BeTrue("the diary has stand-in entries until the game writes it");
        hub.Path.Should().Be("BLEEDERS  /  JOURNAL  /  DIARY");
    }

    [Fact]
    public void ShowsItsTextsInTheChosenLanguageAndFollowsWhenItChanges()
    {
        _builder.WithFile("Localization/Polish.fvstrings", """
            { "culture": "pl", "texts": {
                "Hub.Inventory": { "text": "Ekwipunek" },
                "Hub.Inventory.Weight": { "text": "WAGA" },
                "Test.MugOfAle": { "text": "Kufel piwa" } } }
            """);
        HubViewModel hub = _builder.Build();
        hub.Open();

        _builder.Game.Localization.Culture.TrySet("pl");

        hub.Pages[0].Title.Should().Be("Ekwipunek");
        hub.Pages[1].Title.Should().Be("Character");
        hub.Path.Should().Be("BLEEDERS  /  EKWIPUNEK  /  ITEMS");
        hub.Items.Labels.Weight.Should().Be("WAGA");
        hub.Items.Cells[0].Name.Should().Be("Kufel piwa");
        _builder.Game.Localization.Culture.TrySet("");
        hub.Items.Cells[0].Name.Should().Be("Mug of ale");
        hub.Pages[0].Title.Should().Be("Inventory");
    }

    [Fact]
    public void PausesTheGameAndHoldsItsContextWhileOpen()
    {
        HubViewModel hub = _builder.Build();

        hub.Open();
        bool paused = _builder.Game.IsPaused;
        hub.Close();

        paused.Should().BeTrue();
        _builder.Game.IsPaused.Should().BeFalse();
        hub.InputContext.Should().Be(MenuInput.HubContext);
    }

    [Fact]
    public void PlaysItsSongOverTheMusicWhileOpen()
    {
        HubViewModel hub = _builder.Build();
        IMusicPlayer music = _builder.Game.Services.GetService<IMusicPlayer>()!;

        hub.Toggle();
        string? open = music.GetCurrent();
        hub.Toggle();

        open.Should().Be(HubViewModel.Music);
        music.GetCurrent().Should().BeNull();
    }

    [Fact]
    public void HoldsTheHubOpenMixStateWhileOpen()
    {
        HubViewModel hub = _builder.Build();
        AudioSystem audio = _builder.Game.Services.GetService<AudioSystem>()!;

        hub.Toggle();
        _builder.Game.Tick(TimeSpan.FromSeconds(1));
        float open = audio.GetMixWeight("Hub open");
        hub.Toggle();
        _builder.Game.Tick(TimeSpan.FromSeconds(1));

        open.Should().BeGreaterThan(0);
        audio.GetMixWeight("Hub open").Should().BeLessThan(open);
    }
}

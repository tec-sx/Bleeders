using FlickerVoid.Engine.Audio.Music;
using FlickerVoid.Engine.Audio.Sounds;
using Bleeders.Interface.Hub;
using Bleeders.Interface.Hub.Inventory;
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
    public void KeepsTheSectionsWithoutRulesClosedForNow()
    {
        HubViewModel hub = _builder.Build();

        hub.Open();
        hub.PreviousPage();

        hub.Pages[0].Children.Select(section => section.Title).Should().Equal("ITEMS", "CRAFTING", "GEAR");
        hub.Pages[0].Children[1].IsEnabled.Should().BeFalse();
        hub.Pages[2].Children[0].IsEnabled.Should().BeFalse();
        hub.Pages[2].Selected!.Content.Should().BeSameAs(hub.Map, "the journal opens on the first section it can");
    }

    [Fact]
    public void ShowsTheCarriedStacksInCellsUpToTheCapacity()
    {
        HubViewModel hub = _builder.Build();

        hub.Open();

        ItemsViewModel items = hub.Items;
        items.Cells.Should().HaveCount(6);
        items.Cells[0].Name.Should().Be("Mug of ale");
        items.Cells[0].Quantity.Should().Be("2");
        items.Cells[1].Name.Should().Be("Flat cap");
        items.Cells[1].Quantity.Should().BeEmpty();
        items.Cells[2].IsEmpty.Should().BeTrue();
        items.Weight.Should().Be("1.5 / 20 kg");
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
        items.SelectedName.Should().Be("Mug of ale");
        items.SelectedDescription.Should().Be("Dark and strong.");
        items.CanUse.Should().BeTrue();
        items.CanWear.Should().BeFalse();
        items.UseCommand.Execute(null);
        _builder.Game.Events.Dispatch();
        items.Cells[0].Should().BeSameAs(first, "the cell with the focus keeps it");
        first.Stack!.Quantity.Should().Be(1);
        items.Selected.Should().BeSameAs(first);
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
        items.SelectedName.Should().Be("Flat cap");
    }

    [Fact]
    public void WearsTheChosenStackAndTakesItOff()
    {
        HubViewModel hub = _builder.Build();
        hub.Open();
        ItemsViewModel items = hub.Items;
        items.Cells[1].IsSelected = true;

        items.WearLabel.Should().Be("Wear");
        items.ToggleWornCommand.Execute(null);
        _builder.Game.Events.Dispatch();
        bool worn = items.Cells[1].IsWorn;
        string label = items.WearLabel;
        items.ToggleWornCommand.Execute(null);
        _builder.Game.Events.Dispatch();

        worn.Should().BeTrue();
        label.Should().Be("Take off");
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
        gear.Fitting[0].WearCommand.Execute(null);
        _builder.Game.Events.Dispatch();
        string worn = gear.Slots[0].ItemName;
        bool canTakeOff = gear.CanTakeOff;
        gear.TakeOffCommand.Execute(null);
        _builder.Game.Events.Dispatch();

        fitting.Should().Equal("Flat cap");
        gear.ChosenSlot.Should().Be("Head");
        worn.Should().Be("Flat cap");
        canTakeOff.Should().BeTrue();
        gear.Slots[0].ItemName.Should().BeEmpty();
        gear.Slots[0].IsSelected.Should().BeTrue();
        gear.Slots[1].IsSelected.Should().BeFalse();
    }

    [Fact]
    public void ShowsTheProtagonistsAttributesInItsIdentity()
    {
        HubViewModel hub = _builder.Build();
        hub.Open();

        hub.NextPage();

        hub.Identity.Attributes.Select(attribute => attribute.Name).Should().Equal("Stealth", "Health");
        hub.Identity.Attributes[0].Value.Should().Be("4");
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
        hub.Quests.ActiveQuests.Should().ContainSingle();
        hub.Quests.ActiveQuests[0].Name.Should().Be("The cellar key");
        hub.Quests.ActiveQuests[0].Objectives.Should().Equal("Find the cellar key");
        hub.Memory.Knowledge.Should().ContainSingle();
        hub.Memory.Knowledge[0].Name.Should().Be("The cellar");
        hub.Memory.Knowledge[0].Description.Should().Be("Locked since spring.");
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

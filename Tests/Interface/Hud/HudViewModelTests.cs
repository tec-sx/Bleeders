using Arch.Core;

using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Story.Quests;
using Bleeders.Interface.Hud;
using Bleeders.Interface.Hud.Character;
using Bleeders.Interface.Hud.Conversations;
using Bleeders.Interface.Hud.Notifications;
using Bleeders.Interface.Hud.Prompts;

using Silk.NET.Input;

namespace Bleeders.Interface.Tests.Hud;

public sealed class HudViewModelTests : IDisposable
{
    private readonly HudViewModelTestsBuilder _builder = new();

    public void Dispose() => _builder.Dispose();

    [Fact]
    public void ShowsTheProtagonistsBodyInTheCharacterPanelTheFirstMeterTheMainOne()
    {
        HudViewModel hud = _builder.Build();

        hud.Update(0, Entity.Null);

        CharacterPanelViewModel character = hud.Character;
        character.IsVisible.Should().BeTrue();
        character.Picture.Should().Be("Fox", "the protagonist's picture is named after the character it speaks as");
        character.Meters.Select(meter => meter.Name).Should().Equal(["HEALTH", "INTOXICATION"], "skills show among the abilities");
        character.Meters.Select(meter => meter.Value).Should().Equal("80", "30");
        character.Meters[0].Fill.Should().BeApproximately(0.8, 0.001);
        character.Meters.Select(meter => meter.IsMain).Should().Equal(true, false);
        character.Effects.Should().BeEmpty();
    }

    [Fact]
    public void ShowsUpToThreeEffectsOnTheProtagonist()
    {
        HudViewModel hud = _builder.Build();
        hud.Update(0, Entity.Null);

        _builder.Apply("Drunk");
        string[] one = [.. hud.Character.Effects];
        _builder.Apply("Tired");
        _builder.Apply("Wet");
        _builder.Apply("Lucky");

        one.Should().Equal("DRUNK");
        hud.Character.Effects.Should().Equal(["TIRED", "WET", "LUCKY"], "the latest three show, in the order they came");
    }

    [Fact]
    public void ShowsTheTrackedQuestWithItsObjective()
    {
        HudViewModel hud = _builder.WithQuests(1).Build();

        _builder.StartQuest("Quest.Extra1");
        _builder.StartQuest("Quest.Cellar");

        NotificationAreaViewModel notifications = hud.Notifications;
        notifications.HasTracked.Should().BeTrue();
        notifications.TrackedName.Should().Be("THE CELLAR KEY", "the quest changed last is the one tracked");
        notifications.TrackedObjective.Should().Be("Find the cellar key");
    }

    [Fact]
    public void TracksNothingWhenNoQuestIsActive()
    {
        HudViewModel hud = _builder.Build();
        _builder.StartQuest("Quest.Cellar");

        _builder.Quests.SetState(new Tag("Quest.Cellar"), QuestState.Completed);
        _builder.Game.Events.Dispatch();

        hud.Notifications.HasTracked.Should().BeFalse();
        hud.Tracker.Quests.Should().BeEmpty();
    }

    [Fact]
    public void NotesTheItemsTakenAndTheQuestsStartedUpdatedAndDone()
    {
        HudViewModel hud = _builder.Build();

        _builder.StartQuest("Quest.Cellar");
        _builder.Give("Items/CellarKey.fvdata");
        _builder.SetFact("Has.Key", 1);
        string[] notes = [.. hud.Notifications.Notes.Select(note => note.Text + " " + note.Verb)];
        _builder.Quests.Complete(new Tag("Quest.Cellar"));
        _builder.Game.Events.Dispatch();

        notes.Should().Equal("The cellar key NEW", "Cellar key TAKEN", "The cellar key UPDATED");
        hud.Notifications.Notes.Select(note => note.Kind).Should().Equal(NoteKind.Item, NoteKind.Quest, NoteKind.Quest);
        hud.Notifications.Notes[^1].Verb.Should().Be("DONE", "only the latest three notes show");
        hud.Notifications.Notes[0].Picture.Should().Be("Key");
    }

    [Fact]
    public void NotesHowManyOfAnItemWereTaken()
    {
        HudViewModel hud = _builder.Build();

        _builder.Give("Items/Ale.fvdata", 2);

        hud.Notifications.Notes.Should().ContainSingle();
        hud.Notifications.Notes[0].Text.Should().Be("Mug of ale  x2");
        hud.Notifications.Notes[0].Picture.Should().BeEmpty();
    }

    [Fact]
    public void LetsEachNoteGoAfterAWhileOnlyWhileTheHudShows()
    {
        HudViewModel hud = _builder.Build();
        _builder.Give("Items/Ale.fvdata");
        hud.Update(NotificationAreaViewModel.NoteSeconds - 1, Entity.Null);
        _builder.Give("Items/CellarKey.fvdata");

        hud.Update(10, Entity.Null, shown: false);
        int whileHidden = hud.Notifications.Notes.Count;
        hud.Update(1, Entity.Null);

        whileHidden.Should().Be(2, "notes wait while a menu hides the HUD");
        hud.Notifications.Notes.Select(note => note.Text).Should().Equal("Cellar key");
    }

    [Fact]
    public void NotesASaveWrittenAndNothingALoadPutsBack()
    {
        HudViewModel hud = _builder.WithSaves().Build();
        _builder.StartQuest("Quest.Cellar");
        _builder.Save("Save1");
        string saved = hud.Notifications.Notes[^1].Text + " " + hud.Notifications.Notes[^1].Verb;
        _builder.SetFact("Has.Key", 1);

        _builder.Load("Save1");

        saved.Should().Be("The game SAVED");
        hud.Notifications.Notes.Should().BeEmpty("a load starts the notes anew, and the quests it puts back are no news");
    }

    [Fact]
    public void PromptsTheTargetsNameKindAndOffersWithTheirKeys()
    {
        HudViewModel hud = _builder.Build();

        hud.Update(0, _builder.Innkeeper);

        hud.Actions.IsPointing.Should().BeTrue();
        InteractionPromptViewModel prompt = hud.Actions.Prompt;
        prompt.Title.Should().Be("INNKEEPER");
        prompt.Kind.Should().Be("PERSON");
        PromptOfferViewModel talk = prompt.Offers.Should().ContainSingle().Subject;
        talk.Name.Should().Be("TALK");
        talk.Keys.Should().Equal("MOUSE LEFT");
        hud.Actions.HubHint!.Keys.Should().Equal("TAB");
        hud.Actions.HubHint.Label.Should().Be("HUB");
    }

    [Fact]
    public void TheHintsShowTheKeysThePlayerBinds()
    {
        HudViewModel hud = _builder.Build();
        hud.Update(0, _builder.Innkeeper);

        _builder.Bind(new Tag("Input.Use"), new InputBinding { Button = MouseButton.Right });
        _builder.Bind(new Tag("Input.Hub"), new InputBinding { Key = Key.H });
        _builder.Bind(new Tag("Input.Back"), new InputBinding { Key = Key.Backspace });
        hud.Update(0, _builder.Innkeeper);

        hud.Actions.HubHint!.Keys.Should().Equal("H");
        hud.Actions.Dialogue.LeaveHint!.Keys.Should().Equal("BACKSPACE");
        hud.Actions.Prompt.Offers.Should().ContainSingle().Which.Keys.Should().Equal("MOUSE RIGHT");
    }

    [Fact]
    public void HidesThePromptAwayFromInteractablesAndDuringConversations()
    {
        HudViewModel hud = _builder.Build();
        hud.Update(0, _builder.Innkeeper);

        hud.Update(0, Entity.Null);
        bool away = hud.Actions.IsPointing;
        _builder.Talk();
        hud.Update(0, _builder.Innkeeper);

        away.Should().BeFalse();
        hud.Actions.IsPointing.Should().BeFalse();
        hud.Actions.IsTalking.Should().BeTrue();
    }

    [Fact]
    public void ShowsTheConversationsSpeakerLineAndTheKeysToMoveOnAndLeave()
    {
        HudViewModel hud = _builder.Build();

        _builder.Talk();

        DialogueBoxViewModel dialogue = hud.Actions.Dialogue;
        dialogue.IsOpen.Should().BeTrue();
        dialogue.Speaker.Should().Be("INNKEEPER");
        dialogue.Line.Should().Be("Evening, fox.");
        dialogue.CanAdvance.Should().BeTrue();
        dialogue.NextHint!.Keys.Should().Equal("ENTER");
        dialogue.LeaveHint!.Keys.Should().Equal("ESC");
        dialogue.LeaveHint.Label.Should().Be("LEAVE");
    }

    [Fact]
    public void NumbersTheChoicesWithTheirKeysAndTellsWhatALockedOneNeeds()
    {
        HudViewModel hud = _builder.Build();
        _builder.Talk();

        hud.Actions.Dialogue.AdvanceCommand.Execute(null);
        _builder.Game.Events.Dispatch();

        DialogueBoxViewModel dialogue = hud.Actions.Dialogue;
        dialogue.Choices.Select(choice => choice.Text).Should().Equal("Anything I can do for you?", "Goodbye.", "I found your key.");
        dialogue.Choices.Select(choice => string.Join(" ", choice.Keys)).Should().Equal("1", "2", "3");
        dialogue.Choices[2].IsAvailable.Should().BeFalse();
        dialogue.Choices[2].LockedReason.Should().Be("THE KEY");
        dialogue.CanAdvance.Should().BeFalse();
        dialogue.Choices[0].ChooseCommand.Execute(null);
        _builder.Game.Events.Dispatch();
        dialogue.Line.Should().Be("Find my key.");
        dialogue.Choices.Should().BeEmpty();
    }

    [Fact]
    public void TheKeysMoveOnChooseAndLeaveTheConversation()
    {
        HudViewModel hud = _builder.Build();
        _builder.Talk();
        DialogueBoxViewModel dialogue = hud.Actions.Dialogue;

        _builder.Press(Key.Enter, hud);
        int offered = dialogue.Choices.Count;
        _builder.Press(Key.Number3, hud);
        int lockedChosen = dialogue.Choices.Count;
        _builder.Press(Key.Number1, hud);
        string answer = dialogue.Line;
        _builder.Press(Key.Escape, hud);

        offered.Should().Be(3);
        lockedChosen.Should().Be(3, "a locked choice can't be taken");
        answer.Should().Be("Find my key.");
        dialogue.IsOpen.Should().BeFalse();
    }

    [Fact]
    public void ClosesTheConversationWhenItEnds()
    {
        HudViewModel hud = _builder.Build();
        _builder.Talk();

        hud.Actions.Dialogue.LeaveCommand.Execute(null);
        _builder.Game.Events.Dispatch();
        hud.Update(0, Entity.Null);

        hud.Actions.Dialogue.IsOpen.Should().BeFalse();
        hud.Actions.IsTalking.Should().BeFalse();
    }
}

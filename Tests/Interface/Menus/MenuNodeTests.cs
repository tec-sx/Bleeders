using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Tests.Menus;

public sealed class MenuNodeTests
{
    private readonly MenuNodeTestsBuilder _builder = new();

    [Fact]
    public void SelectsItsFirstChildThatCanBeAndNumbersThem()
    {
        MenuNode page = _builder.Page(firstEnabled: false);

        page.Selected.Should().BeSameAs(page.Children[1]);
        page.Children[1].IsSelected.Should().BeTrue();
        page.Children.Select(child => child.Number).Should().Equal("01", "02", "03");
    }

    [Fact]
    public void ShowsTheChildItSelectsWhileItShowsAndHidesTheOneBefore()
    {
        MenuNode page = _builder.Page();
        page.Show();

        page.Select(2);

        _builder.Contents[0].IsShown.Should().BeFalse();
        _builder.Contents[2].IsShown.Should().BeTrue();
        page.Children[0].IsSelected.Should().BeFalse();
        page.Children[2].IsShown.Should().BeTrue();
    }

    [Fact]
    public void FillsTheChildBeforeTellingItIsSelected()
    {
        MenuNode page = _builder.Page();
        page.Show();
        bool filled = false;
        page.PropertyChanged += (_, change) =>
        {
            if (change.PropertyName == nameof(MenuNode.Selected))
            {
                filled = _builder.Contents[2].Refreshes > 0;
            }
        };

        page.Select(2);

        filled.Should().BeTrue("its view arrives filled, so it hands the focus to what is chosen in it");
    }

    [Fact]
    public void ShowsNothingWhileItIsHidden()
    {
        MenuNode page = _builder.Page();

        page.Select(1);

        _builder.Contents[1].IsShown.Should().BeFalse();
        page.Leaf.Should().BeSameAs(page.Children[1]);
    }

    [Fact]
    public void StepsRoundTheRingPastThoseThatCantBeSelected()
    {
        MenuNode page = _builder.Page();
        page.Children[1].IsEnabled = false;

        page.Step(1);
        MenuNode afterNext = page.Selected!;
        page.Step(1);

        afterNext.Should().BeSameAs(page.Children[2]);
        page.Selected.Should().BeSameAs(page.Children[0]);
    }

    [Fact]
    public void TheSelectedChildStepsAsideWhenItCantBeSelectedAnyMore()
    {
        MenuNode page = _builder.Page();

        page.Children[0].IsEnabled = false;

        page.Selected.Should().BeSameAs(page.Children[1]);
    }

    [Fact]
    public void CheckingAChildSelectsItThereAndUncheckingTheSelectedOneDoesNot()
    {
        MenuNode page = _builder.Page();
        int changes = 0;
        page.SelectionChanged += () => changes++;

        page.Children[2].IsSelected = true;
        page.Children[2].IsSelected = false;

        page.Selected.Should().BeSameAs(page.Children[2]);
        page.Children[2].IsSelected.Should().BeTrue("a tab shown stays checked until another is");
        page.Children[0].IsSelected.Should().BeFalse();
        changes.Should().Be(1);
    }

    [Fact]
    public void TellsItsParentsWhenASelectionUnderThemChanges()
    {
        MenuNode page = _builder.Page();
        MenuNode menu = _builder.Menu(page);
        int changes = 0;
        menu.SelectionChanged += () => changes++;

        page.Select(1);

        changes.Should().Be(1);
        menu.Leaf.Should().BeSameAs(page.Children[1]);
    }
}

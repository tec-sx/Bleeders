using FlickerVoid.Engine.Ui.Xaml;
using Bleeders.Interface.Hub;
using Bleeders.Interface.Hub.Inventory;

using Silk.NET.Input;

namespace Bleeders.Interface.Tests.Hub.Inventory;

public sealed class ItemsViewTests : IDisposable
{
    private readonly ItemsViewTestsBuilder _builder = new();

    public void Dispose() => _builder.Dispose();

    [Fact]
    public void ShowsEachItemsPictureAndTheCardOfTheOneInFocus()
    {
        HubViewModel hub = _builder.Build();
        hub.Open();

        XamlView view = _builder.ShowView(hub);

        InventoryCellViewModel ale = hub.Items.Cells[0];
        Noesis.ContentControl picture = Views.Find<Noesis.ContentControl>(view.Content, control => control.DataContext == ale && control.Width == 64);
        Noesis.TextBlock name = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "MUG OF ALE");
        Noesis.Button drink = Views.Find<Noesis.Button>(view.Content, button => button.Content as string == "DRINK");
        picture.Content.Should().BeAssignableTo<Noesis.Geometry>();
        hub.Items.Selected.Should().BeSameAs(ale, "the first cell takes the focus as the hub opens, and the cell in focus is chosen");
        name.IsVisible.Should().BeTrue();
        drink.IsVisible.Should().BeTrue();
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void EnterUsesTheItemInFocus()
    {
        HubViewModel hub = _builder.Build();
        hub.Open();
        _builder.ShowView(hub);

        _builder.Press(Key.Enter, hub);

        hub.Items.Cells[0].Stack!.Quantity.Should().Be(1);
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void AClickOnACellChoosesItWithoutActingOnIt()
    {
        HubViewModel hub = _builder.Build();
        hub.Open();
        XamlView view = _builder.ShowView(hub);
        InventoryCellViewModel cap = hub.Items.Cells[1];
        Noesis.RadioButton cell = Views.Find<Noesis.RadioButton>(view.Content, button => button.DataContext == cap);

        _builder.Click(cell, hub);

        hub.Items.Selected.Should().BeSameAs(cap);
        cap.IsWorn.Should().BeFalse("a click chooses; Enter or the card's buttons act");
        hub.Items.Cells[0].Stack!.Quantity.Should().Be(2);
    }
}

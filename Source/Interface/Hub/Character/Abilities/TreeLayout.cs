using System.Globalization;
using System.Text;

using FlickerVoid.Engine.Gameplay.Tags;

namespace Bleeders.Interface.Hub.Character.Abilities;

/// <summary>
/// Lays out a skill's perks as a tree: its tiers in rows, each row's nodes side by side centred in the tree's width, and a link from
/// the bottom of a perk down, across and down to the top of each perk that hangs from it, shaped by where the two stand.
/// </summary>
public static class TreeLayout
{
    /// <summary>A node's width and height, as the Node style draws it.</summary>
    public const float NodeSize = 92;

    /// <summary>From one node's left to the next's in a row.</summary>
    public const float NodeSpacing = 108;

    /// <summary>From one row's top to the next's.</summary>
    public const float RowSpacing = 190;

    /// <summary>The room a link leaves above the node it reaches, for the brackets of the node chosen.</summary>
    public const float LinkGap = 10;

    public const float Width = 308;

    public const float Height = (2 * RowSpacing) + NodeSize;

    /// <summary>Lays out the perks of one tree, in each tier in the order given, with each perk where <paramref name="stateOf"/> says.</summary>
    public static TreeShape Lay(IReadOnlyList<PerkSample> perks, Func<PerkSample, PerkState> stateOf)
    {
        Dictionary<Tag, TreePlace> places = [];
        List<PerkSample> ordered = [];
        foreach (IGrouping<int, PerkSample> row in perks.GroupBy(perk => perk.Tier).OrderBy(row => row.Key))
        {
            PerkSample[] nodes = [.. row];
            float span = ((nodes.Length - 1) * NodeSpacing) + NodeSize;
            float left = (Width - span) / 2;
            float top = (row.Key - 1) * RowSpacing;
            for (int index = 0; index < nodes.Length; index++)
            {
                places[nodes[index].Id] = new TreePlace(left + (index * NodeSpacing), top);
                ordered.Add(nodes[index]);
            }
        }

        StringBuilder taken = new();
        StringBuilder open = new();
        StringBuilder locked = new();
        foreach (PerkSample child in ordered)
        {
            PerkState childState = stateOf(child);
            foreach (Tag need in child.Needs)
            {
                PerkSample? parent = perks.FirstOrDefault(perk => perk.Id == need);
                if (parent is null)
                {
                    continue;
                }

                PerkState parentState = stateOf(parent);
                StringBuilder shape = locked;
                if (parentState == PerkState.Taken && childState == PerkState.Taken)
                {
                    shape = taken;
                }
                else if (parentState == PerkState.Taken && childState == PerkState.Available)
                {
                    shape = open;
                }

                Link(shape, places[parent.Id], places[child.Id]);
            }
        }

        return new TreeShape(places, taken.ToString(), open.ToString(), locked.ToString());
    }

    private static void Link(StringBuilder shape, TreePlace from, TreePlace to)
    {
        float x = from.Left + (NodeSize / 2);
        float y = from.Top + NodeSize;
        float end = to.Top - LinkGap;
        float middle = y + ((end - y) / 2);
        float across = to.Left + (NodeSize / 2);
        if (shape.Length > 0)
        {
            shape.Append(' ');
        }

        shape.Append(CultureInfo.InvariantCulture, $"M {x},{y} V {middle} H {across} V {end}");
    }
}

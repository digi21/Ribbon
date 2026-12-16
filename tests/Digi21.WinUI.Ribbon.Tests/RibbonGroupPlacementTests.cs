using Digi21.WinUI.Ribbon.Layout;
using Xunit;

namespace Digi21.WinUI.Ribbon.Tests;

// Tests group x-coordinates with 8 coordinate units between adjacent groups, using the same units for group widths.
public class RibbonGroupPlacementTests
{
    private const double Spacing = 8;

    [Fact]
    public void WithNoGroupAtTheEnd_TheGroupsGoOneAfterAnotherFromTheStart()
    {
        double[] groupXPositions = RibbonGroupPlacement.CalculateGroupXPositions([100, 50, 70], [false, false, false], 1000, Spacing);

        Assert.Equal([0, 108, 166], groupXPositions);
    }

    [Fact]
    public void AGroupAtTheEnd_EndsAtThePanelWidth()
    {
        double[] groupXPositions = RibbonGroupPlacement.CalculateGroupXPositions([100, 50, 70], [false, false, true], 1000, Spacing);

        Assert.Equal([0, 108, 930], groupXPositions);
    }

    [Fact]
    public void TwoGroupsAtTheEnd_StayTogetherInTheirOrder()
    {
        double[] groupXPositions = RibbonGroupPlacement.CalculateGroupXPositions([100, 60, 70], [false, true, true], 1000, Spacing);

        Assert.Equal([0, 862, 930], groupXPositions);
    }

    [Fact]
    public void WhenGroupsExceedPanelWidth_EndAlignedGroupFollowsStartAlignedGroupsWithConfiguredSpacing()
    {
        double[] groupXPositions = RibbonGroupPlacement.CalculateGroupXPositions([100, 50, 70], [false, false, true], 200, Spacing);

        Assert.Equal([0, 108, 166], groupXPositions);
    }

    [Fact]
    public void WhenPanelWidthIsLessThanTotalGroupWidth_GroupsDoNotOverlap()
    {
        double[] groupXPositions = RibbonGroupPlacement.CalculateGroupXPositions([100, 50, 70], [false, true, true], 50, Spacing);

        Assert.Equal([0, 108, 166], groupXPositions);
    }

    [Fact]
    public void AGroupAtTheEndThatIsNotTheLast_IsPlacedAtTheEndAnyway()
    {
        double[] groupXPositions = RibbonGroupPlacement.CalculateGroupXPositions([100, 60, 70], [false, true, false], 1000, Spacing);

        Assert.Equal([0, 940, 108], groupXPositions);
    }

    [Fact]
    public void WhenEveryGroupIsAtTheEnd_TheyEndAtThePanelWidth()
    {
        double[] groupXPositions = RibbonGroupPlacement.CalculateGroupXPositions([100, 60], [true, true], 1000, Spacing);

        Assert.Equal([832, 940], groupXPositions);
    }

    [Fact]
    public void WithNoGroups_ReturnsEmptyCoordinates()
    {
        Assert.Empty(RibbonGroupPlacement.CalculateGroupXPositions([], [], 1000, Spacing));
    }
}
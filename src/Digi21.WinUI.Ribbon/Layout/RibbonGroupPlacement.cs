namespace Digi21.WinUI.Ribbon.Layout;

// Calculates group x-coordinates without creating a window.
//
// Groups with a false alignment flag are placed from x=0 in input order. Groups with a true
// alignment flag are placed together at the panel end in input order. Unused horizontal space
// separates the start-aligned groups from the end-aligned groups. When no unused space remains,
// the configured spacing still separates adjacent groups.
internal static class RibbonGroupPlacement
{
    // Returns each group's x-coordinate in input order. widths and groupEndAlignmentFlags contain
    // corresponding entries for each group.
    internal static double[] CalculateGroupXPositions(
        IReadOnlyList<double> widths,
        IReadOnlyList<bool> groupEndAlignmentFlags,
        double panelWidth,
        double spacing)
    {
        ArgumentNullException.ThrowIfNull(widths);
        ArgumentNullException.ThrowIfNull(groupEndAlignmentFlags);

        var positions = new double[widths.Count];

        double x = 0;
        double endAlignedGroupsWidth = 0;
        int endAlignedGroupCount = 0;

        for (int groupIndex = 0; groupIndex < widths.Count; groupIndex++)
        {
            if (groupEndAlignmentFlags[groupIndex])
            {
                endAlignedGroupsWidth += widths[groupIndex];
                endAlignedGroupCount++;
                continue;
            }

            positions[groupIndex] = x;
            x += widths[groupIndex] + spacing;
        }

        if (endAlignedGroupCount == 0)
        {
            return positions;
        }

        endAlignedGroupsWidth += (endAlignedGroupCount - 1) * spacing;

        // x is the minimum x-coordinate for the first end-aligned group, including the spacing
        // after any start-aligned groups.
        x = Math.Max(x, panelWidth - endAlignedGroupsWidth);

        for (int groupIndex = 0; groupIndex < widths.Count; groupIndex++)
        {
            if (groupEndAlignmentFlags[groupIndex])
            {
                positions[groupIndex] = x;
                x += widths[groupIndex] + spacing;
            }
        }

        return positions;
    }
}
using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Layout;

namespace TagsCloudContainer.Tests.Layout;

[TestFixture]
public class RowsCloudLayouterTests
{
    [Test]
    public void PutNextRectangle_ShouldPlaceRectanglesInOneRow_WhenTheyFitIntoRowWidth_Test()
    {
        var layouter = new RowsCloudLayouter(100);

        var first = layouter.PutNextRectangle(new Size(40, 10));
        
        var second = layouter.PutNextRectangle(new Size(60, 10));

        second
            .Should()
            .Be(new Rectangle(first.Right, first.Top, 60, 10));
    }

    [Test]
    public void PutNextRectangle_ShouldStartNewRow_WhenRectangleDoesNotFitIntoRowWidth_Test()
    {
        var layouter = new RowsCloudLayouter(100);

        var first = layouter.PutNextRectangle(new Size(60, 10));
        var second = layouter.PutNextRectangle(new Size(60, 10));

        second
            .Should()
            .Be(new Rectangle(first.Left, first.Bottom, 60, 10));
    }

    [Test]
    public void PutNextRectangle_ShouldUseTallestRectangleHeight_WhenStartingNextRow_Test()
    {
        var layouter = new RowsCloudLayouter(100);

        layouter.PutNextRectangle(new Size(60, 30));
        layouter.PutNextRectangle(new Size(30, 10));
        var nextRow = layouter.PutNextRectangle(new Size(50, 20));

        nextRow
            .Should()
            .Be(new Rectangle(0, 30, 50, 20));
    }

    [Test]
    public void PutNextRectangle_ShouldPlaceWideRectangleAlone_WhenItIsWiderThanRow_Test()
    {
        var layouter = new RowsCloudLayouter(100);

        var rectangle = layouter.PutNextRectangle(new Size(150, 10));

        rectangle
            .Should()
            .Be(new Rectangle(0, 0, 150, 10));
    }
}

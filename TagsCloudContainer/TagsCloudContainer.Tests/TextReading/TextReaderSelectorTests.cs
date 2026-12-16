using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.TextReading;

namespace TagsCloudContainer.Tests.TextReading;

[TestFixture]
public class TextReaderSelectorTests
{
    [Test]
    public void Select_ShouldThrow_WhenTwoReadersSupportFile_Test()
    {
        var selector = new TextReaderSelector([new TxtTextReader(), new TxtTextReader()]);

        var select = () => selector.Select("words.txt");

        select
            .Should()
            .Throw<InvalidOperationException>();
    }
}

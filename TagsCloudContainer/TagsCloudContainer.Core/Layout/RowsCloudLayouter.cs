using System.Drawing;

namespace TagsCloudContainer.Core.Layout;

public sealed class RowsCloudLayouter : ICloudLayouter
{
    private Point cursor = Point.Empty;
    
    
    private readonly int rowWidth;
    private int rowHeight;

    public RowsCloudLayouter(int rowWidth)
    {
        if (rowWidth <= 0)
            throw new ArgumentOutOfRangeException(nameof(rowWidth), rowWidth, "Row width must be positive");

        this.rowWidth = rowWidth;
    }

    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        if (rectangleSize.Width <= 0)
            throw new ArgumentOutOfRangeException(nameof(rectangleSize), "Rectangle's width must be positive");
        if (rectangleSize.Height <= 0)
            throw new ArgumentOutOfRangeException(nameof(rectangleSize), "Rectangle's height must be positive");

        if (cursor.X > 0 && cursor.X + rectangleSize.Width > rowWidth)
        {
            cursor = new Point(0, cursor.Y + rowHeight);
            rowHeight = 0;
        }

        var rectangle = new Rectangle(cursor, rectangleSize);
        cursor.X += rectangleSize.Width;
        rowHeight = Math.Max(rowHeight, rectangleSize.Height);

        return rectangle;
    }
}

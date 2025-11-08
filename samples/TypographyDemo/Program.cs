using Impeller;

Console.WriteLine("Typography Demo");

using var builder = ImpellerDisplayListBuilder.Create();
using var paint = new ImpellerPaint();

paint.SetColor(Color.White);
paint.SetDrawStyle(DrawStyle.Fill);
builder.DrawPaint(paint);

// Create typography context
using var typographyContext = ImpellerTypographyContext.Create();
if (typographyContext.IsInvalid)
{
    Console.WriteLine("Failed to create typography context");
    return;
}

DrawTextExample1(builder, typographyContext, 10, 10);

DrawTextExample2(builder, typographyContext, 10, 80);

DrawTextExample3(builder, typographyContext, 10, 150);

DrawTextExample4(builder, typographyContext, 10, 250);

DrawTextExample5(builder, typographyContext, 10, 350);

DrawTextExample6(builder, typographyContext, 10, 450);

DrawTextExampleCJK(builder, typographyContext, 10, 480);

var displayList = builder.CreateDisplayList();

AppRunner.RunApp(displayList);

static void DrawTextExample1(
       ImpellerDisplayListBuilder builder,
       ImpellerTypographyContext context,
       float x,
       float y)
{
    using var paragraphBuilder = ImpellerParagraphBuilder.Create(context);
    using var style = ImpellerParagraphStyle.Create();
    using var paint = new ImpellerPaint();

    paint.SetColor(Color.Black);
    style.SetForeground(paint);
    style.SetFontSize(24);

    paragraphBuilder.PushStyle(style);
    paragraphBuilder.AddText("Font Sizes: 12pt, 18pt, 24pt, 36pt");

    using var paragraph = paragraphBuilder.Build(maxWidth: 600);
    builder.DrawParagraph(paragraph, new Point(x, y));
}

static void DrawTextExample2(
    ImpellerDisplayListBuilder builder,
    ImpellerTypographyContext context,
    float x,
    float y)
{
    using var paragraphBuilder = ImpellerParagraphBuilder.Create(context);
    using var lightStyle = ImpellerParagraphStyle.Create();
    using var normalStyle = ImpellerParagraphStyle.Create();
    using var boldStyle = ImpellerParagraphStyle.Create();
    using var paint = new ImpellerPaint();

    paint.SetColor(Color.Black);

    // Light
    lightStyle.SetForeground(paint);
    lightStyle.SetFontSize(20);
    lightStyle.SetFontWeight(FontWeight.Light);

    // Normal
    normalStyle.SetForeground(paint);
    normalStyle.SetFontSize(20);
    normalStyle.SetFontWeight(FontWeight.Normal);

    // Bold
    boldStyle.SetForeground(paint);
    boldStyle.SetFontSize(20);
    boldStyle.SetFontWeight(FontWeight.Bold);

    paragraphBuilder.PushStyle(lightStyle);
    paragraphBuilder.AddText("Light ");
    paragraphBuilder.PopStyle();

    paragraphBuilder.PushStyle(normalStyle);
    paragraphBuilder.AddText("Normal ");
    paragraphBuilder.PopStyle();

    paragraphBuilder.PushStyle(boldStyle);
    paragraphBuilder.AddText("Bold");

    using var paragraph = paragraphBuilder.Build(maxWidth: 600);
    builder.DrawParagraph(paragraph, new Point(x, y));
}

static void DrawTextExample3(
    ImpellerDisplayListBuilder builder,
    ImpellerTypographyContext context,
    float x,
    float y)
{
    float yOffset = y;
    using var paint = new ImpellerPaint();
    paint.SetColor(Color.Black);

    // Left aligned
    using (var paragraphBuilder = ImpellerParagraphBuilder.Create(context))
    using (var style = ImpellerParagraphStyle.Create())
    {
        style.SetForeground(paint);
        style.SetFontSize(16);
        style.SetTextAlignment(TextAlignment.Left);

        paragraphBuilder.PushStyle(style);
        paragraphBuilder.AddText("Left aligned text");

        using var paragraph = paragraphBuilder.Build(maxWidth: 300);
        builder.DrawParagraph(paragraph, new Point(x, yOffset));
        yOffset += 30;
    }

    // Center aligned
    using (var paragraphBuilder = ImpellerParagraphBuilder.Create(context))
    using (var style = ImpellerParagraphStyle.Create())
    {
        style.SetForeground(paint);
        style.SetFontSize(16);
        style.SetTextAlignment(TextAlignment.Center);

        paragraphBuilder.PushStyle(style);
        paragraphBuilder.AddText("Center aligned text");

        using var paragraph = paragraphBuilder.Build(maxWidth: 300);
        builder.DrawParagraph(paragraph, new Point(x, yOffset));
        yOffset += 30;
    }

    // Right aligned
    using (var paragraphBuilder = ImpellerParagraphBuilder.Create(context))
    using (var style = ImpellerParagraphStyle.Create())
    {
        style.SetForeground(paint);
        style.SetFontSize(16);
        style.SetTextAlignment(TextAlignment.Right);

        paragraphBuilder.PushStyle(style);
        paragraphBuilder.AddText("Right aligned text");

        using var paragraph = paragraphBuilder.Build(maxWidth: 300);
        builder.DrawParagraph(paragraph, new Point(x, yOffset));
    }
}

static void DrawTextExample4(
    ImpellerDisplayListBuilder builder,
    ImpellerTypographyContext context,
    float x,
    float y)
{
    float yOffset = y;
    using var paint = new ImpellerPaint();
    paint.SetColor(Color.Black);

    // Underline
    using (var paragraphBuilder = ImpellerParagraphBuilder.Create(context))
    using (var style = ImpellerParagraphStyle.Create())
    {
        style.SetForeground(paint);
        style.SetFontSize(18);
        style.SetTextDecoration(TextDecoration.Underline(Color.Red));

        paragraphBuilder.PushStyle(style);
        paragraphBuilder.AddText("Underlined text");

        using var paragraph = paragraphBuilder.Build(maxWidth: 400);
        builder.DrawParagraph(paragraph, new Point(x, yOffset));
        yOffset += 35;
    }

    // Line-through
    using (var paragraphBuilder = ImpellerParagraphBuilder.Create(context))
    using (var style = ImpellerParagraphStyle.Create())
    {
        style.SetForeground(paint);
        style.SetFontSize(18);
        style.SetTextDecoration(TextDecoration.LineThrough(Color.Blue));

        paragraphBuilder.PushStyle(style);
        paragraphBuilder.AddText("Strikethrough text");

        using var paragraph = paragraphBuilder.Build(maxWidth: 400);
        builder.DrawParagraph(paragraph, new Point(x, yOffset));
        yOffset += 35;
    }

    // Combined decorations
    using (var paragraphBuilder = ImpellerParagraphBuilder.Create(context))
    using (var style = ImpellerParagraphStyle.Create())
    {
        style.SetForeground(paint);
        style.SetFontSize(18);
        var decoration = new TextDecoration(
            TextDecorationType.Underline | TextDecorationType.Overline,
            TextDecorationStyle.Solid,
            Color.Green);
        style.SetTextDecoration(decoration);

        paragraphBuilder.PushStyle(style);
        paragraphBuilder.AddText("Underline + Overline");

        using var paragraph = paragraphBuilder.Build(maxWidth: 400);
        builder.DrawParagraph(paragraph, new Point(x, yOffset));
    }
}

static void DrawTextExample5(
    ImpellerDisplayListBuilder builder,
    ImpellerTypographyContext context,
    float x,
    float y)
{
    using var paragraphBuilder = ImpellerParagraphBuilder.Create(context);
    using var style = ImpellerParagraphStyle.Create();
    using var paint = new ImpellerPaint();

    paint.SetColor(Color.Black);
    style.SetForeground(paint);
    style.SetFontSize(16);
    style.SetHeight(1.2f); // Line height multiplier

    paragraphBuilder.PushStyle(style);
    paragraphBuilder.AddText(
        "This is a longer paragraph that demonstrates text wrapping. " +
        "When text exceeds the maximum width constraint, it automatically " +
        "wraps to the next line. The line height can be controlled with " +
        "the SetHeight method.");

    using var paragraph = paragraphBuilder.Build(maxWidth: 400);
    builder.DrawParagraph(paragraph, new Point(x, y));

    // Draw metrics info
    Console.WriteLine($"Paragraph metrics:");
    Console.WriteLine($"  Height: {paragraph.Height}");
    Console.WriteLine($"  Lines: {paragraph.LineCount}");
    Console.WriteLine($"  Max width: {paragraph.MaxWidth}");
    Console.WriteLine($"  Longest line: {paragraph.LongestLineWidth}");
}

static void DrawTextExample6(
    ImpellerDisplayListBuilder builder,
    ImpellerTypographyContext context,
    float x,
    float y)
{
    using var paragraphBuilder = ImpellerParagraphBuilder.Create(context);
    using var normalStyle = ImpellerParagraphStyle.Create();
    using var boldStyle = ImpellerParagraphStyle.Create();
    using var coloredStyle = ImpellerParagraphStyle.Create();
    using var paint = new ImpellerPaint();
    using var redPaint = new ImpellerPaint();

    paint.SetColor(Color.Black);
    redPaint.SetColor(Color.Red);

    // Normal style
    normalStyle.SetForeground(paint);
    normalStyle.SetFontSize(18);
    normalStyle.SetFontWeight(FontWeight.Normal);

    // Bold style
    boldStyle.SetForeground(paint);
    boldStyle.SetFontSize(18);
    boldStyle.SetFontWeight(FontWeight.Bold);

    // Colored style
    coloredStyle.SetForeground(redPaint);
    coloredStyle.SetFontSize(18);
    coloredStyle.SetFontWeight(FontWeight.Normal);

    // Build rich text with style stack
    paragraphBuilder.PushStyle(normalStyle);
    paragraphBuilder.AddText("Rich text with ");

    paragraphBuilder.PushStyle(boldStyle);
    paragraphBuilder.AddText("bold");
    paragraphBuilder.PopStyle();

    paragraphBuilder.AddText(" and ");

    paragraphBuilder.PushStyle(coloredStyle);
    paragraphBuilder.AddText("colored");
    paragraphBuilder.PopStyle();

    paragraphBuilder.AddText(" text!");

    using var paragraph = paragraphBuilder.Build(maxWidth: 500);
    builder.DrawParagraph(paragraph, new Point(x, y));
}

static void DrawTextExampleCJK(ImpellerDisplayListBuilder builder,
    ImpellerTypographyContext context,
    float x,
    float y)
{
    using var paragraphBuilder = ImpellerParagraphBuilder.Create(context);
    using var style = ImpellerParagraphStyle.Create();
    using var paint = new ImpellerPaint();

    paint.SetColor(Color.Black);
    style.SetForeground(paint);
    style.SetFontSize(16);
    style.SetHeight(1.2f); // Line height multiplier

    paragraphBuilder.PushStyle(style);
    paragraphBuilder.AddText("こんにちは、世界！");
    using var paragraph = paragraphBuilder.Build(maxWidth: 400);
    builder.DrawParagraph(paragraph, new Point(x, y));
}
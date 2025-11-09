using Impeller;

Console.WriteLine("Drawing Demo");

using var builder = ImpellerDisplayListBuilder.Create();
using var paint = new ImpellerPaint();

var width = 800;
var height = 600;

paint.SetColor(Color.FromRGBA(0.95f, 0.95f, 0.95f, 1.0f));
builder.DrawPaint(paint);

int sectionHeight = height / 3;

DrawDashedLineSection(builder, paint, 50, 50, width - 100);

DrawDisplayListSection(builder, paint, 50, sectionHeight + 50, width - 100);

DrawShadowSection(builder, paint, 50, sectionHeight * 2 + 50, width - 100);

var displayList = builder.CreateDisplayList();

AppRunner.RunApp(displayList);

static void DrawDashedLineSection(ImpellerDisplayListBuilder builder, ImpellerPaint paint, float x, float y, float width)
{
    builder.Save();
    builder.Translate(x, y);

    paint.SetDrawStyle(DrawStyle.Stroke);
    paint.SetStrokeCap(StrokeCap.Round);

    // Short dash pattern (5px on, 5px off)
    paint.SetColor(Color.FromRGBA(0.2f, 0.2f, 0.8f, 1.0f));
    paint.SetStrokeWidth(2.0f);
    builder.DrawDashedLine(new Point(0, 20), new Point(width, 20), 5.0f, 5.0f, paint);

    // Long dash pattern (20px on, 10px off)
    paint.SetColor(Color.FromRGBA(0.8f, 0.2f, 0.2f, 1.0f));
    paint.SetStrokeWidth(3.0f);
    builder.DrawDashedLine(new Point(0, 50), new Point(width, 50), 20.0f, 10.0f, paint);

    // Dotted pattern (2px on, 3px off)
    paint.SetColor(Color.FromRGBA(0.2f, 0.8f, 0.2f, 1.0f));
    paint.SetStrokeWidth(4.0f);
    builder.DrawDashedLine(new Point(0, 80), new Point(width, 80), 2.0f, 3.0f, paint);

    // Morse code-like pattern (varying lengths)
    paint.SetColor(Color.FromRGBA(0.8f, 0.5f, 0.2f, 1.0f));
    paint.SetStrokeWidth(3.0f);
    builder.DrawDashedLine(new Point(0, 110), new Point(width / 3, 110), 30.0f, 10.0f, paint);
    builder.DrawDashedLine(new Point(width / 3 + 40, 110), new Point(width / 3 + 100, 110), 5.0f, 10.0f, paint);

    // Diagonal dashed lines
    paint.SetColor(Color.FromRGBA(0.6f, 0.2f, 0.8f, 1.0f));
    paint.SetStrokeWidth(2.0f);
    builder.DrawDashedLine(new Point(0, 140), new Point(200, 200), 10.0f, 8.0f, paint);

    paint.SetColor(Color.FromRGBA(0.2f, 0.8f, 0.8f, 1.0f));
    builder.DrawDashedLine(new Point(200, 140), new Point(400, 200), 15.0f, 5.0f, paint);

    builder.Restore();
}

static void DrawDisplayListSection(ImpellerDisplayListBuilder builder, ImpellerPaint paint, float x, float y, float width)
{
    builder.Save();
    builder.Translate(x, y);

    // Create a reusable display list template (star shape)
    using var templateDisplayList = CreateStarTemplate();

    // Draw the template multiple times with different transforms and opacities
    builder.Save();
    builder.Translate(0, 0);
    builder.DrawDisplayList(templateDisplayList, 1.0f); // 100% opacity
    builder.Restore();

    builder.Save();
    builder.Translate(80, 0);
    builder.Scale(0.8f, 0.8f);
    builder.DrawDisplayList(templateDisplayList, 0.75f); // 75% opacity
    builder.Restore();

    builder.Save();
    builder.Translate(150, 0);
    builder.Scale(0.6f, 0.6f);
    builder.DrawDisplayList(templateDisplayList, 0.5f); // 50% opacity
    builder.Restore();

    builder.Save();
    builder.Translate(210, 0);
    builder.Scale(0.4f, 0.4f);
    builder.DrawDisplayList(templateDisplayList, 0.25f); // 25% opacity
    builder.Restore();

    // Create a circle template
    using var circleTemplate = CreateCircleTemplate();

    // Compose multiple instances in a grid
    for (int row = 0; row < 2; row++)
    {
        for (int col = 0; col < 4; col++)
        {
            builder.Save();
            builder.Translate(col * 60, 80 + (row * 60));
            builder.Rotate((col + row) * 15.0f); // Vary rotation
            builder.DrawDisplayList(circleTemplate, 0.8f);
            builder.Restore();
        }
    }

    builder.Restore();
}

static void DrawShadowSection(ImpellerDisplayListBuilder builder, ImpellerPaint paint, float x, float y, float width)
{
    builder.Save();
    builder.Translate(x, y);

    var shadowColor = Color.FromRGBA(0.0f, 0.0f, 0.0f, 0.5f);

    // Shadow elevation levels (Material Design style)
    float[] elevations = { 2.0f, 8.0f, 16.0f, 24.0f };

    for (int i = 0; i < elevations.Length; i++)
    {
        float xPos = i * 150;

        // Create a rectangular path for shadow
        using var pathBuilder = ImpellerPathBuilder.Create();
        pathBuilder.AddRect(new Rect(xPos, 50, 100, 80));
        using var path = pathBuilder.CreatePath();

        // Draw shadow
        builder.DrawShadow(path, shadowColor, elevations[i], false, 1.0f);

        // Draw the object casting the shadow
        paint.SetDrawStyle(DrawStyle.Fill);
        paint.SetColor(Color.White);
        builder.DrawRect(new Rect(xPos, 50, 100, 80), paint);

        // Draw border for visibility
        paint.SetDrawStyle(DrawStyle.Stroke);
        paint.SetStrokeWidth(1.0f);
        paint.SetColor(Color.FromRGBA(0.8f, 0.8f, 0.8f, 1.0f));
        builder.DrawRect(new Rect(xPos, 50, 100, 80), paint);
    }

    // Shadow on different shapes
    builder.Save();
    builder.Translate(0, 160);

    // Circle shadow
    using (var circlePathBuilder = ImpellerPathBuilder.Create())
    {
        circlePathBuilder.AddOval(new Rect(0, 0, 80, 80));
        using var circlePath = circlePathBuilder.CreatePath();

        builder.DrawShadow(circlePath, shadowColor, 12.0f, false, 1.0f);

        paint.SetDrawStyle(DrawStyle.Fill);
        paint.SetColor(Color.FromRGBA(0.2f, 0.6f, 1.0f, 1.0f));
        builder.DrawOval(new Rect(0, 0, 80, 80), paint);
    }

    // Transparent occluder shadow
    builder.Translate(120, 0);
    using (var transparentPathBuilder = ImpellerPathBuilder.Create())
    {
        transparentPathBuilder.AddRect(new Rect(0, 0, 80, 80));
        using var transparentPath = transparentPathBuilder.CreatePath();

        builder.DrawShadow(transparentPath, shadowColor, 12.0f, true, 1.0f);

        paint.SetDrawStyle(DrawStyle.Fill);
        paint.SetColor(Color.FromRGBA(1.0f, 0.5f, 0.2f, 0.5f));
        builder.DrawRect(new Rect(0, 0, 80, 80), paint);
    }

    // Colored shadow
    builder.Translate(120, 0);
    using (var coloredPathBuilder = ImpellerPathBuilder.Create())
    {
        coloredPathBuilder.AddOval(new Rect(0, 0, 80, 80));
        using var coloredPath = coloredPathBuilder.CreatePath();

        var coloredShadow = Color.FromRGBA(0.2f, 0.4f, 1.0f, 0.6f);
        builder.DrawShadow(coloredPath, coloredShadow, 12.0f, false, 1.0f);

        paint.SetDrawStyle(DrawStyle.Fill);
        paint.SetColor(Color.FromRGBA(0.8f, 0.2f, 0.8f, 1.0f));
        builder.DrawOval(new Rect(0, 0, 80, 80), paint);
    }

    builder.Restore();

    builder.Restore();
}

static ImpellerDisplayList CreateStarTemplate()
{
    using var builder = ImpellerDisplayListBuilder.Create();
    using var paint = new ImpellerPaint();

    paint.SetDrawStyle(DrawStyle.Fill);
    paint.SetColor(Color.FromRGBA(1.0f, 0.8f, 0.0f, 1.0f));

    // Create a simple star shape using a path
    using var pathBuilder = ImpellerPathBuilder.Create();

    // Five-pointed star
    float centerX = 35;
    float centerY = 35;
    float outerRadius = 30;
    float innerRadius = 15;

    for (int i = 0; i < 10; i++)
    {
        float angle = (i * 36.0f - 90.0f) * (float)Math.PI / 180.0f;
        float radius = (i % 2 == 0) ? outerRadius : innerRadius;
        float x = centerX + (float)Math.Cos(angle) * radius;
        float y = centerY + (float)Math.Sin(angle) * radius;

        if (i == 0)
        {
            pathBuilder.MoveTo(new Point(x, y));
        }
        else
        {
            pathBuilder.LineTo(new Point(x, y));
        }
    }

    pathBuilder.Close();
    using var path = pathBuilder.CreatePath();

    builder.DrawPath(path, paint);

    // Add outline
    paint.SetDrawStyle(DrawStyle.Stroke);
    paint.SetStrokeWidth(2.0f);
    paint.SetColor(Color.FromRGBA(0.8f, 0.6f, 0.0f, 1.0f));
    builder.DrawPath(path, paint);

    return builder.CreateDisplayList();
}

static ImpellerDisplayList CreateCircleTemplate()
{
    using var builder = ImpellerDisplayListBuilder.Create();
    using var paint = new ImpellerPaint();

    paint.SetDrawStyle(DrawStyle.Fill);
    paint.SetColor(Color.FromRGBA(0.4f, 0.7f, 1.0f, 1.0f));
    builder.DrawOval(new Rect(0, 0, 40, 40), paint);

    paint.SetDrawStyle(DrawStyle.Stroke);
    paint.SetStrokeWidth(2.0f);
    paint.SetColor(Color.FromRGBA(0.2f, 0.5f, 0.8f, 1.0f));
    builder.DrawOval(new Rect(0, 0, 40, 40), paint);

    return builder.CreateDisplayList();
}
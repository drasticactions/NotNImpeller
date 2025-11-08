
using Impeller;

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Matrix");

using var builder = ImpellerDisplayListBuilder.Create();
using var paint = new ImpellerPaint();

paint.SetColor(Color.FromRGBA(0.95f, 0.95f, 0.95f, 1.0f));
builder.DrawPaint(paint);

int width = 800;
int height = 600;

DrawReferenceGrid(builder, paint, width, height);

// Calculate layout positions
int sectionWidth = width / 3;
int sectionHeight = height / 3;

DrawIdentitySection(builder, paint, 50, 50);

DrawScaleSection(builder, paint, sectionWidth + 50, 50);

DrawRotationSection(builder, paint, sectionWidth * 2 + 50, 50);

DrawSkewSection(builder, paint, 50, sectionHeight + 50);

DrawCombinedSection(builder, paint, sectionWidth + 50, sectionHeight + 50);

DrawTransformOpsSection(builder, paint, sectionWidth * 2 + 50, sectionHeight + 50);

var displayList = builder.CreateDisplayList();

AppRunner.RunApp(displayList);

static void DrawReferenceGrid(ImpellerDisplayListBuilder builder, ImpellerPaint paint, int width, int height)
{
    paint.SetColor(Color.FromRGBA(0.85f, 0.85f, 0.85f, 0.5f));
    paint.SetStrokeWidth(1.0f);
    paint.SetDrawStyle(DrawStyle.Stroke);

    for (int x = 0; x < width; x += 50)
    {
        builder.DrawLine(new Point(x, 0), new Point(x, height), paint);
    }

    for (int y = 0; y < height; y += 50)
    {
        builder.DrawLine(new Point(0, y), new Point(width, y), paint);
    }
}

static void DrawIdentitySection(ImpellerDisplayListBuilder builder, ImpellerPaint paint, float x, float y)
{
    builder.Save();
    builder.Translate(x, y);

    paint.SetColor(Color.FromRGBA(0.2f, 0.4f, 0.8f, 0.2f));
    paint.SetDrawStyle(DrawStyle.Fill);
    builder.DrawRect(new Rect(0, 0, 200, 30), paint);

    builder.ResetTransform();
    builder.Translate(x + 50, y + 60);

    var identityMatrix = builder.GetTransform();

    paint.SetColor(Color.FromRGBA(0.2f, 0.4f, 0.8f, 1.0f));
    paint.SetDrawStyle(DrawStyle.Fill);
    builder.DrawRect(new Rect(0, 0, 80, 60), paint);

    paint.SetColor(Color.FromRGBA(0.1f, 0.2f, 0.4f, 1.0f));
    paint.SetDrawStyle(DrawStyle.Stroke);
    paint.SetStrokeWidth(2.0f);
    builder.DrawRect(new Rect(0, 0, 80, 60), paint);

    builder.Restore();
}

static void DrawScaleSection(ImpellerDisplayListBuilder builder, ImpellerPaint paint, float x, float y)
{
    builder.Save();
    builder.Translate(x, y);

    paint.SetColor(Color.FromRGBA(0.8f, 0.2f, 0.2f, 0.2f));
    paint.SetDrawStyle(DrawStyle.Fill);
    builder.DrawRect(new Rect(0, 0, 200, 30), paint);

    paint.SetColor(Color.FromRGBA(0.8f, 0.2f, 0.2f, 0.3f));
    paint.SetDrawStyle(DrawStyle.Fill);
    builder.DrawRect(new Rect(20, 50, 40, 40), paint);

    builder.Save();
    var scaleMatrix = Matrix.CreateScale(2.0f, 2.0f);
    builder.SetTransform(scaleMatrix);
    builder.Translate(x + 20, y + 50);

    paint.SetColor(Color.FromRGBA(0.8f, 0.2f, 0.2f, 1.0f));
    builder.DrawRect(new Rect(0, 0, 40, 40), paint);

    paint.SetColor(Color.FromRGBA(0.4f, 0.1f, 0.1f, 1.0f));
    paint.SetDrawStyle(DrawStyle.Stroke);
    paint.SetStrokeWidth(2.0f);
    builder.DrawRect(new Rect(0, 0, 40, 40), paint);
    builder.Restore();

    builder.Save();
    var scaleMatrix2 = Matrix.CreateScale(1.5f, 0.75f);
    builder.SetTransform(scaleMatrix2);
    builder.Translate(x + 120, y + 70);

    paint.SetColor(Color.FromRGBA(0.8f, 0.4f, 0.2f, 1.0f));
    paint.SetDrawStyle(DrawStyle.Fill);
    builder.DrawRect(new Rect(0, 0, 40, 40), paint);
    builder.Restore();

    builder.Restore();
}

static void DrawRotationSection(ImpellerDisplayListBuilder builder, ImpellerPaint paint, float x, float y)
{
    builder.Save();
    builder.Translate(x, y);

    paint.SetColor(Color.FromRGBA(0.2f, 0.8f, 0.2f, 0.2f));
    paint.SetDrawStyle(DrawStyle.Fill);
    builder.DrawRect(new Rect(0, 0, 200, 30), paint);

    float[] angles = { 0, 30, 60, 90 };
    float[] colors = { 0.3f, 0.5f, 0.7f, 0.9f };

    for (int i = 0; i < angles.Length; i++)
    {
        builder.Save();

        var rotationMatrix = Matrix.CreateRotation(angles[i] * MathF.PI / 180.0f);
        var translateMatrix = Matrix.CreateTranslation(x + 100, y + 80);
        var combined = translateMatrix.Multiply(rotationMatrix);

        builder.SetTransform(combined);

        paint.SetColor(Color.FromRGBA(0.2f, colors[i], 0.2f, 0.7f));
        paint.SetDrawStyle(DrawStyle.Fill);
        builder.DrawRect(new Rect(-25, -25, 50, 50), paint);

        builder.Restore();
    }

    builder.Restore();
}

static void DrawSkewSection(ImpellerDisplayListBuilder builder, ImpellerPaint paint, float x, float y)
{
    builder.Save();
    builder.Translate(x, y);

    paint.SetColor(Color.FromRGBA(0.8f, 0.2f, 0.8f, 0.2f));
    paint.SetDrawStyle(DrawStyle.Fill);
    builder.DrawRect(new Rect(0, 0, 200, 30), paint);

    paint.SetColor(Color.FromRGBA(0.8f, 0.2f, 0.8f, 0.3f));
    paint.SetDrawStyle(DrawStyle.Fill);
    builder.DrawRect(new Rect(20, 50, 50, 50), paint);

    builder.Save();
    var skewX = Matrix.CreateSkew(0.5f, 0.0f);
    var translateX = Matrix.CreateTranslation(x + 20, y + 50);
    builder.SetTransform(translateX.Multiply(skewX));

    paint.SetColor(Color.FromRGBA(0.8f, 0.2f, 0.8f, 1.0f));
    builder.DrawRect(new Rect(0, 0, 50, 50), paint);

    paint.SetColor(Color.FromRGBA(0.4f, 0.1f, 0.4f, 1.0f));
    paint.SetDrawStyle(DrawStyle.Stroke);
    paint.SetStrokeWidth(2.0f);
    builder.DrawRect(new Rect(0, 0, 50, 50), paint);
    builder.Restore();

    builder.Save();
    var skewY = Matrix.CreateSkew(0.0f, 0.3f);
    var translateY = Matrix.CreateTranslation(x + 120, y + 50);
    builder.SetTransform(translateY.Multiply(skewY));

    paint.SetColor(Color.FromRGBA(0.6f, 0.2f, 0.8f, 1.0f));
    paint.SetDrawStyle(DrawStyle.Fill);
    builder.DrawRect(new Rect(0, 0, 50, 50), paint);
    builder.Restore();

    builder.Restore();
}

static void DrawCombinedSection(ImpellerDisplayListBuilder builder, ImpellerPaint paint, float x, float y)
{
    builder.Save();
    builder.Translate(x, y);

    paint.SetColor(Color.FromRGBA(0.8f, 0.6f, 0.2f, 0.2f));
    paint.SetDrawStyle(DrawStyle.Fill);
    builder.DrawRect(new Rect(0, 0, 200, 30), paint);

    var translate = Matrix.CreateTranslation(x + 100, y + 80);
    var rotate = Matrix.CreateRotation(45.0f * MathF.PI / 180.0f);
    var scale = Matrix.CreateScale(1.5f, 1.5f);

    var combined = translate.Multiply(rotate).Multiply(scale);

    builder.Save();
    builder.SetTransform(combined);

    paint.SetColor(Color.FromRGBA(0.8f, 0.6f, 0.2f, 1.0f));
    paint.SetDrawStyle(DrawStyle.Fill);
    builder.DrawRect(new Rect(-30, -30, 60, 60), paint);

    paint.SetColor(Color.FromRGBA(0.4f, 0.3f, 0.1f, 1.0f));
    paint.SetDrawStyle(DrawStyle.Stroke);
    paint.SetStrokeWidth(3.0f);
    builder.DrawRect(new Rect(-30, -30, 60, 60), paint);
    builder.Restore();

    builder.Restore();
}

static void DrawTransformOpsSection(ImpellerDisplayListBuilder builder, ImpellerPaint paint, float x, float y)
{
    builder.Save();
    builder.Translate(x, y);

    paint.SetColor(Color.FromRGBA(0.2f, 0.8f, 0.8f, 0.2f));
    paint.SetDrawStyle(DrawStyle.Fill);
    builder.DrawRect(new Rect(0, 0, 200, 30), paint);

    // Transform vs SetTransform, does it work?

    builder.Save();
    builder.Translate(20, 60);
    var scaleMatrix = Matrix.CreateScale(1.2f, 1.2f);
    builder.Transform(scaleMatrix); // Appends to existing transform

    paint.SetColor(Color.FromRGBA(0.2f, 0.8f, 0.8f, 1.0f));
    paint.SetDrawStyle(DrawStyle.Fill);
    builder.DrawRect(new Rect(0, 0, 40, 40), paint);
    builder.Restore();

    builder.Save();
    builder.Translate(100, 60); // This will be replaced
    var newMatrix = Matrix.CreateRotation(15.0f * MathF.PI / 180.0f);
    var newTranslate = Matrix.CreateTranslation(x + 100, y + 60);
    builder.SetTransform(newTranslate.Multiply(newMatrix)); // Replaces everything

    paint.SetColor(Color.FromRGBA(0.2f, 0.6f, 0.8f, 1.0f));
    paint.SetDrawStyle(DrawStyle.Fill);
    builder.DrawRect(new Rect(0, 0, 40, 40), paint);
    builder.Restore();

    builder.Save();
    builder.Translate(50, 50);
    builder.Scale(2.0f, 2.0f);
    builder.ResetTransform(); // Clear all transforms
    builder.Translate(x + 20, y + 120);

    paint.SetColor(Color.FromRGBA(0.1f, 0.4f, 0.4f, 1.0f));
    paint.SetDrawStyle(DrawStyle.Fill);
    builder.DrawRect(new Rect(0, 0, 30, 30), paint);
    builder.Restore();

    builder.Restore();
}
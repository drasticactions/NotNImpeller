using Impeller;

Console.WriteLine("Smoke Test");

using var builder = ImpellerDisplayListBuilder.Create();
using var paint = new ImpellerPaint();

paint.SetColor(Impeller.Color.White);
paint.SetDrawStyle(DrawStyle.Fill);
builder.DrawPaint(paint);

paint.SetColor(Impeller.Color.Red);
builder.DrawRect(new Rect(100, 100, 200, 150), paint);

using var displayList = builder.CreateDisplayList();

AppRunner.RunApp(displayList);
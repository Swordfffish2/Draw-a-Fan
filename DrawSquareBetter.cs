using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
internal class DrawSquareBetter
{
    public Window win;
    public DrawSquareBetter()
    {
        float winHeight = 360;
        float winWidth = 640;
        win = new Window
        {
            Height = winHeight,
            Width = winWidth,
            Title = "DrawSquareBetter 1.0",
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
        };
        Canvas canvas = new Canvas
        {
            Background = Brushes.Black,
        };
        int spacing = 8;
        float bottomX = winWidth / 2;
        float bottomY = winHeight;
        for (int x = 0; x <= winWidth; x += spacing)
        {
            AddLine(canvas,
            bottomX, bottomY,
            x, 0);
        }
        win.Content = canvas;
        win.Show();
    }
    void AddLine(Canvas canvas,
    float startX, float startY,
    float endX, float endY)
    {
        Line line = new Line
        {
            StartPoint = new Point(startX, startY),
            EndPoint = new Point(endX, endY),
            Stroke = Brushes.White,
            StrokeThickness = 1.5,
        };
        canvas.Children.Add(line);
    }
}
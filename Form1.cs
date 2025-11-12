using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        this.Paint += MainForm_Paint;
    }

    private void InitializeComponent()
    {
        throw new NotImplementedException();
    }

    private void MainForm_Paint(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;

        
        var lines = new (int x1, int y1, int x2, int y2)[]
        {
        (50, 100, 300, 100),
        (50, 150, 300, 150),
        (50, 200, 300, 200)
        };

        foreach (var line in lines)
        {
            
            using (Pen pen = new Pen(Color.Blue, 2))
            {
                pen.DashStyle = DashStyle.Dash;
                g.DrawLine(pen, line.x1, line.y1, line.x2, line.y2);
            }

            
            DrawPoint(g, line.x1, line.y1);
            DrawPoint(g, line.x2, line.y2);
        }
    }

    
    private void DrawPoint(Graphics g, int x, int y)
    {
        int radius = 4; 
        using (Brush brush = new SolidBrush(Color.Red))
        {
            g.FillEllipse(brush, x - radius, y - radius, radius * 2, radius * 2);
        }
    }
}

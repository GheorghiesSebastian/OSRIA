using System;
using System.Drawing;
using System.Windows.Forms;

public class DpiScaler
{
    public float DpiX { get; private set; }
    public float DpiY { get; private set; }

    public DpiScaler(Form form)
    {
        using (Graphics g = form.CreateGraphics())
        {
            DpiX = g.DpiX;
            DpiY = g.DpiY;
        }
    }

    public void ScaleLabelFont(Label lbl)
    {
        if (lbl == null) return;

        float newSize = lbl.Font.Size;

        if (DpiX <= 96) 
        {
            newSize = lbl.Font.Size; 
        }
        else if (DpiX <= 120) 
        {
            newSize = lbl.Font.Size * 0.90f; 
        }
        else  
        {
            newSize = lbl.Font.Size * 0.80f; 
        }

        lbl.Font = new Font(lbl.Font.FontFamily, newSize, lbl.Font.Style);
    }

    public void ScaleButtonText(Button btn)
    {
        if (btn == null) return;

        float newSize = btn.Font.Size;

        if (DpiX <= 96) // 100% 
        {
            newSize = btn.Font.Size; 
        }
        else if (DpiX <= 120) // 125% 
        {
            newSize = btn.Font.Size * 0.82f; 
        }
        else // 150% 
        {
            newSize = btn.Font.Size * 0.72f; 
        }

        btn.Font = new Font(btn.Font.FontFamily, newSize, btn.Font.Style);
    }
}
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proel
{
    internal class BorderRadius
    {
        public void Radius(Form form)
        {
            int borderRadius = 40;
            GraphicsPath path = new GraphicsPath();
            int arcSize = borderRadius * 2;

            path.StartFigure();
            path.AddArc(new Rectangle(0, 0, arcSize, arcSize), 180, 90);
            path.AddArc(new Rectangle(form.Width - arcSize, 0, arcSize, arcSize), 270, 90);
            path.AddArc(new Rectangle(form.Width - arcSize, form.Height - arcSize, arcSize, arcSize), 0, 90);
            path.AddArc(new Rectangle(0, form.Height - arcSize, arcSize, arcSize), 90, 90);
            path.CloseFigure();
            form.Region = new Region(path);
        }
    }
}

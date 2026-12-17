using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace GrasshopperSnipets.GH_Components
{
    // One 24 px tile per component, with a consistent color for each Templates panel.
    internal static class SnippetBadges
    {
        private const int General = 0x34465A;
        private const int Coding = 0x6840A3;
        private const int Climate = 0x086953;
        private const int Physics = 0xA03728;
        private const int Gis = 0x1C5AA0;
        private const int Learning = 0x8D336E;

        public static readonly Bitmap Browse = Draw("All", General);
        public static readonly Bitmap Launch = Draw("Go", General);
        public static readonly Bitmap Grasshopper = Draw("GH", General);
        public static readonly Bitmap Rhino = Draw("Rh", General);
        public static readonly Bitmap CSharp = Draw("C#", Coding);
        public static readonly Bitmap Python = Draw("Py", Coding);
        public static readonly Bitmap ClimateStudio = Draw("CS", Climate);
        public static readonly Bitmap Cyclops = Draw("Cy", Climate);
        public static readonly Bitmap Eddy = Draw("Ed", Climate);
        public static readonly Bitmap HoneyBee = Draw("HB", Climate);
        public static readonly Bitmap Ladybug = Draw("LB", Climate);
        public static readonly Bitmap FlexHopper = Draw("FH", Physics);
        public static readonly Bitmap Kangaroo = Draw("Kg", Physics);
        public static readonly Bitmap Karamba = Draw("Ka", Physics);
        public static readonly Bitmap Heron = Draw("He", Gis);
        public static readonly Bitmap Urbano = Draw("Ur", Gis);
        public static readonly Bitmap LunchboxML = Draw("ML", Learning);
        public static readonly Bitmap Owle = Draw("Ow", Learning);
        public static readonly Bitmap Isopod = Draw("Is", 0x006C7B);
        public static readonly Bitmap Revit = Draw("Rv", 0x3949A0);
        public static readonly Bitmap VRay = Draw("VR", 0x8D5205);

        private static Bitmap Draw(string label, int rgb)
        {
            var tile = new Bitmap(24, 24);
            using var g = Graphics.FromImage(tile);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var page = new GraphicsPath();
            page.AddArc(0.5f, 0.5f, 6, 6, 180, 90);
            page.AddLine(18.5f, 0.5f, 23.5f, 5.5f);
            page.AddArc(17.5f, 17.5f, 6, 6, 0, 90);
            page.AddArc(0.5f, 17.5f, 6, 6, 90, 90);
            page.CloseFigure();
            using var paper = new SolidBrush(Color.FromArgb(rgb >> 16, rgb >> 8 & 255, rgb & 255));
            g.FillPath(paper, page);
            using var fold = new SolidBrush(Color.FromArgb(110, Color.White));
            g.FillPolygon(fold, new PointF[] { new(18.5f, 0.5f), new(18.5f, 5.5f), new(23.5f, 5.5f) });

            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            using var font = new Font("Segoe UI", 12, FontStyle.Bold, GraphicsUnit.Pixel);
            using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(label, font, Brushes.White, new PointF(12f, 12.5f), format);
            return tile;
        }
    }
}

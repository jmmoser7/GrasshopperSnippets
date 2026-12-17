using System;
using System.Drawing;
using System.Windows.Forms;
using GH_IO.Serialization;
using Grasshopper.GUI;
using Grasshopper.GUI.Canvas;

namespace GrasshopperSnipets.UIWidgets
{
    public class MenuButton : GH_Attr_Widget
    {
        private Rectangle _buttonBounds;
        private Size _buttonSize;
        private string _buttonText;
        private bool _isPressed;

        public event EventHandler ButtonClicked;

        public string ButtonText
        {
            get { return _buttonText; }
            set { _buttonText = value; }
        }

        public MenuButton(int index, string id, string text)
            : base(index, id)
        {
            _buttonText = text;
            _buttonSize = new Size(100, 24);
        }

        public override SizeF ComputeMinSize()
        {
            if (Parent != null && Parent.Parent != null) // Try to fill width if possible?
            {
                // Difficult to get parent width here correctly during layout phase 
                // without circular dependency or more complex layout logic.
                // For now, we stick to text size.
            }

            Size size = TextRenderer.MeasureText(_buttonText, WidgetServer.Instance.TextFont);
            // Add padding
            int width = size.Width + 20; 
            int height = size.Height + 10;
            return new SizeF(width, height);
        }

        public override void PostUpdateBounds(out float outHeight)
        {
            outHeight = ComputeMinSize().Height;
        }

        public override void Layout()
        {
            // Use the full width available to the widget
            _buttonBounds = new Rectangle(
                (int)base.CanvasPivot.X, 
                (int)base.CanvasPivot.Y, 
                (int)base.Width, 
                (int)base.Height
            );
        }

        public override void Render(WidgetRenderArgs args)
        {
            GH_Canvas canvas = args.Canvas;
            Graphics graphics = canvas.Graphics;
            
            if (args.Channel == WidgetChannel.Object)
            {
                GH_Capsule capsule = GH_Capsule.CreateTextCapsule(
                    _buttonBounds, 
                    _buttonBounds, 
                    GH_Palette.Black, 
                    _buttonText, 
                    WidgetServer.Instance.TextFont, 
                    2, 
                    5
                );

                capsule.Render(graphics, _isPressed, false, false);
                capsule.Dispose();
            }
        }

        public override GH_ObjectResponse RespondToMouseDown(GH_Canvas sender, GH_CanvasMouseEvent e)
        {
            if (_buttonBounds.Contains((int)e.CanvasX, (int)e.CanvasY))
            {
                _isPressed = true;
                sender.Refresh();
                return GH_ObjectResponse.Capture;
            }
            return GH_ObjectResponse.Ignore;
        }

        public override GH_ObjectResponse RespondToMouseUp(GH_Canvas sender, GH_CanvasMouseEvent e)
        {
            if (_isPressed)
            {
                _isPressed = false;
                sender.Refresh();
                
                if (_buttonBounds.Contains((int)e.CanvasX, (int)e.CanvasY))
                {
                    ButtonClicked?.Invoke(this, EventArgs.Empty);
                }
                return GH_ObjectResponse.Release;
            }
            return GH_ObjectResponse.Ignore;
        }

        public override GH_ObjectResponse RespondToMouseMove(GH_Canvas sender, GH_CanvasMouseEvent e)
        {
            return GH_ObjectResponse.Ignore;
        }

        public override bool Write(GH_IWriter writer)
        {
            return true;
        }

        public override bool Read(GH_IReader reader)
        {
            return true;
        }
    }
}


using System;

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace SourceGit.Views
{
    public class ColorPicker : Control
    {
        public static readonly DirectProperty<ColorPicker, uint> ValueProperty =
            AvaloniaProperty.RegisterDirect<ColorPicker, uint>(
                nameof(Value),
                static o => o.Value,
                static (o, v) => o.Value = v);

        public uint Value
        {
            get => _value;
            set => SetAndRaise(ValueProperty, ref _value, value);
        }

        // Three rows of vivid, high-saturation colors spanning red -> orange -> yellow -> green -> cyan -> blue -> purple -> pink.
        private static readonly Color[,] COLOR_TABLE = new[,]
        {
            {
                Color.FromArgb(255, 255,  59,  48), /* #FF3B30 */
                Color.FromArgb(255, 255, 149,   0), /* #FF9500 */
                Color.FromArgb(255, 255, 204,   0), /* #FFCC00 */
                Color.FromArgb(255,  52, 199,  89), /* #34C759 */
                Color.FromArgb(255,   0, 199, 190), /* #00C7BE */
                Color.FromArgb(255,   0, 120, 215), /* #0078D7 */
                Color.FromArgb(255, 175,  82, 222), /* #AF52DE */
                Color.FromArgb(255, 255,  45,  85), /* #FF2D55 */
            },
            {
                Color.FromArgb(255, 215,   0,  21), /* #D70015 */
                Color.FromArgb(255, 194, 106,   0), /* #C26A00 */
                Color.FromArgb(255, 179, 134,   0), /* #B38600 */
                Color.FromArgb(255,  36, 138,  61), /* #248A3D */
                Color.FromArgb(255,   0, 138, 138), /* #008A8A */
                Color.FromArgb(255,   0,  88, 204), /* #0058CC */
                Color.FromArgb(255, 137,  68, 199), /* #8944C7 */
                Color.FromArgb(255, 204,  14, 107), /* #CC0E6B */
            },
            {
                Color.FromArgb(255, 140,  14,  28), /* #8C0E1C */
                Color.FromArgb(255, 122,  66,   0), /* #7A4200 */
                Color.FromArgb(255, 107,  81,   0), /* #6B5100 */
                Color.FromArgb(255,  20,  92,  42), /* #145C2A */
                Color.FromArgb(255,   0,  94,  99), /* #005E63 */
                Color.FromArgb(255,   0,  62, 143), /* #003E8F */
                Color.FromArgb(255,  91,  42, 140), /* #5B2A8C */
                Color.FromArgb(255, 138,  10,  73), /* #8A0A49 */
            }
        };

        public override void Render(DrawingContext context)
        {
            base.Render(context);

            // Color table.
            {
                // Colors
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 8; j++)
                        context.FillRectangle(new SolidColorBrush(COLOR_TABLE[i, j]), new Rect(j * 32, i * 32, 32, 32));
                }

                // Borders
                var border = this.FindResource("Brush.Border0") as IBrush;
                var pen = new Pen(border, 0.4);
                for (int i = 1; i < 3; i++)
                    context.DrawLine(pen, new Point(0, i * 32), new Point(256, i * 32));
                for (int j = 1; j < 8; j++)
                    context.DrawLine(pen, new Point(j * 32, 0), new Point(j * 32, 96));

                // Selected
                if (_highlightedTableRect is { } rect)
                    context.DrawRectangle(new Pen(Brushes.White, 2), rect);
            }

            // Palette picker
            {
                context.DrawRectangle(Brushes.Transparent, null, new Rect(0, 104, 256, 32), 4, 4, _shadow);

                context.DrawRectangle(new SolidColorBrush(_darkestColor), null, _darkestRect);
                context.FillRectangle(new SolidColorBrush(_darkerColor), _darkerRect);
                context.FillRectangle(new SolidColorBrush(_darkColor), _darkRect);
                context.FillRectangle(new SolidColorBrush(_lightColor), _lightRect);
                context.FillRectangle(new SolidColorBrush(_lighterColor), _lighterRect);
                context.DrawRectangle(new SolidColorBrush(_lightestColor), null, _lightestRect);

                context.DrawRectangle(new SolidColorBrush(_color), null, new Rect(96, 100, 64, 40), 4, 4, _shadow);
            }
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);

            if (change.Property == ValueProperty)
            {
                UpdateColors();
                InvalidateVisual();
            }
        }

        protected override void OnDataContextChanged(EventArgs e)
        {
            base.OnDataContextChanged(e);
            _highlightedTableRect = null;
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            return new Size(256, 144);
        }

        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            base.OnPointerPressed(e);

            var p = e.GetPosition(this);
            if (_colorTableRect.Contains(p))
            {
                var col = (int)Math.Floor(p.X / 32.0);
                var row = (int)Math.Floor(p.Y / 32.0);
                var rect = new Rect(col * 32 + 2, row * 32 + 2, 28, 28);
                if (!rect.Equals(_highlightedTableRect))
                {
                    _highlightedTableRect = rect;
                    Value = COLOR_TABLE[row, col].ToUInt32();
                }

                return;
            }

            if (_darkestRect.Rect.Contains(p))
            {
                _highlightedTableRect = null;
                Value = _darkestColor.ToUInt32();
            }
            else if (_darkerRect.Contains(p))
            {
                _highlightedTableRect = null;
                Value = _darkerColor.ToUInt32();
            }
            else if (_darkRect.Contains(p))
            {
                _highlightedTableRect = null;
                Value = _darkColor.ToUInt32();
            }
            else if (_lightRect.Contains(p))
            {
                _highlightedTableRect = null;
                Value = _lightColor.ToUInt32();
            }
            else if (_lighterRect.Contains(p))
            {
                _highlightedTableRect = null;
                Value = _lighterColor.ToUInt32();
            }
            else if (_lightestRect.Rect.Contains(p))
            {
                _highlightedTableRect = null;
                Value = _lightestColor.ToUInt32();
            }
        }

        private void UpdateColors()
        {
            _color = Color.FromUInt32(_value);

            var hsvColor = _color.ToHsv();
            _darkestColor = GetNextColor(hsvColor, -0.4);
            _darkerColor = GetNextColor(hsvColor, -0.25);
            _darkColor = GetNextColor(hsvColor, -0.1);
            _lightColor = GetNextColor(hsvColor, 0.1);
            _lighterColor = GetNextColor(hsvColor, 0.25);
            _lightestColor = GetNextColor(hsvColor, 0.4);
        }

        private Color GetNextColor(HsvColor c, double step)
        {
            var v = Math.Clamp(c.V + step, 0, 1);
            v = Math.Round(v, 2);

            var newColor = new HsvColor(c.A, c.H, c.S, v);
            return newColor.ToRgb();
        }

        private uint _value = 0;
        private BoxShadows _shadow = BoxShadows.Parse("0 0 6 0 #A9000000");

        private Rect _colorTableRect = new(0, 0, 32 * 8, 32 * 3);
        private RoundedRect _darkestRect = new(new Rect(0, 104, 32, 32), new CornerRadius(4, 0, 0, 4));
        private Rect _darkerRect = new(32, 104, 32, 32);
        private Rect _darkRect = new(64, 104, 32, 32);
        private Rect _lightRect = new(160, 104, 32, 32);
        private Rect _lighterRect = new(192, 104, 32, 32);
        private RoundedRect _lightestRect = new(new Rect(224, 104, 32, 32), new CornerRadius(0, 4, 4, 0));
        private Rect? _highlightedTableRect = null;

        private Color _darkestColor;
        private Color _darkerColor;
        private Color _darkColor;
        private Color _color;
        private Color _lightColor;
        private Color _lighterColor;
        private Color _lightestColor;
    }
}

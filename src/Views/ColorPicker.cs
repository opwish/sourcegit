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

        // Three rows of soft, low-saturation colors spanning rose -> apricot -> sand -> sage -> teal -> slate -> lavender -> mauve.
        private static readonly Color[,] COLOR_TABLE = new[,]
        {
            {
                Color.FromArgb(255, 197, 138, 138), /* #C58A8A */
                Color.FromArgb(255, 199, 155, 114), /* #C79B72 */
                Color.FromArgb(255, 194, 178, 121), /* #C2B279 */
                Color.FromArgb(255, 134, 169, 145), /* #86A991 */
                Color.FromArgb(255, 118, 165, 165), /* #76A5A5 */
                Color.FromArgb(255, 120, 147, 181), /* #7893B5 */
                Color.FromArgb(255, 156, 138, 181), /* #9C8AB5 */
                Color.FromArgb(255, 181, 135, 163), /* #B587A3 */
            },
            {
                Color.FromArgb(255, 169, 111, 111), /* #A96F6F */
                Color.FromArgb(255, 169, 130,  95), /* #A9825F */
                Color.FromArgb(255, 168, 149,  98), /* #A89562 */
                Color.FromArgb(255, 107, 142, 118), /* #6B8E76 */
                Color.FromArgb(255,  95, 137, 137), /* #5F8989 */
                Color.FromArgb(255,  96, 125, 160), /* #607DA0 */
                Color.FromArgb(255, 132, 115, 160), /* #8473A0 */
                Color.FromArgb(255, 154, 116, 142), /* #9A748E */
            },
            {
                Color.FromArgb(255, 131,  87,  87), /* #835757 */
                Color.FromArgb(255, 130, 102,  72), /* #826648 */
                Color.FromArgb(255, 127, 112,  71), /* #7F7047 */
                Color.FromArgb(255,  82, 111,  92), /* #526F5C */
                Color.FromArgb(255,  74, 106, 106), /* #4A6A6A */
                Color.FromArgb(255,  74,  96, 124), /* #4A607C */
                Color.FromArgb(255, 102,  89, 126), /* #66597E */
                Color.FromArgb(255, 120,  91, 112), /* #785B70 */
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

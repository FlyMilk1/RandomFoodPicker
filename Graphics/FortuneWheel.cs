using Microsoft.Maui.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RandomFoodPicker.Graphics
{
    public class FortuneWheel : IDrawable
    {
        private readonly List<string> _segments;
        private readonly List<Color> _segmentColors;
        private float _currentRotation = 0f;
        private float _targetRotation = 0f;
        private bool _isSpinning = false;
        private float _spinDuration = 2.5f;  // Total spin duration in seconds
        private float _spinElapsedTime = 0f;
        private float _spinStartRotation = 0f;
        

        // Customizable properties
        public Color PointerColor { get; set; } = Colors.Red;
        public Color TextColor { get; set; } = Colors.White;
        public Color BorderColor { get; set; } = Colors.Black;
        public float BorderWidth { get; set; } = 3f;
        public float TextSize { get; set; } = 14f;

        public string? SelectedSegment { get; private set; }

        public FortuneWheel(List<string> segments, List<Color>? colors = null)
        {
            _segments = segments ?? new List<string>();

            if (colors != null && colors.Count == _segments.Count)
            {
                _segmentColors = colors;
            }
            else
            {
                _segmentColors = GenerateDefaultColors(_segments.Count);
            }
        }

        public static List<Color> GenerateDefaultColors(int count)
        {
            var colors = new List<Color>();
            var baseColors = new[]
            {
                Colors.OrangeRed,
                Colors.Gold,
                Colors.Lime,
                Colors.CornflowerBlue,
                Colors.Magenta,
                Colors.Cyan,
                Colors.Tomato,
                Colors.MediumSeaGreen,
                Colors.HotPink,
                Colors.LimeGreen,
                Colors.DeepSkyBlue,
                Colors.Orange
            };

            for (int i = 0; i < count; i++)
            {
                colors.Add(baseColors[i % baseColors.Length]);
            }

            return colors;
        }

        public void Spin(string? targetSegment = null)
        {
            if (_isSpinning) return;

            _isSpinning = true;
            _spinElapsedTime = 0f;
            _spinStartRotation = _currentRotation;

            // Pick target segment and set it immediately
            int targetIndex = string.IsNullOrEmpty(targetSegment) 
                ? new Random().Next(_segments.Count) 
                : _segments.IndexOf(targetSegment);

            if (targetIndex < 0) targetIndex = 0;

            SelectedSegment = _segments[targetIndex];

            // Calculate target rotation to land on the picked segment.
            // Segment centers are measured from top (0°), clockwise.
            // The top pointer also indicates 0°, so desired wheel rotation is -segmentMiddleAngle.
            float segmentAngle = 360f / _segments.Count;
            float segmentMiddleAngle = targetIndex * segmentAngle + segmentAngle / 2f;
            float desiredNormalizedRotation = (360f - segmentMiddleAngle) % 360f;

            float normalizedCurrent = ((_spinStartRotation % 360f) + 360f) % 360f;
            float distanceToTarget = (desiredNormalizedRotation - normalizedCurrent + 360f) % 360f;

            if (distanceToTarget < 0.1f)
                distanceToTarget = 360f;

            float randomSpins = new Random().Next(2, 5) * 360f;
            _targetRotation = _spinStartRotation + randomSpins + distanceToTarget;
        }

        public void Update()
        {
            if (!_isSpinning) return;

            _spinElapsedTime += 0.016f;  // ~60 FPS (16ms per frame)

            if (_spinElapsedTime >= _spinDuration)
            {
                _currentRotation = _targetRotation;
                _isSpinning = false;
                _currentRotation = _currentRotation % 360f;
                if (_currentRotation < 0)
                    _currentRotation += 360f;
            }
            else
            {
                // Easing function: ease-out cubic for smooth deceleration
                float progress = _spinElapsedTime / _spinDuration;
                float easedProgress = 1f - MathF.Pow(1f - progress, 3f);

                _currentRotation = _spinStartRotation + (_targetRotation - _spinStartRotation) * easedProgress;
            }
        }

        public bool IsSpinning => _isSpinning;

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            // Center of the wheel
            float centerX = dirtyRect.Center.X;
            float centerY = dirtyRect.Center.Y;
            float radius = Math.Min(dirtyRect.Width, dirtyRect.Height) / 2 - 20;

            // Draw pointer at top (before rotating)
            DrawPointer(canvas, centerX, centerY - radius - 10);

            canvas.SaveState();

            // Draw wheel segments
            canvas.Translate(centerX, centerY);
            canvas.Rotate(_currentRotation);

            float segmentAngle = 360f / _segments.Count;

            for (int i = 0; i < _segments.Count; i++)
            {
                DrawSegment(canvas, i, segmentAngle, radius);
            }

            canvas.RestoreState();

            // Draw center circle
            canvas.FillColor = Colors.White;
            canvas.FillCircle(centerX, centerY, radius * 0.12f);
            canvas.StrokeColor = BorderColor;
            canvas.StrokeSize = BorderWidth;
            canvas.DrawCircle(centerX, centerY, radius * 0.12f);
        }

        private void DrawSegment(ICanvas canvas, int index, float segmentAngle, float radius)
        {
            var path = new PathF();

            float startAngle = index * segmentAngle;
            float endAngle = (index + 1) * segmentAngle;

            // Move to center
            path.MoveTo(0, 0);

            // Draw arc with fewer steps for better performance
            int steps = 8;
            for (int i = 0; i <= steps; i++)
            {
                float angle = startAngle + (endAngle - startAngle) * (i / (float)steps);
                float rad = angle * (MathF.PI / 180f);
                float x = radius * MathF.Sin(rad);
                float y = -radius * MathF.Cos(rad);

                if (i == 0)
                    path.LineTo(x, y);
                else
                    path.LineTo(x, y);
            }

            path.Close();

            // Fill segment
            canvas.FillColor = _segmentColors[index];
            canvas.FillPath(path);

            // Draw border
            canvas.StrokeColor = BorderColor;
            canvas.StrokeSize = BorderWidth;
            canvas.DrawPath(path);

            // Draw text
            DrawSegmentText(canvas, index, segmentAngle, radius);
        }

        private void DrawSegmentText(ICanvas canvas, int index, float segmentAngle, float radius)
        {
            float middleAngleDegrees = index * segmentAngle + segmentAngle / 2;
            float middleAngleRad = middleAngleDegrees * (MathF.PI / 180f);

            float textRadius = radius * 0.65f;
            float textX = textRadius * MathF.Sin(middleAngleRad);
            float textY = -textRadius * MathF.Cos(middleAngleRad);

            canvas.SaveState();
            canvas.Translate(textX, textY);
            canvas.Rotate(middleAngleDegrees+90);

            canvas.FontSize = TextSize;
            canvas.FontColor = TextColor;

            var text = _segments[index];
            // Draw text offset upward in the rotated frame (positioned along the segment)
            canvas.DrawString(text, -TextSize*3, -TextSize / 2 - 5, 130, TextSize + 10, HorizontalAlignment.Center, VerticalAlignment.Center);

            canvas.RestoreState();
        }

        private void DrawPointer(ICanvas canvas, float x, float y)
        {
            var path = new PathF();
            float pointerWidth = 30;
            float pointerHeight = 40;

            path.MoveTo(x, y); // Top point
            path.LineTo(x - pointerWidth / 2, y - pointerHeight); // Top left
            path.LineTo(x + pointerWidth / 2, y - pointerHeight); // Top right
            path.Close();

            canvas.FillColor = PointerColor;
            canvas.FillPath(path);
            canvas.StrokeColor = BorderColor;
            canvas.StrokeSize = BorderWidth;
            canvas.DrawPath(path);
        }

        public void SetColors(List<Color> colors)
        {
            if (colors != null && colors.Count == _segments.Count)
            {
                for (int i = 0; i < colors.Count; i++)
                {
                    _segmentColors[i] = colors[i];
                }
            }
        }

        public void SetSpinSpeed(float speed)
        {
            _spinDuration = Math.Max(1f, Math.Min(50f, speed));
        }

        public float GetSpinSpeed() => _spinDuration;

        public List<string> GetSegments() => new List<string>(_segments);

        public List<Color> GetColors() => new List<Color>(_segmentColors);
    }
}

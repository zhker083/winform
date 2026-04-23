using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SmoothBatteryControl
{
    public class AdvancedBatteryControl : Control
    {
        // 动画参数
        private float _currentLevel;        // 当前动画电量
        private int _targetLevel;           // 目标电量
        private Timer _animationTimer;      // 动画计时器
        private const float AnimationSpeed = 0.3f; // 动画速度
        private Font batteryFont=new Font("Arial", 9, FontStyle.Bold);//电池字体

        public Font BatteryFont 
        {
            get 
            {
                return batteryFont;
            }
            set 
            {
                batteryFont = value;
                this.Invalidate();
            }
        }

        // 样式参数
        private Color[] _gradientColors = new Color[]
        {
            Color.FromArgb(255, 220, 50, 50),   // 红色
            Color.FromArgb(255, 255, 200, 50),   // 黄色
            Color.FromArgb(56,188,103)    // 绿色
        };

        private int _cornerRadius = 8;          // 圆角半径
        private Color _borderColor = Color.FromArgb(100, 100, 100); // 边框颜色
        private Color _glowColor = Color.FromArgb(80, 255, 255, 255); // 高光颜色

        public AdvancedBatteryControl()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.UserPaint, true);

            // 初始化动画系统
            _animationTimer = new Timer { Interval = 16 }; // ~60 FPS
            _animationTimer.Tick += (s, e) => UpdateAnimation();
            _currentLevel = _targetLevel = 50;
        }

        /// <summary>
        /// 当前电量（0-100）
        /// </summary>
        public int BatteryLevel
        {
            get => _targetLevel;
            set
            {

                _targetLevel = value;
                if (!_animationTimer.Enabled) _animationTimer.Start();
            }
        }

        private void UpdateAnimation()
        {
            // 平滑过渡动画
            _currentLevel += (_targetLevel - _currentLevel) * AnimationSpeed;

            if (Math.Abs(_currentLevel - _targetLevel) < 0.5f)
            {
                _currentLevel = _targetLevel;
                _animationTimer.Stop();
            }

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            // 1. 计算布局参数
            var padding = Height / 15f;
            var terminalWidth = Width / 8f;
            var mainRect = new RectangleF(
                padding,
                padding,
                Width - terminalWidth - padding * 2,
                Height - padding * 2);

            // 2. 绘制电池主体
            using (var path = CreateRoundedRect(mainRect, _cornerRadius))
            {
                // 绘制背景
                using (var brush = new SolidBrush(Color.FromArgb(50, 50, 50)))
                    g.FillPath(brush, path);

                // 绘制电量填充
                if (_currentLevel > 0)
                {
                    var fillWidth = mainRect.Width * _currentLevel / 100f;
                    var fillRect = new RectangleF(
                        mainRect.Left + padding / 2,
                        mainRect.Top + padding / 2,
                        fillWidth - padding,
                        mainRect.Height - padding);

                    using (var fillBrush = CreateGradientBrush(fillRect))
                        g.FillRectangle(fillBrush, fillRect);
                }

                // 绘制边框
                using (var pen = new Pen(_borderColor, padding / 2))
                    g.DrawPath(pen, path);
            }

            // 3. 绘制电池正极
            var terminalRect = new RectangleF(
                mainRect.Right,
                mainRect.Top + mainRect.Height * 0.3f,
                terminalWidth,
                mainRect.Height * 0.4f);

            using (var brush = new LinearGradientBrush(
                terminalRect,
                Color.FromArgb(150, 150, 150),
                Color.FromArgb(100, 100, 100),
                0f))
            {
                g.FillRectangle(brush, terminalRect);
            }

            // 4. 绘制高光效果
            using (var glowPath = new GraphicsPath())
            {
                glowPath.AddEllipse(-mainRect.Width * 0.3f, -mainRect.Height * 0.5f,
                                   mainRect.Width * 1.6f, mainRect.Height * 2f);
                using (var glowBrush = new PathGradientBrush(glowPath))
                {
                    glowBrush.CenterColor = _glowColor;
                    glowBrush.SurroundColors = new[] { Color.Transparent };
                    g.FillRectangle(glowBrush, mainRect);
                }
            }

            // 5. 绘制动态文字
            DrawAnimatedText(g, mainRect);
        }

        private Brush CreateGradientBrush(RectangleF rect)
        {
            // 根据电量计算颜色插值
            var colorPosition = _currentLevel / 100f;
            Color startColor, endColor;

            if (colorPosition < 0.2f)
            {
                startColor = _gradientColors[0];
                endColor = _gradientColors[1];
                colorPosition /= 0.2f;
            }
            else if (colorPosition < 0.5f)
            {
                startColor = _gradientColors[1];
                endColor = _gradientColors[1];
                colorPosition = 1;
            }
            else
            {
                startColor = _gradientColors[1];
                endColor = _gradientColors[2];
                colorPosition = (colorPosition - 0.5f) / 0.5f;
            }

            // 颜色插值
            var r = (int)(startColor.R + (endColor.R - startColor.R) * colorPosition);
            var g = (int)(startColor.G + (endColor.G - startColor.G) * colorPosition);
            var b = (int)(startColor.B + (endColor.B - startColor.B) * colorPosition);

            return new LinearGradientBrush(
                rect,
                Color.FromArgb(255, r, g, b),
                Color.FromArgb(200, r, g, b),
                LinearGradientMode.Vertical);
        }

        private void DrawAnimatedText(Graphics g, RectangleF mainRect)
        {
            var text = $"{_targetLevel}%";
            var fontSize = mainRect.Height * 0.4f;

            // 文字缩放动画
         /*   var scale = 1f + 0.1f * (1 - Math.Abs(_currentLevel - _targetLevel) / 100f);

            using (var font = new Font("Arial", fontSize * scale, FontStyle.Bold))*/
            using (var format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            {
                // 文字阴影
                using (var shadowBrush = new SolidBrush(Color.FromArgb(100, 0, 0, 0)))
                    g.DrawString(text, batteryFont, shadowBrush,
                               new RectangleF(mainRect.X, mainRect.Y + 2,
                                            mainRect.Width, mainRect.Height), format);

                // 主文字
                using (var textBrush = new SolidBrush(Color.White))
                    g.DrawString(text, batteryFont, textBrush, mainRect, format);
            }
        }

        private GraphicsPath CreateRoundedRect(RectangleF rect, float radius)
        {
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            _cornerRadius = (int)(Height / 8f);
            Invalidate();
        }
    }
}
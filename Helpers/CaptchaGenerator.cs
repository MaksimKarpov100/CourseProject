using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace BoardGame_Store
{
    public class CaptchaGenerator
    {
        private string currentCode = "";
        private Random rnd = new Random();
        private int currentVariant = 0; // 0..4

        public Image Generate()
        {
            string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            currentCode = "";

            // Генерируем ровно 4 символа (по заданию)
            for (int i = 0; i < 4; i++)
            {
                currentCode += chars[rnd.Next(chars.Length)];
            }

            int width = 200;
            int height = 60;
            Bitmap bmp = new Bitmap(width, height);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.FillRectangle(Brushes.LightGray, 0, 0, width, height);

                // 5 вариантов отрисовки
                if (currentVariant == 0) DrawVariant1(g, width, height);
                else if (currentVariant == 1) DrawVariant2(g, width, height);
                else if (currentVariant == 2) DrawVariant3(g, width, height);
                else if (currentVariant == 3) DrawVariant4(g, width, height);
                else DrawVariant5(g, width, height);
            }

            // Переключаем вариант для следующего клика
            currentVariant = (currentVariant + 1) % 5;
            return bmp;
        }

        private void DrawVariant1(Graphics g, int w, int h) { DrawBase(g, w, h, false, false); } // 1. Легкий шум
        private void DrawVariant2(Graphics g, int w, int h) { DrawBase(g, w, h, true, false); }  // 2. С линиями
        private void DrawVariant3(Graphics g, int w, int h) { DrawBase(g, w, h, false, true); }  // 3. Перечеркнутый
        private void DrawVariant4(Graphics g, int w, int h) { DrawBase(g, w, h, true, true); }   // 4. Линии + перечеркивание
        private void DrawVariant5(Graphics g, int w, int h) // 5. Сильный шум (точки)
        {
            for (int i = 0; i < 800; i++)
            {
                g.DrawEllipse(new Pen(Color.Gray), rnd.Next(w), rnd.Next(h), 1, 1);
            }
            DrawBase(g, w, h, false, false);
        }

        private void DrawBase(Graphics g, int w, int h, bool drawLines, bool crossOut)
        {
            // Шум
            for (int i = 0; i < 100; i++)
                g.DrawEllipse(new Pen(Color.DarkGray), rnd.Next(w), rnd.Next(h), 2, 2);

            int startX = 20;
            foreach (char c in currentCode)
            {
                GraphicsState state = g.Save();
                int offsetY = rnd.Next(-15, 15);
                float angle = rnd.Next(-30, 30);
                string[] fonts = { "Arial", "Times New Roman", "Courier New", "Verdana" };

                using (Font font = new Font(fonts[rnd.Next(fonts.Length)], rnd.Next(24, 32), FontStyle.Bold | FontStyle.Italic))
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(rnd.Next(0, 100), rnd.Next(0, 100), rnd.Next(0, 100))))
                {
                    g.TranslateTransform(startX, h / 2 + offsetY);
                    g.RotateTransform(angle);
                    g.DrawString(c.ToString(), font, brush, -10, -20);
                }
                g.Restore(state);
                startX += 45;
            }

            if (drawLines)
            {
                for (int i = 0; i < 4; i++)
                    g.DrawLine(new Pen(Color.Gray, 2), 0, rnd.Next(h), w, rnd.Next(h));
            }

            if (crossOut)
            {
                g.DrawLine(new Pen(Color.Red, 2), 0, 0, w, h);
                g.DrawLine(new Pen(Color.Red, 2), w, 0, 0, h);
            }
        }

        public bool Validate(string input)
        {
            return !string.IsNullOrEmpty(input) && input.Trim().ToUpper() == currentCode;
        }
    }
}
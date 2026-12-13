using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace OOP3_Lab
{
    public partial class Form1 : Form
    {
        private MyStorage storage = new MyStorage();
        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;
            Paint += Form1_Paint;
            MouseClick += Form1_MouseClick;
            KeyDown += Form1_KeyDown;
        }
        private void Form1_Paint(object? sender, PaintEventArgs e)
        {
            for (int i = 0; i < storage.GetCount(); i++)
            {
                storage.GetObject(i).Draw(e.Graphics);
            }
        }
        private void Form1_MouseClick(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            bool ctrlPressed = (Control.ModifierKeys & Keys.Control) == Keys.Control;
            bool circleFound = false;

            for (int i = storage.GetCount() - 1; i >= 0; i--)
            {
                CCircle circle = storage.GetObject(i);

                if (circle.Contains(e.Location))
                {
                    circleFound = true;

                    if (ctrlPressed)
                    {
                        circle.ToggleSelection();
                    }
                    else
                    {
                        for (int j = 0; j < storage.GetCount(); j++)
                            storage.GetObject(j).SetSelected(false);

                        circle.SetSelected(true);
                    }

                    break;
                }
            }

            if (!circleFound)
            {
                if (!ctrlPressed)
                {
                    for (int i = 0; i < storage.GetCount(); i++)
                        storage.GetObject(i).SetSelected(false);
                }

                CCircle circle = new CCircle(e.X, e.Y);
                circle.SetSelected(true);
                storage.Add(circle);
            }

            Invalidate();
        }
        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                for (int i = storage.GetCount() - 1; i >= 0; i--)
                {
                    if (storage.GetObject(i).IsSelected())
                        storage.RemoveAt(i);
                }

                Invalidate();
            }
        }
    }
    class CCircle
    {
        private int x;
        private int y;
        private const int radius = 20;
        private bool isSelected = false;

        public CCircle(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public void Draw(Graphics graphics)
        {
            Pen pen;

            if (isSelected)
                pen = new Pen(Color.Red, 2);
            else
                pen = new Pen(Color.Black, 2);

            graphics.DrawEllipse(pen, x - radius, y - radius,
                radius * 2, radius * 2);

            pen.Dispose();
        }

        public bool Contains(Point point)
        {
            int dx = point.X - x;
            int dy = point.Y - y;

            return dx * dx + dy * dy <= radius * radius;
        }

        public void SetSelected(bool selected)
        {
            isSelected = selected;
        }

        public void ToggleSelection()
        {
            isSelected = !isSelected;
        }

        public bool IsSelected()
        {
            return isSelected;
        }
    }

    class MyStorage
    {
        private List<CCircle> circles = new List<CCircle>();

        public int GetCount()
        {
            return circles.Count;
        }

        public void Add(CCircle circle)
        {
            circles.Add(circle);
        }

        public CCircle GetObject(int index)
        {
            return circles[index];
        }

        public void RemoveAt(int index)
        {
            circles.RemoveAt(index);
        }
    }
}

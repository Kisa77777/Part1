using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace OOP3_Lab
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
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

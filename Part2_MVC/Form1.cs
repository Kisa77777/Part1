namespace Part2_MVC
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
    }
    class Model
    {
        public const int MinValue = 0;
        public const int MaxValue = 100;

        private int a = 20;
        private int b = 40;
        private int c = 60;

        public int A
        {
            get { return a; }
        }

        public int B
        {
            get { return b; }
        }

        public int C
        {
            get { return c; }
        }

        public event EventHandler? Changed;

        public void SetA(int value)
        {
            value = Math.Clamp(value, MinValue, MaxValue);

            int newA = value;
            int newB = Math.Max(b, newA);
            int newC = Math.Max(c, newB);

            if (a == newA && b == newB && c == newC)
                return;

            a = newA;
            b = newB;
            c = newC;

            Changed?.Invoke(this, EventArgs.Empty);
        }

        public void SetB(int value)
        {
            value = Math.Clamp(value, a, c);

            if (b == value)
                return;

            b = value;

            Changed?.Invoke(this, EventArgs.Empty);
        }

        public void SetC(int value)
        {
            value = Math.Clamp(value, MinValue, MaxValue);

            int newC = value;
            int newB = Math.Min(b, newC);
            int newA = Math.Min(a, newB);

            if (a == newA && b == newB && c == newC)
                return;

            a = newA;
            b = newB;
            c = newC;

            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
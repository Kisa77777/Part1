namespace Part2_MVC
{
    public partial class Form1 : Form
    {
        private Model model = new Model();
        private bool updating = false;
        public Form1()
        {
            InitializeComponent();
            model.Changed += Model_Changed;
            model.Load();
        }
        private void Model_Changed(object? sender, EventArgs e)
        {
            UpdateControls();
        }
        private void UpdateControls()
        {
            updating = true;

            textBoxA.Text = model.A.ToString();
            textBoxB.Text = model.B.ToString();
            textBoxC.Text = model.C.ToString();

            numericA.Value = model.A;
            numericB.Value = model.B;
            numericC.Value = model.C;

            trackBarA.Value = model.A;
            trackBarB.Value = model.B;
            trackBarC.Value = model.C;

            updating = false;
        }
    }
    class Model
    {
        public const int MinValue = 0;
        public const int MaxValue = 100;
        private static readonly string filePath = System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "Part2_MVC",
        "values.txt");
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

            Save();

            Changed?.Invoke(this, EventArgs.Empty);
        }

        public void SetB(int value)
        {
            value = Math.Clamp(value, a, c);

            if (b == value)
                return;

            b = value;

            Save();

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

            Save();

            Changed?.Invoke(this, EventArgs.Empty);
        }
        public void Save()
        {
            string folder = System.IO.Path.GetDirectoryName(filePath)!;
            System.IO.Directory.CreateDirectory(folder);

            System.IO.File.WriteAllLines(filePath, new string[]
            {
        a.ToString(),
        b.ToString(),
        c.ToString()
            });
        }
        public void Load()
        {
            if (System.IO.File.Exists(filePath))
            {
                string[] values = System.IO.File.ReadAllLines(filePath);

                if (values.Length == 3 &&
                    int.TryParse(values[0], out int loadedA) &&
                    int.TryParse(values[1], out int loadedB) &&
                    int.TryParse(values[2], out int loadedC) &&
                    loadedA >= MinValue && loadedC <= MaxValue &&
                    loadedA <= loadedB && loadedB <= loadedC)
                {
                    a = loadedA;
                    b = loadedB;
                    c = loadedC;
                }
                else
                {
                    Save();
                }
            }
            else
            {
                Save();
            }

            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
namespace Part2_MVC
{
    public partial class Form1 : Form
    {
        private Model model = new Model(); // Объект модели, хранящий и обрабатывающий значения A, B и C
        private bool updating = false; // Флаг, предотвращающий повторную обработку событий при программном обновлении элементов
        private int updateCount = 0; // Счётчик обновлений элементов управления формы
        public Form1()
        {
            InitializeComponent();
            numericA.Minimum = Model.MinValue;
            numericA.Maximum = Model.MaxValue;
            numericB.Minimum = Model.MinValue;
            numericB.Maximum = Model.MaxValue;
            numericC.Minimum = Model.MinValue;
            numericC.Maximum = Model.MaxValue;

            trackBarA.Minimum = Model.MinValue;
            trackBarA.Maximum = Model.MaxValue;
            trackBarB.Minimum = Model.MinValue;
            trackBarB.Maximum = Model.MaxValue;
            trackBarC.Minimum = Model.MinValue;
            trackBarC.Maximum = Model.MaxValue;
            model.Changed += Model_Changed;
            model.Load();
            numericA.ValueChanged += numericA_ValueChanged;
            numericB.ValueChanged += numericB_ValueChanged;
            numericC.ValueChanged += numericC_ValueChanged;

            trackBarA.ValueChanged += trackBarA_Scroll;
            trackBarB.ValueChanged += trackBarB_Scroll;
            trackBarC.ValueChanged += trackBarC_Scroll;
            textBoxB.Leave += textBoxB_Leave;
            textBoxA.Leave += textBoxA_Leave;
            textBoxC.Leave += textBoxC_Leave;
        }
        private void Model_Changed(object? sender, EventArgs e) // Обрабатывает событие изменения модели и обновляет элементы управления формы
        {
            UpdateControls(); // Синхронизирует текстовые поля, числовые поля и полосы прокрутки со значениями модели
        }
        private void UpdateControls() // Обновляет все элементы управления в соответствии с текущими значениями модели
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
            updateCount++;
            this.Text = $"MVC — Работа с числами. Обновлений: {updateCount}";
        }
        private void numericA_ValueChanged(object? sender, EventArgs e) // Передаёт новое значение из NumericUpDown соответствующему методу модели
        {
            if (!updating)
                model.SetA((int)numericA.Value);
        }

        private void numericB_ValueChanged(object? sender, EventArgs e)
        {
            if (!updating)
            {
                model.SetB((int)numericB.Value);

                updating = true;
                numericB.Value = model.B;
                updating = false;
            }
        }

        private void numericC_ValueChanged(object? sender, EventArgs e)
        {
            if (!updating)
                model.SetC((int)numericC.Value);
        }

        private void trackBarA_Scroll(object? sender, EventArgs e) // Передаёт новое значение из TrackBar соответствующему методу модели
        {
            if (!updating)
                model.SetA(trackBarA.Value);
        }
        private void trackBarB_Scroll(object? sender, EventArgs e)
        {
            if (!updating)
            {
                model.SetB(trackBarB.Value);
                updating = true;
                trackBarB.Value = model.B;
                updating = false;
            }
        }
        private void trackBarC_Scroll(object? sender, EventArgs e)
        {
            if (!updating)
                model.SetC(trackBarC.Value);
        }
        private void textBoxB_Leave(object? sender, EventArgs e) // Проверяет введённое значение при потере фокуса и восстанавливает значение из модели
        {
            if (int.TryParse(textBoxB.Text, out int value))
                model.SetB(value);
            textBoxB.Text = model.B.ToString();
        }
        private void textBoxA_Leave(object? sender, EventArgs e)
        {
            if (int.TryParse(textBoxA.Text, out int value))
                model.SetA(value);
            textBoxA.Text = model.A.ToString();
        }

        private void textBoxC_Leave(object? sender, EventArgs e)
        {
            if (int.TryParse(textBoxC.Text, out int value))
                model.SetC(value);
            textBoxC.Text = model.C.ToString();
        }
    }
    class Model
    {
        public const int MinValue = 0; // Определяют допустимый диапазон значений модели
        public const int MaxValue = 100;
        private static readonly string filePath = System.IO.Path.Combine( // Содержит путь к файлу для сохранения значений модели.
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

        public event EventHandler? Changed; // Уведомляет форму об изменении данных модели

        public void SetA(int value) // Изменяет A и при необходимости увеличивает B и C, сохраняя порядок A ≤ B ≤ C.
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

        public void SetB(int value) // Изменяет B в пределах текущих значений A и C.
        {
            value = Math.Clamp(value, a, c);

            if (b == value)
                return;

            b = value;

            Save();

            Changed?.Invoke(this, EventArgs.Empty);
        }

        public void SetC(int value) // Изменяет C и при необходимости уменьшает B и A, сохраняя порядок A ≤ B ≤ C.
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
        public void Save() // Сохраняет значения модели в бинарный файл
        {
            string folder = System.IO.Path.GetDirectoryName(filePath)!;
            System.IO.Directory.CreateDirectory(folder);

            using (BinaryWriter writer = new BinaryWriter(
                System.IO.File.Open(filePath, System.IO.FileMode.Create)))
            {
                writer.Write(a);
                writer.Write(b);
                writer.Write(c);
            }
        }
        public void Load() // Загружает значения из бинарного файла и проверяет их корректность
        {
            bool valid = false;
            if (System.IO.File.Exists(filePath))
            {
                try
                {
                    using (System.IO.BinaryReader reader = new System.IO.BinaryReader(
                        System.IO.File.Open(filePath, System.IO.FileMode.Open)))
                    {
                        int loadedA = reader.ReadInt32();
                        int loadedB = reader.ReadInt32();
                        int loadedC = reader.ReadInt32();

                        if (reader.BaseStream.Position == reader.BaseStream.Length &&
                            loadedA >= MinValue && loadedC <= MaxValue &&
                            loadedA <= loadedB && loadedB <= loadedC)
                        {
                            a = loadedA;
                            b = loadedB;
                            c = loadedC;
                            valid = true;
                        }
                    }
                }
                catch (System.IO.IOException)
                {
                    valid = false;
                }
            }

            if (!valid)
                Save();

            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
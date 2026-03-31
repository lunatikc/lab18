namespace lab4
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }
        private void btnArray1_Click(object sender, EventArgs e)
        {
            try
            {
                double[] arr = txtArray1.Text
                    .Split(' ')
                    .Select(double.Parse)
                    .ToArray();

                Array1D a = new Array1D(arr);

                double max = a.MaxAbs();
                double sum = a.SumBetweenPositives();
                double[] newArr = a.MoveZerosToEnd();

                txtResult1.Text =
                    "Макс за модулем: " + max + Environment.NewLine +
                    "Сума між додатніми: " + sum + Environment.NewLine +
                    "Новий масив: " + string.Join(" ", newArr);
            }
            catch
            {
                MessageBox.Show("Помилка вводу!");
            }
        }

        private void btnArray2_Click(object sender, EventArgs e)
        {
            int[,] arr =
            {
                {1, 2, 3, 4, 5},
                {6, 7, 8, 9, 10},
                {11,12,13,14,15},
                {16,17,18,19,20},
                {21,22,23,24,25}
            };

            Array2D a = new Array2D(arr);

            int sum = a.SumSecondRow();
            int product = a.ProductFifthColumn();

            txtResult2.Text =
                "Сума (2 рядок): " + sum + Environment.NewLine +
                "Добуток (5 стовпець): " + product + Environment.NewLine +
                "Масив:\n" + a.Print();
        }


        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            txtResult1 = new TextBox();
            btnArray1 = new Button();
            txtArray1 = new TextBox();
            label1 = new Label();
            tabPage2 = new TabPage();
            txtResult2 = new TextBox();
            btnArray2 = new Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
   
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(0, 1);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(929, 341);
            tabControl1.TabIndex = 0;
 
            tabPage1.Controls.Add(txtResult1);
            tabPage1.Controls.Add(btnArray1);
            tabPage1.Controls.Add(txtArray1);
            tabPage1.Controls.Add(label1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(921, 308);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Одновимірний масив";
            tabPage1.UseVisualStyleBackColor = true;
 
            txtResult1.Location = new Point(632, 6);
            txtResult1.Multiline = true;
            txtResult1.Name = "txtResult1";
            txtResult1.ScrollBars = ScrollBars.Vertical;
            txtResult1.Size = new Size(281, 290);
            txtResult1.TabIndex = 3;

            btnArray1.Location = new Point(257, 156);
            btnArray1.Name = "btnArray1";
            btnArray1.Size = new Size(231, 44);
            btnArray1.TabIndex = 2;
            btnArray1.Text = "Обчислити";
            btnArray1.UseVisualStyleBackColor = true;
            btnArray1.Click += btnArray1_Click;

            txtArray1.Location = new Point(257, 90);
            txtArray1.Name = "txtArray1";
            txtArray1.Size = new Size(281, 27);
            txtArray1.TabIndex = 1;

            label1.AutoSize = true;
            label1.Location = new Point(20, 90);
            label1.Name = "label1";
            label1.Size = new Size(216, 20);
            label1.TabIndex = 0;
            label1.Text = "Введіть масив (через пробіл):";
 
            tabPage2.Controls.Add(txtResult2);
            tabPage2.Controls.Add(btnArray2);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(921, 308);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Двовимірний масив";
            tabPage2.UseVisualStyleBackColor = true;

            txtResult2.Location = new Point(352, 0);
            txtResult2.Multiline = true;
            txtResult2.Name = "txtResult2";
            txtResult2.ScrollBars = ScrollBars.Vertical;
            txtResult2.Size = new Size(569, 305);
            txtResult2.TabIndex = 4;

            btnArray2.Location = new Point(35, 106);
            btnArray2.Name = "btnArray2";
            btnArray2.Size = new Size(278, 94);
            btnArray2.TabIndex = 0;
            btnArray2.Text = "Розрахувати";
            btnArray2.UseVisualStyleBackColor = true;
            btnArray2.Click += btnArray2_Click;

            ClientSize = new Size(929, 338);
            Controls.Add(tabControl1);
            Name = "Form1";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ResumeLayout(false);

        }
    }
}

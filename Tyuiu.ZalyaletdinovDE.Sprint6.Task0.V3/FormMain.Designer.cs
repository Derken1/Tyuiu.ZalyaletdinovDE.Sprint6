namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task0.V3
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBoxCond_ZDE = new GroupBox();
            pictureBoxCond_ZDE = new PictureBox();
            labelCond_ZDE = new Label();
            groupBoxInput_ZDE = new GroupBox();
            textBoxVarA_ZDE = new TextBox();
            labelVarA_ZDE = new Label();
            groupPrint_ZDE = new GroupBox();
            textBoxResult_ZDE = new TextBox();
            labelResult_ZDE = new Label();
            buttonDone_ZDE = new Button();
            buttonQues_ZDE = new Button();
            groupBoxCond_ZDE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCond_ZDE).BeginInit();
            groupBoxInput_ZDE.SuspendLayout();
            groupPrint_ZDE.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxCond_ZDE
            // 
            groupBoxCond_ZDE.Controls.Add(pictureBoxCond_ZDE);
            groupBoxCond_ZDE.Controls.Add(labelCond_ZDE);
            groupBoxCond_ZDE.Location = new Point(12, 12);
            groupBoxCond_ZDE.Name = "groupBoxCond_ZDE";
            groupBoxCond_ZDE.Size = new Size(776, 278);
            groupBoxCond_ZDE.TabIndex = 0;
            groupBoxCond_ZDE.TabStop = false;
            groupBoxCond_ZDE.Text = "Условие";
            // 
            // pictureBoxCond_ZDE
            // 
            pictureBoxCond_ZDE.Image = Properties.Resources.Task0Image;
            pictureBoxCond_ZDE.Location = new Point(638, 22);
            pictureBoxCond_ZDE.Name = "pictureBoxCond_ZDE";
            pictureBoxCond_ZDE.Size = new Size(138, 129);
            pictureBoxCond_ZDE.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxCond_ZDE.TabIndex = 1;
            pictureBoxCond_ZDE.TabStop = false;
            // 
            // labelCond_ZDE
            // 
            labelCond_ZDE.Location = new Point(6, 19);
            labelCond_ZDE.Name = "labelCond_ZDE";
            labelCond_ZDE.Size = new Size(494, 256);
            labelCond_ZDE.TabIndex = 0;
            labelCond_ZDE.Text = "Дано выражение вычислить его значение при x = 3, результат вывести в TextBox. Округлить до трёх знаков после запятой. Графический интерфейс оформить по шаблону из лекции.";
            // 
            // groupBoxInput_ZDE
            // 
            groupBoxInput_ZDE.Controls.Add(textBoxVarA_ZDE);
            groupBoxInput_ZDE.Controls.Add(labelVarA_ZDE);
            groupBoxInput_ZDE.Location = new Point(12, 296);
            groupBoxInput_ZDE.Name = "groupBoxInput_ZDE";
            groupBoxInput_ZDE.Size = new Size(378, 98);
            groupBoxInput_ZDE.TabIndex = 1;
            groupBoxInput_ZDE.TabStop = false;
            groupBoxInput_ZDE.Text = "Ввод данных";
            // 
            // textBoxVarA_ZDE
            // 
            textBoxVarA_ZDE.Font = new Font("Segoe UI", 11F);
            textBoxVarA_ZDE.Location = new Point(6, 44);
            textBoxVarA_ZDE.Name = "textBoxVarA_ZDE";
            textBoxVarA_ZDE.Size = new Size(100, 27);
            textBoxVarA_ZDE.TabIndex = 1;
            // 
            // labelVarA_ZDE
            // 
            labelVarA_ZDE.Font = new Font("Segoe UI", 11F);
            labelVarA_ZDE.Location = new Point(6, 19);
            labelVarA_ZDE.Name = "labelVarA_ZDE";
            labelVarA_ZDE.Size = new Size(126, 30);
            labelVarA_ZDE.TabIndex = 0;
            labelVarA_ZDE.Text = "Переменная A:";
            // 
            // groupPrint_ZDE
            // 
            groupPrint_ZDE.Controls.Add(textBoxResult_ZDE);
            groupPrint_ZDE.Controls.Add(labelResult_ZDE);
            groupPrint_ZDE.Location = new Point(396, 296);
            groupPrint_ZDE.Name = "groupPrint_ZDE";
            groupPrint_ZDE.Size = new Size(392, 100);
            groupPrint_ZDE.TabIndex = 2;
            groupPrint_ZDE.TabStop = false;
            groupPrint_ZDE.Text = "Вывод данных";
            // 
            // textBoxResult_ZDE
            // 
            textBoxResult_ZDE.Font = new Font("Segoe UI", 11F);
            textBoxResult_ZDE.Location = new Point(6, 44);
            textBoxResult_ZDE.Multiline = true;
            textBoxResult_ZDE.Name = "textBoxResult_ZDE";
            textBoxResult_ZDE.ReadOnly = true;
            textBoxResult_ZDE.Size = new Size(380, 50);
            textBoxResult_ZDE.TabIndex = 1;
            // 
            // labelResult_ZDE
            // 
            labelResult_ZDE.AutoSize = true;
            labelResult_ZDE.Font = new Font("Segoe UI", 11F);
            labelResult_ZDE.Location = new Point(6, 21);
            labelResult_ZDE.Name = "labelResult_ZDE";
            labelResult_ZDE.Size = new Size(78, 20);
            labelResult_ZDE.TabIndex = 0;
            labelResult_ZDE.Text = "Результат:";
            // 
            // buttonDone_ZDE
            // 
            buttonDone_ZDE.Location = new Point(650, 402);
            buttonDone_ZDE.Name = "buttonDone_ZDE";
            buttonDone_ZDE.Size = new Size(138, 39);
            buttonDone_ZDE.TabIndex = 3;
            buttonDone_ZDE.Text = "Выполнить";
            buttonDone_ZDE.UseVisualStyleBackColor = true;
            buttonDone_ZDE.Click += buttonDone_ZDE_Click;
            // 
            // buttonQues_ZDE
            // 
            buttonQues_ZDE.Location = new Point(596, 402);
            buttonQues_ZDE.Name = "buttonQues_ZDE";
            buttonQues_ZDE.Size = new Size(48, 39);
            buttonQues_ZDE.TabIndex = 4;
            buttonQues_ZDE.Text = "?";
            buttonQues_ZDE.UseVisualStyleBackColor = true;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonQues_ZDE);
            Controls.Add(buttonDone_ZDE);
            Controls.Add(groupPrint_ZDE);
            Controls.Add(groupBoxInput_ZDE);
            Controls.Add(groupBoxCond_ZDE);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 0 | Вариант 3 | Залялетдинов Д. Э.";
            Load += Form1_Load;
            groupBoxCond_ZDE.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxCond_ZDE).EndInit();
            groupBoxInput_ZDE.ResumeLayout(false);
            groupBoxInput_ZDE.PerformLayout();
            groupPrint_ZDE.ResumeLayout(false);
            groupPrint_ZDE.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCond_ZDE;
        private Label labelCond_ZDE;
        private PictureBox pictureBoxCond_ZDE;
        private GroupBox groupBoxPrint_ZDE;
        private TextBox textBoxVarA;
        private Label labelVarA;
        private GroupBox groupPrint_ZDE;
        private Label labelVarC;
        private TextBox textBoxVarA_ZDE;
        private Label labelVarA_ZDE;
        private GroupBox groupBoxInput_ZDE;
        private TextBox textBoxResult_ZDE;
        private Label labelResult_ZDE;
        private Button buttonDone_ZDE;
        private Button button1;
        private Button buttonQues_ZDE;
    }
}

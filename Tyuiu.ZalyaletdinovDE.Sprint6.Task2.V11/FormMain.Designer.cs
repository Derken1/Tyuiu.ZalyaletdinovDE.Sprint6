namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task2.V11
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBoxCond_ZDE = new GroupBox();
            labelCond_ZDE = new Label();
            groupBoxResult_ZDE = new GroupBox();
            dataGridViewFunc_ZDE = new DataGridView();
            ColumnX = new DataGridViewTextBoxColumn();
            ColumnF = new DataGridViewTextBoxColumn();
            labelResult_ZDE = new Label();
            groupBoxInput_ZDE = new GroupBox();
            textBoxStopStep_ZDE = new TextBox();
            labelStopStep_ZDE = new Label();
            textBoxStartStep_ZDE = new TextBox();
            labelStartStep_ZDE = new Label();
            buttonInfo_ZDE = new Button();
            buttonExec_ZDE = new Button();
            chartFunc_ZDE = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxCond_ZDE.SuspendLayout();
            groupBoxResult_ZDE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunc_ZDE).BeginInit();
            groupBoxInput_ZDE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunc_ZDE).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCond_ZDE
            // 
            groupBoxCond_ZDE.Controls.Add(labelCond_ZDE);
            groupBoxCond_ZDE.Location = new Point(12, 12);
            groupBoxCond_ZDE.Name = "groupBoxCond_ZDE";
            groupBoxCond_ZDE.Size = new Size(540, 331);
            groupBoxCond_ZDE.TabIndex = 0;
            groupBoxCond_ZDE.TabStop = false;
            groupBoxCond_ZDE.Text = "Условие";
            // 
            // labelCond_ZDE
            // 
            labelCond_ZDE.Location = new Point(6, 19);
            labelCond_ZDE.Name = "labelCond_ZDE";
            labelCond_ZDE.Size = new Size(528, 309);
            labelCond_ZDE.TabIndex = 0;
            labelCond_ZDE.Text = resources.GetString("labelCond_ZDE.Text");
            // 
            // groupBoxResult_ZDE
            // 
            groupBoxResult_ZDE.Controls.Add(dataGridViewFunc_ZDE);
            groupBoxResult_ZDE.Controls.Add(labelResult_ZDE);
            groupBoxResult_ZDE.Location = new Point(558, 12);
            groupBoxResult_ZDE.Name = "groupBoxResult_ZDE";
            groupBoxResult_ZDE.Size = new Size(200, 426);
            groupBoxResult_ZDE.TabIndex = 1;
            groupBoxResult_ZDE.TabStop = false;
            groupBoxResult_ZDE.Text = "Вывод данных";
            // 
            // dataGridViewFunc_ZDE
            // 
            dataGridViewFunc_ZDE.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewFunc_ZDE.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFunc_ZDE.Columns.AddRange(new DataGridViewColumn[] { ColumnX, ColumnF });
            dataGridViewFunc_ZDE.Location = new Point(6, 37);
            dataGridViewFunc_ZDE.Name = "dataGridViewFunc_ZDE";
            dataGridViewFunc_ZDE.ReadOnly = true;
            dataGridViewFunc_ZDE.RowHeadersVisible = false;
            dataGridViewFunc_ZDE.Size = new Size(188, 383);
            dataGridViewFunc_ZDE.TabIndex = 1;
            // 
            // ColumnX
            // 
            ColumnX.HeaderText = "X";
            ColumnX.Name = "ColumnX";
            ColumnX.ReadOnly = true;
            // 
            // ColumnF
            // 
            ColumnF.HeaderText = "F(X)";
            ColumnF.Name = "ColumnF";
            ColumnF.ReadOnly = true;
            // 
            // labelResult_ZDE
            // 
            labelResult_ZDE.AutoSize = true;
            labelResult_ZDE.Location = new Point(0, 19);
            labelResult_ZDE.Name = "labelResult_ZDE";
            labelResult_ZDE.Size = new Size(63, 15);
            labelResult_ZDE.TabIndex = 0;
            labelResult_ZDE.Text = "Результат:";
            // 
            // groupBoxInput_ZDE
            // 
            groupBoxInput_ZDE.Controls.Add(textBoxStopStep_ZDE);
            groupBoxInput_ZDE.Controls.Add(labelStopStep_ZDE);
            groupBoxInput_ZDE.Controls.Add(textBoxStartStep_ZDE);
            groupBoxInput_ZDE.Controls.Add(labelStartStep_ZDE);
            groupBoxInput_ZDE.Location = new Point(12, 349);
            groupBoxInput_ZDE.Name = "groupBoxInput_ZDE";
            groupBoxInput_ZDE.Size = new Size(312, 89);
            groupBoxInput_ZDE.TabIndex = 2;
            groupBoxInput_ZDE.TabStop = false;
            groupBoxInput_ZDE.Text = "Ввод данных";
            // 
            // textBoxStopStep_ZDE
            // 
            textBoxStopStep_ZDE.Location = new Point(157, 50);
            textBoxStopStep_ZDE.Name = "textBoxStopStep_ZDE";
            textBoxStopStep_ZDE.Size = new Size(127, 23);
            textBoxStopStep_ZDE.TabIndex = 3;
            // 
            // labelStopStep_ZDE
            // 
            labelStopStep_ZDE.AutoSize = true;
            labelStopStep_ZDE.Location = new Point(157, 32);
            labelStopStep_ZDE.Name = "labelStopStep_ZDE";
            labelStopStep_ZDE.Size = new Size(75, 15);
            labelStopStep_ZDE.TabIndex = 2;
            labelStopStep_ZDE.Text = "Конец шага:";
            // 
            // textBoxStartStep_ZDE
            // 
            textBoxStartStep_ZDE.Location = new Point(31, 50);
            textBoxStartStep_ZDE.Name = "textBoxStartStep_ZDE";
            textBoxStartStep_ZDE.Size = new Size(120, 23);
            textBoxStartStep_ZDE.TabIndex = 1;
            // 
            // labelStartStep_ZDE
            // 
            labelStartStep_ZDE.AutoSize = true;
            labelStartStep_ZDE.Location = new Point(31, 32);
            labelStartStep_ZDE.Name = "labelStartStep_ZDE";
            labelStartStep_ZDE.Size = new Size(72, 15);
            labelStartStep_ZDE.TabIndex = 0;
            labelStartStep_ZDE.Text = "Старт шага:";
            // 
            // buttonInfo_ZDE
            // 
            buttonInfo_ZDE.BackColor = Color.Cyan;
            buttonInfo_ZDE.Location = new Point(330, 365);
            buttonInfo_ZDE.Name = "buttonInfo_ZDE";
            buttonInfo_ZDE.Size = new Size(71, 73);
            buttonInfo_ZDE.TabIndex = 3;
            buttonInfo_ZDE.Text = "Справка";
            buttonInfo_ZDE.UseVisualStyleBackColor = false;
            // 
            // buttonExec_ZDE
            // 
            buttonExec_ZDE.BackColor = Color.Lime;
            buttonExec_ZDE.Location = new Point(407, 365);
            buttonExec_ZDE.Name = "buttonExec_ZDE";
            buttonExec_ZDE.Size = new Size(145, 73);
            buttonExec_ZDE.TabIndex = 4;
            buttonExec_ZDE.Text = "Выполнить";
            buttonExec_ZDE.UseVisualStyleBackColor = false;
            buttonExec_ZDE.Click += buttonExec_ZDE_Click;
            buttonExec_ZDE.MouseDown += buttonExec_ZDE_MouseDown;
            buttonExec_ZDE.MouseEnter += buttonExec_ZDE_MouseEnter;
            buttonExec_ZDE.MouseLeave += buttonExec_ZDE_MouseLeave;
            // 
            // chartFunc_ZDE
            // 
            chartArea1.Name = "ChartArea1";
            chartFunc_ZDE.ChartAreas.Add(chartArea1);
            legend1.Enabled = false;
            legend1.Name = "Legend1";
            chartFunc_ZDE.Legends.Add(legend1);
            chartFunc_ZDE.Location = new Point(758, 22);
            chartFunc_ZDE.Name = "chartFunc_ZDE";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFunc_ZDE.Series.Add(series1);
            chartFunc_ZDE.Size = new Size(403, 416);
            chartFunc_ZDE.TabIndex = 5;
            chartFunc_ZDE.Text = "График функции cos(x) / (x+1) - cos(x) * 1,3 + 3 * x";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1173, 450);
            Controls.Add(chartFunc_ZDE);
            Controls.Add(buttonExec_ZDE);
            Controls.Add(buttonInfo_ZDE);
            Controls.Add(groupBoxInput_ZDE);
            Controls.Add(groupBoxResult_ZDE);
            Controls.Add(groupBoxCond_ZDE);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 2 | Вариант 11 | Залялетдинов Д. Э.";
            Load += Form1_Load;
            groupBoxCond_ZDE.ResumeLayout(false);
            groupBoxResult_ZDE.ResumeLayout(false);
            groupBoxResult_ZDE.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunc_ZDE).EndInit();
            groupBoxInput_ZDE.ResumeLayout(false);
            groupBoxInput_ZDE.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunc_ZDE).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCond_ZDE;
        private GroupBox groupBoxResult_ZDE;
        private GroupBox groupBoxInput_ZDE;
        private Label labelCond_ZDE;
        private TextBox textBox1;
        private Label labelStartStep_ZDE;
        private Label labelResult_ZDE;
        private TextBox textBoxStopStep_ZDE;
        private Label labelStopStep_ZDE;
        private Button buttonInfo_ZDE;
        private Button buttonExec_ZDE;
        private DataGridView dataGridViewFunc_ZDE;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunc_ZDE;
        private TextBox textBoxStartStep_ZDE;
        private DataGridViewTextBoxColumn ColumnX;
        private DataGridViewTextBoxColumn ColumnF;
    }
}

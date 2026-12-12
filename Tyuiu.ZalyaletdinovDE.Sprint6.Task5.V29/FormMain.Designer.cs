namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task5.V29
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBoxCond_ZDE = new GroupBox();
            labelCond_ZDE = new Label();
            groupBoxResult_ZDE = new GroupBox();
            dataGridViewResult_ZDE = new DataGridView();
            chartResult_ZDE = new System.Windows.Forms.DataVisualization.Charting.Chart();
            buttonExec_ZDE = new Button();
            buttonOpen_ZDE = new Button();
            buttonInfo_ZDE = new Button();
            groupBoxCond_ZDE.SuspendLayout();
            groupBoxResult_ZDE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_ZDE).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartResult_ZDE).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCond_ZDE
            // 
            groupBoxCond_ZDE.Controls.Add(labelCond_ZDE);
            groupBoxCond_ZDE.Location = new Point(12, 12);
            groupBoxCond_ZDE.Name = "groupBoxCond_ZDE";
            groupBoxCond_ZDE.Size = new Size(760, 71);
            groupBoxCond_ZDE.TabIndex = 0;
            groupBoxCond_ZDE.TabStop = false;
            groupBoxCond_ZDE.Text = "Условие:";
            // 
            // labelCond_ZDE
            // 
            labelCond_ZDE.Location = new Point(6, 19);
            labelCond_ZDE.Name = "labelCond_ZDE";
            labelCond_ZDE.Size = new Size(526, 41);
            labelCond_ZDE.TabIndex = 0;
            labelCond_ZDE.Text = "Прочитать данные из файла InPutFileTask5V29.txt. Вывести в dataGridView. Вывести все числа, больше или равные 10. Построить диаграмму по этим значениям.";
            // 
            // groupBoxResult_ZDE
            // 
            groupBoxResult_ZDE.Controls.Add(dataGridViewResult_ZDE);
            groupBoxResult_ZDE.Location = new Point(18, 89);
            groupBoxResult_ZDE.Name = "groupBoxResult_ZDE";
            groupBoxResult_ZDE.Size = new Size(290, 349);
            groupBoxResult_ZDE.TabIndex = 2;
            groupBoxResult_ZDE.TabStop = false;
            groupBoxResult_ZDE.Text = "Результат:";
            // 
            // dataGridViewResult_ZDE
            // 
            dataGridViewResult_ZDE.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_ZDE.ColumnHeadersVisible = false;
            dataGridViewResult_ZDE.Location = new Point(6, 22);
            dataGridViewResult_ZDE.Name = "dataGridViewResult_ZDE";
            dataGridViewResult_ZDE.ReadOnly = true;
            dataGridViewResult_ZDE.RowHeadersVisible = false;
            dataGridViewResult_ZDE.Size = new Size(278, 321);
            dataGridViewResult_ZDE.TabIndex = 0;
            // 
            // chartResult_ZDE
            // 
            chartArea1.Name = "ChartArea1";
            chartResult_ZDE.ChartAreas.Add(chartArea1);
            chartResult_ZDE.Location = new Point(368, 89);
            chartResult_ZDE.Name = "chartResult_ZDE";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Name = "Series1";
            chartResult_ZDE.Series.Add(series1);
            chartResult_ZDE.Size = new Size(656, 346);
            chartResult_ZDE.TabIndex = 3;
            chartResult_ZDE.Text = "chart1";
            // 
            // buttonExec_ZDE
            // 
            buttonExec_ZDE.Location = new Point(778, 23);
            buttonExec_ZDE.Name = "buttonExec_ZDE";
            buttonExec_ZDE.Size = new Size(89, 60);
            buttonExec_ZDE.TabIndex = 4;
            buttonExec_ZDE.Text = "Выполнить";
            buttonExec_ZDE.UseVisualStyleBackColor = true;
            buttonExec_ZDE.Click += buttonExec_ZDE_Click;
            // 
            // buttonOpen_ZDE
            // 
            buttonOpen_ZDE.Location = new Point(873, 23);
            buttonOpen_ZDE.Name = "buttonOpen_ZDE";
            buttonOpen_ZDE.Size = new Size(67, 60);
            buttonOpen_ZDE.TabIndex = 5;
            buttonOpen_ZDE.Text = "Открыть файл";
            buttonOpen_ZDE.UseVisualStyleBackColor = true;
            buttonOpen_ZDE.Click += buttonOpen_ZDE_Click;
            // 
            // buttonInfo_ZDE
            // 
            buttonInfo_ZDE.Location = new Point(946, 23);
            buttonInfo_ZDE.Name = "buttonInfo_ZDE";
            buttonInfo_ZDE.Size = new Size(78, 60);
            buttonInfo_ZDE.TabIndex = 6;
            buttonInfo_ZDE.Text = "Справка";
            buttonInfo_ZDE.UseVisualStyleBackColor = true;
            buttonInfo_ZDE.Click += buttonInfo_ZDE_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1036, 450);
            Controls.Add(buttonInfo_ZDE);
            Controls.Add(buttonOpen_ZDE);
            Controls.Add(buttonExec_ZDE);
            Controls.Add(chartResult_ZDE);
            Controls.Add(groupBoxResult_ZDE);
            Controls.Add(groupBoxCond_ZDE);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 5 | Вариант 29 | Залялетдинов Д. Э.";
            groupBoxCond_ZDE.ResumeLayout(false);
            groupBoxResult_ZDE.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_ZDE).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartResult_ZDE).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCond_ZDE;
        private Label labelCond_ZDE;
        private GroupBox groupBoxResult_ZDE;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartResult_ZDE;
        private Button buttonExec_ZDE;
        private Button buttonOpen_ZDE;
        private Button buttonInfo_ZDE;
        private DataGridView dataGridViewResult_ZDE;
    }
}

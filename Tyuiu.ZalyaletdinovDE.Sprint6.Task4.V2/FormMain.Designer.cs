namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task4.V2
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
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            groupBoxCond_ZDE = new GroupBox();
            labelCond_ZDE = new Label();
            groupBoxInput_ZDE = new GroupBox();
            textBoxStartStep_ZDE = new TextBox();
            buttonInfo_ZDE = new Button();
            buttonExec_ZDE = new Button();
            buttonSave_ZDE = new Button();
            textBoxStopStep_ZDE = new TextBox();
            labelStopStep_ZDE = new Label();
            labelStartStep_ZDE = new Label();
            groupBoxResult_ZDE = new GroupBox();
            textBoxResult_ZDE = new TextBox();
            chartResult_ZDE = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxCond_ZDE.SuspendLayout();
            groupBoxInput_ZDE.SuspendLayout();
            groupBoxResult_ZDE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartResult_ZDE).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCond_ZDE
            // 
            groupBoxCond_ZDE.Controls.Add(labelCond_ZDE);
            groupBoxCond_ZDE.Location = new Point(12, 12);
            groupBoxCond_ZDE.Name = "groupBoxCond_ZDE";
            groupBoxCond_ZDE.Size = new Size(538, 71);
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
            labelCond_ZDE.Text = "Написать программу, которая выводит таблицу значений функции: (произвести табулирование) f(x) на заданном диапазоне [-5; 5] с шагом 1. \r\n";
            // 
            // groupBoxInput_ZDE
            // 
            groupBoxInput_ZDE.Controls.Add(textBoxStartStep_ZDE);
            groupBoxInput_ZDE.Controls.Add(buttonInfo_ZDE);
            groupBoxInput_ZDE.Controls.Add(buttonExec_ZDE);
            groupBoxInput_ZDE.Controls.Add(buttonSave_ZDE);
            groupBoxInput_ZDE.Controls.Add(textBoxStopStep_ZDE);
            groupBoxInput_ZDE.Controls.Add(labelStopStep_ZDE);
            groupBoxInput_ZDE.Controls.Add(labelStartStep_ZDE);
            groupBoxInput_ZDE.Location = new Point(556, 12);
            groupBoxInput_ZDE.Name = "groupBoxInput_ZDE";
            groupBoxInput_ZDE.Size = new Size(586, 71);
            groupBoxInput_ZDE.TabIndex = 1;
            groupBoxInput_ZDE.TabStop = false;
            groupBoxInput_ZDE.Text = "Ввод данных";
            // 
            // textBoxStartStep_ZDE
            // 
            textBoxStartStep_ZDE.Location = new Point(40, 37);
            textBoxStartStep_ZDE.Name = "textBoxStartStep_ZDE";
            textBoxStartStep_ZDE.Size = new Size(136, 23);
            textBoxStartStep_ZDE.TabIndex = 7;
            // 
            // buttonInfo_ZDE
            // 
            buttonInfo_ZDE.Location = new Point(510, 15);
            buttonInfo_ZDE.Name = "buttonInfo_ZDE";
            buttonInfo_ZDE.Size = new Size(70, 45);
            buttonInfo_ZDE.TabIndex = 6;
            buttonInfo_ZDE.Text = "Справка";
            buttonInfo_ZDE.UseVisualStyleBackColor = true;
            buttonInfo_ZDE.Click += buttonHelp_ZDE_Click;
            // 
            // buttonExec_ZDE
            // 
            buttonExec_ZDE.Location = new Point(333, 15);
            buttonExec_ZDE.Name = "buttonExec_ZDE";
            buttonExec_ZDE.Size = new Size(79, 45);
            buttonExec_ZDE.TabIndex = 4;
            buttonExec_ZDE.Text = "Выполнить";
            buttonExec_ZDE.UseVisualStyleBackColor = true;
            buttonExec_ZDE.Click += buttonDone_ZDE_Click;
            // 
            // buttonSave_ZDE
            // 
            buttonSave_ZDE.FlatStyle = FlatStyle.Flat;
            buttonSave_ZDE.Location = new Point(418, 15);
            buttonSave_ZDE.Name = "buttonSave_ZDE";
            buttonSave_ZDE.Size = new Size(86, 45);
            buttonSave_ZDE.TabIndex = 5;
            buttonSave_ZDE.Text = "Сохранить";
            buttonSave_ZDE.UseVisualStyleBackColor = true;
            buttonSave_ZDE.Click += buttonSave_ZDE_Click;
            // 
            // textBoxStopStep_ZDE
            // 
            textBoxStopStep_ZDE.Location = new Point(191, 37);
            textBoxStopStep_ZDE.Name = "textBoxStopStep_ZDE";
            textBoxStopStep_ZDE.Size = new Size(136, 23);
            textBoxStopStep_ZDE.TabIndex = 3;
            // 
            // labelStopStep_ZDE
            // 
            labelStopStep_ZDE.AutoSize = true;
            labelStopStep_ZDE.Location = new Point(191, 19);
            labelStopStep_ZDE.Name = "labelStopStep_ZDE";
            labelStopStep_ZDE.Size = new Size(75, 15);
            labelStopStep_ZDE.TabIndex = 2;
            labelStopStep_ZDE.Text = "Конец шага:";
            // 
            // labelStartStep_ZDE
            // 
            labelStartStep_ZDE.AutoSize = true;
            labelStartStep_ZDE.Location = new Point(40, 19);
            labelStartStep_ZDE.Name = "labelStartStep_ZDE";
            labelStartStep_ZDE.Size = new Size(72, 15);
            labelStartStep_ZDE.TabIndex = 0;
            labelStartStep_ZDE.Text = "Старт шага:";
            // 
            // groupBoxResult_ZDE
            // 
            groupBoxResult_ZDE.Controls.Add(textBoxResult_ZDE);
            groupBoxResult_ZDE.Location = new Point(18, 89);
            groupBoxResult_ZDE.Name = "groupBoxResult_ZDE";
            groupBoxResult_ZDE.Size = new Size(290, 349);
            groupBoxResult_ZDE.TabIndex = 2;
            groupBoxResult_ZDE.TabStop = false;
            groupBoxResult_ZDE.Text = "Результат:";
            // 
            // textBoxResult_ZDE
            // 
            textBoxResult_ZDE.Dock = DockStyle.Fill;
            textBoxResult_ZDE.Location = new Point(3, 19);
            textBoxResult_ZDE.Multiline = true;
            textBoxResult_ZDE.Name = "textBoxResult_ZDE";
            textBoxResult_ZDE.ReadOnly = true;
            textBoxResult_ZDE.ScrollBars = ScrollBars.Vertical;
            textBoxResult_ZDE.Size = new Size(284, 327);
            textBoxResult_ZDE.TabIndex = 0;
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
            chartResult_ZDE.Size = new Size(774, 346);
            chartResult_ZDE.TabIndex = 3;
            chartResult_ZDE.Text = "chart1";
            title1.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title1.ForeColor = Color.Red;
            title1.Name = "Title1";
            title1.Text = "График функции sin(X)";
            chartResult_ZDE.Titles.Add(title1);
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1154, 450);
            Controls.Add(chartResult_ZDE);
            Controls.Add(groupBoxResult_ZDE);
            Controls.Add(groupBoxInput_ZDE);
            Controls.Add(groupBoxCond_ZDE);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 4 | Вариант 2 | Залялетдинов Д. Э.";
            groupBoxCond_ZDE.ResumeLayout(false);
            groupBoxInput_ZDE.ResumeLayout(false);
            groupBoxInput_ZDE.PerformLayout();
            groupBoxResult_ZDE.ResumeLayout(false);
            groupBoxResult_ZDE.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartResult_ZDE).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCond_ZDE;
        private GroupBox groupBoxInput_ZDE;
        private Label labelCond_ZDE;
        private TextBox textBoxStartStep_ZDE;
        private Button buttonInfo_ZDE;
        private Button buttonSave_ZDE;
        private TextBox textBoxStopStep_ZDE;
        private Label labelStopStep_ZDE;
        private Label labelStartStep_ZDE;
        private Button buttonExec_ZDE;
        private GroupBox groupBoxResult_ZDE;
        private TextBox textBoxResult_ZDE;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartResult_ZDE;
    }
}

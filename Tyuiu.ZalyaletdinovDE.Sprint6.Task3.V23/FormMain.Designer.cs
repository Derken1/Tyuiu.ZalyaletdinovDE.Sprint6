namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task3.V23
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
            groupBoxCond_ZDE = new GroupBox();
            labelCond_ZDE = new Label();
            groupBoxResult = new GroupBox();
            buttonExec_ZDE = new Button();
            buttonInfo_ZDE = new Button();
            dataGridViewResult_ZDE = new DataGridView();
            labelResult = new Label();
            groupBoxCond_ZDE.SuspendLayout();
            groupBoxResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_ZDE).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCond_ZDE
            // 
            groupBoxCond_ZDE.Controls.Add(labelCond_ZDE);
            groupBoxCond_ZDE.Location = new Point(12, 12);
            groupBoxCond_ZDE.Name = "groupBoxCond_ZDE";
            groupBoxCond_ZDE.Size = new Size(390, 416);
            groupBoxCond_ZDE.TabIndex = 0;
            groupBoxCond_ZDE.TabStop = false;
            groupBoxCond_ZDE.Text = "Условие";
            // 
            // labelCond_ZDE
            // 
            labelCond_ZDE.Location = new Point(6, 19);
            labelCond_ZDE.Name = "labelCond_ZDE";
            labelCond_ZDE.Size = new Size(378, 391);
            labelCond_ZDE.TabIndex = 1;
            labelCond_ZDE.Text = resources.GetString("labelCond_ZDE.Text");
            // 
            // groupBoxResult
            // 
            groupBoxResult.Controls.Add(buttonExec_ZDE);
            groupBoxResult.Controls.Add(buttonInfo_ZDE);
            groupBoxResult.Controls.Add(dataGridViewResult_ZDE);
            groupBoxResult.Controls.Add(labelResult);
            groupBoxResult.Location = new Point(408, 12);
            groupBoxResult.Name = "groupBoxResult";
            groupBoxResult.Size = new Size(649, 426);
            groupBoxResult.TabIndex = 1;
            groupBoxResult.TabStop = false;
            groupBoxResult.Text = "Вывод данных";
            // 
            // buttonExec_ZDE
            // 
            buttonExec_ZDE.Location = new Point(535, 376);
            buttonExec_ZDE.Name = "buttonExec_ZDE";
            buttonExec_ZDE.Size = new Size(108, 44);
            buttonExec_ZDE.TabIndex = 3;
            buttonExec_ZDE.Text = "Выполнить";
            buttonExec_ZDE.UseVisualStyleBackColor = true;
            buttonExec_ZDE.Click += buttonDone_ZDE_Click;
            // 
            // buttonInfo_ZDE
            // 
            buttonInfo_ZDE.Location = new Point(479, 376);
            buttonInfo_ZDE.Name = "buttonInfo_ZDE";
            buttonInfo_ZDE.Size = new Size(50, 44);
            buttonInfo_ZDE.TabIndex = 2;
            buttonInfo_ZDE.Text = "?";
            buttonInfo_ZDE.UseVisualStyleBackColor = true;
            // 
            // dataGridViewResult_ZDE
            // 
            dataGridViewResult_ZDE.AllowUserToAddRows = false;
            dataGridViewResult_ZDE.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_ZDE.ColumnHeadersVisible = false;
            dataGridViewResult_ZDE.Location = new Point(6, 37);
            dataGridViewResult_ZDE.Name = "dataGridViewResult_ZDE";
            dataGridViewResult_ZDE.ReadOnly = true;
            dataGridViewResult_ZDE.RowHeadersVisible = false;
            dataGridViewResult_ZDE.Size = new Size(410, 373);
            dataGridViewResult_ZDE.TabIndex = 1;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(6, 19);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(63, 15);
            labelResult.TabIndex = 0;
            labelResult.Text = "Результат:";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1069, 450);
            Controls.Add(groupBoxResult);
            Controls.Add(groupBoxCond_ZDE);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 3 | Вариант 23 | Залялетдинов Д. Э.";
            Load += FormMain_Load;
            groupBoxCond_ZDE.ResumeLayout(false);
            groupBoxResult.ResumeLayout(false);
            groupBoxResult.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_ZDE).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCond_ZDE;
        private Label labelCond_ZDE;
        private GroupBox groupBoxResult;
        private Label labelResult;
        private Button buttonInfo_ZDE;
        private DataGridView dataGridViewResult_ZDE;
        private Button buttonExec_ZDE;
    }
}

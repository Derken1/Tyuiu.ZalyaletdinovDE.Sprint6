namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task1.V9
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
            groupBoxInput_ZDE = new GroupBox();
            textBoxStopStep_ZDE = new TextBox();
            labelStopStep_ZDE = new Label();
            textBoxStartStep_ZDE = new TextBox();
            labelStartStep_ZDE = new Label();
            buttonInfo_ZDE = new Button();
            buttonExec_ZDE = new Button();
            groupBoxResult_ZDE = new GroupBox();
            textBoxResult_ZDE = new TextBox();
            labelResult_ZDE = new Label();
            groupBoxCond_ZDE.SuspendLayout();
            groupBoxInput_ZDE.SuspendLayout();
            groupBoxResult_ZDE.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxCond_ZDE
            // 
            groupBoxCond_ZDE.Controls.Add(labelCond_ZDE);
            groupBoxCond_ZDE.Location = new Point(12, 12);
            groupBoxCond_ZDE.Name = "groupBoxCond_ZDE";
            groupBoxCond_ZDE.Size = new Size(544, 365);
            groupBoxCond_ZDE.TabIndex = 0;
            groupBoxCond_ZDE.TabStop = false;
            groupBoxCond_ZDE.Text = "Условие";
            // 
            // labelCond_ZDE
            // 
            labelCond_ZDE.Location = new Point(6, 19);
            labelCond_ZDE.Name = "labelCond_ZDE";
            labelCond_ZDE.Size = new Size(532, 343);
            labelCond_ZDE.TabIndex = 0;
            labelCond_ZDE.Text = resources.GetString("labelCond_ZDE.Text");
            // 
            // groupBoxInput_ZDE
            // 
            groupBoxInput_ZDE.Controls.Add(textBoxStopStep_ZDE);
            groupBoxInput_ZDE.Controls.Add(labelStopStep_ZDE);
            groupBoxInput_ZDE.Controls.Add(textBoxStartStep_ZDE);
            groupBoxInput_ZDE.Controls.Add(labelStartStep_ZDE);
            groupBoxInput_ZDE.Location = new Point(12, 383);
            groupBoxInput_ZDE.Name = "groupBoxInput_ZDE";
            groupBoxInput_ZDE.Size = new Size(313, 55);
            groupBoxInput_ZDE.TabIndex = 1;
            groupBoxInput_ZDE.TabStop = false;
            groupBoxInput_ZDE.Text = "Ввод данных";
            // 
            // textBoxStopStep_ZDE
            // 
            textBoxStopStep_ZDE.Location = new Point(156, 32);
            textBoxStopStep_ZDE.Name = "textBoxStopStep_ZDE";
            textBoxStopStep_ZDE.Size = new Size(144, 23);
            textBoxStopStep_ZDE.TabIndex = 3;
            // 
            // labelStopStep_ZDE
            // 
            labelStopStep_ZDE.AutoSize = true;
            labelStopStep_ZDE.Location = new Point(156, 19);
            labelStopStep_ZDE.Name = "labelStopStep_ZDE";
            labelStopStep_ZDE.Size = new Size(75, 15);
            labelStopStep_ZDE.TabIndex = 2;
            labelStopStep_ZDE.Text = "Конец шага:";
            // 
            // textBoxStartStep_ZDE
            // 
            textBoxStartStep_ZDE.Location = new Point(6, 32);
            textBoxStartStep_ZDE.Name = "textBoxStartStep_ZDE";
            textBoxStartStep_ZDE.Size = new Size(144, 23);
            textBoxStartStep_ZDE.TabIndex = 1;
            // 
            // labelStartStep_ZDE
            // 
            labelStartStep_ZDE.AutoSize = true;
            labelStartStep_ZDE.Location = new Point(6, 19);
            labelStartStep_ZDE.Name = "labelStartStep_ZDE";
            labelStartStep_ZDE.Size = new Size(72, 15);
            labelStartStep_ZDE.TabIndex = 0;
            labelStartStep_ZDE.Text = "Старт шага:";
            // 
            // buttonInfo_ZDE
            // 
            buttonInfo_ZDE.BackColor = Color.FromArgb(128, 255, 255);
            buttonInfo_ZDE.Location = new Point(331, 392);
            buttonInfo_ZDE.Name = "buttonInfo_ZDE";
            buttonInfo_ZDE.Size = new Size(75, 46);
            buttonInfo_ZDE.TabIndex = 2;
            buttonInfo_ZDE.Text = "Справка";
            buttonInfo_ZDE.UseVisualStyleBackColor = false;
            // 
            // buttonExec_ZDE
            // 
            buttonExec_ZDE.BackColor = Color.Lime;
            buttonExec_ZDE.Location = new Point(412, 392);
            buttonExec_ZDE.Name = "buttonExec_ZDE";
            buttonExec_ZDE.Size = new Size(144, 46);
            buttonExec_ZDE.TabIndex = 3;
            buttonExec_ZDE.Text = "Выполнить";
            buttonExec_ZDE.UseVisualStyleBackColor = false;
            buttonExec_ZDE.Click += buttonExec_ZDE_Click;
            // 
            // groupBoxResult_ZDE
            // 
            groupBoxResult_ZDE.Controls.Add(textBoxResult_ZDE);
            groupBoxResult_ZDE.Controls.Add(labelResult_ZDE);
            groupBoxResult_ZDE.Location = new Point(562, 12);
            groupBoxResult_ZDE.Name = "groupBoxResult_ZDE";
            groupBoxResult_ZDE.Size = new Size(226, 426);
            groupBoxResult_ZDE.TabIndex = 4;
            groupBoxResult_ZDE.TabStop = false;
            groupBoxResult_ZDE.Text = "Вывод данных";
            // 
            // textBoxResult_ZDE
            // 
            textBoxResult_ZDE.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxResult_ZDE.Location = new Point(6, 37);
            textBoxResult_ZDE.Multiline = true;
            textBoxResult_ZDE.Name = "textBoxResult_ZDE";
            textBoxResult_ZDE.ReadOnly = true;
            textBoxResult_ZDE.Size = new Size(214, 383);
            textBoxResult_ZDE.TabIndex = 1;
            // 
            // labelResult_ZDE
            // 
            labelResult_ZDE.AutoSize = true;
            labelResult_ZDE.Location = new Point(6, 19);
            labelResult_ZDE.Name = "labelResult_ZDE";
            labelResult_ZDE.Size = new Size(63, 15);
            labelResult_ZDE.TabIndex = 0;
            labelResult_ZDE.Text = "Результат:";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBoxResult_ZDE);
            Controls.Add(buttonExec_ZDE);
            Controls.Add(buttonInfo_ZDE);
            Controls.Add(groupBoxInput_ZDE);
            Controls.Add(groupBoxCond_ZDE);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 1 | Вариант 9 | Залялетдинов Д. Э.";
            groupBoxCond_ZDE.ResumeLayout(false);
            groupBoxInput_ZDE.ResumeLayout(false);
            groupBoxInput_ZDE.PerformLayout();
            groupBoxResult_ZDE.ResumeLayout(false);
            groupBoxResult_ZDE.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCond_ZDE;
        private Label labelCond_ZDE;
        private GroupBox groupBoxInput_ZDE;
        private TextBox textBoxStopStep_ZDE;
        private Label labelStopStep_ZDE;
        private TextBox textBoxStartStep_ZDE;
        private Label labelStartStep_ZDE;
        private Button buttonInfo_ZDE;
        private Button buttonExec_ZDE;
        private GroupBox groupBoxResult_ZDE;
        private TextBox textBoxResult_ZDE;
        private Label labelResult_ZDE;
    }
}

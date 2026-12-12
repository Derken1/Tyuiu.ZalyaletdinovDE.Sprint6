namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task6.V4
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            buttonOpen_ZDE = new Button();
            buttonExec_ZDE = new Button();
            buttonInfo_ZDE = new Button();
            groupBoxCond_ZDE = new GroupBox();
            label1 = new Label();
            groupBoxInput_ZDE = new GroupBox();
            textBoxInput_ZDE = new TextBox();
            groupBoxResult_ZDE = new GroupBox();
            textBoxResult_ZDE = new TextBox();
            openFileDialogTask_ZDE = new OpenFileDialog();
            toolTipTask_ZDE = new ToolTip(components);
            groupBoxCond_ZDE.SuspendLayout();
            groupBoxInput_ZDE.SuspendLayout();
            groupBoxResult_ZDE.SuspendLayout();
            SuspendLayout();
            // 
            // buttonOpen_ZDE
            // 
            buttonOpen_ZDE.Image = (Image)resources.GetObject("buttonOpen_ZDE.Image");
            buttonOpen_ZDE.Location = new Point(12, 12);
            buttonOpen_ZDE.Name = "buttonOpen_ZDE";
            buttonOpen_ZDE.Size = new Size(94, 62);
            buttonOpen_ZDE.TabIndex = 0;
            buttonOpen_ZDE.UseVisualStyleBackColor = true;
            buttonOpen_ZDE.Click += buttonOpenFile_Click;
            // 
            // buttonExec_ZDE
            // 
            buttonExec_ZDE.Image = (Image)resources.GetObject("buttonExec_ZDE.Image");
            buttonExec_ZDE.Location = new Point(112, 12);
            buttonExec_ZDE.Name = "buttonExec_ZDE";
            buttonExec_ZDE.Size = new Size(94, 62);
            buttonExec_ZDE.TabIndex = 1;
            buttonExec_ZDE.UseVisualStyleBackColor = true;
            buttonExec_ZDE.Click += buttonDone_Click;
            // 
            // buttonInfo_ZDE
            // 
            buttonInfo_ZDE.Image = (Image)resources.GetObject("buttonInfo_ZDE.Image");
            buttonInfo_ZDE.Location = new Point(722, 12);
            buttonInfo_ZDE.Name = "buttonInfo_ZDE";
            buttonInfo_ZDE.Size = new Size(66, 62);
            buttonInfo_ZDE.TabIndex = 2;
            buttonInfo_ZDE.UseVisualStyleBackColor = true;
            buttonInfo_ZDE.Click += buttonHelp_Click;
            // 
            // groupBoxCond_ZDE
            // 
            groupBoxCond_ZDE.Controls.Add(label1);
            groupBoxCond_ZDE.Location = new Point(12, 80);
            groupBoxCond_ZDE.Name = "groupBoxCond_ZDE";
            groupBoxCond_ZDE.Size = new Size(776, 72);
            groupBoxCond_ZDE.TabIndex = 3;
            groupBoxCond_ZDE.TabStop = false;
            groupBoxCond_ZDE.Text = "Условие:";
            // 
            // label1
            // 
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(764, 50);
            label1.TabIndex = 0;
            label1.Text = resources.GetString("label1.Text");
            // 
            // groupBoxInput_ZDE
            // 
            groupBoxInput_ZDE.Controls.Add(textBoxInput_ZDE);
            groupBoxInput_ZDE.Location = new Point(12, 158);
            groupBoxInput_ZDE.Name = "groupBoxInput_ZDE";
            groupBoxInput_ZDE.Size = new Size(399, 280);
            groupBoxInput_ZDE.TabIndex = 4;
            groupBoxInput_ZDE.TabStop = false;
            groupBoxInput_ZDE.Text = "Ввод";
            // 
            // textBoxInput_ZDE
            // 
            textBoxInput_ZDE.Location = new Point(6, 22);
            textBoxInput_ZDE.Multiline = true;
            textBoxInput_ZDE.Name = "textBoxInput_ZDE";
            textBoxInput_ZDE.ScrollBars = ScrollBars.Vertical;
            textBoxInput_ZDE.Size = new Size(387, 252);
            textBoxInput_ZDE.TabIndex = 0;
            // 
            // groupBoxResult_ZDE
            // 
            groupBoxResult_ZDE.Controls.Add(textBoxResult_ZDE);
            groupBoxResult_ZDE.Location = new Point(417, 158);
            groupBoxResult_ZDE.Name = "groupBoxResult_ZDE";
            groupBoxResult_ZDE.Size = new Size(371, 280);
            groupBoxResult_ZDE.TabIndex = 5;
            groupBoxResult_ZDE.TabStop = false;
            groupBoxResult_ZDE.Text = "Вывод";
            // 
            // textBoxResult_ZDE
            // 
            textBoxResult_ZDE.Location = new Point(6, 22);
            textBoxResult_ZDE.Multiline = true;
            textBoxResult_ZDE.Name = "textBoxResult_ZDE";
            textBoxResult_ZDE.ReadOnly = true;
            textBoxResult_ZDE.ScrollBars = ScrollBars.Vertical;
            textBoxResult_ZDE.Size = new Size(359, 252);
            textBoxResult_ZDE.TabIndex = 0;
            // 
            // openFileDialogTask_ZDE
            // 
            openFileDialogTask_ZDE.FileName = "openFileDialog1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBoxResult_ZDE);
            Controls.Add(groupBoxInput_ZDE);
            Controls.Add(groupBoxCond_ZDE);
            Controls.Add(buttonInfo_ZDE);
            Controls.Add(buttonExec_ZDE);
            Controls.Add(buttonOpen_ZDE);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 6 | Вариант 4 | Залялетдинов Д. Э.";
            groupBoxCond_ZDE.ResumeLayout(false);
            groupBoxInput_ZDE.ResumeLayout(false);
            groupBoxInput_ZDE.PerformLayout();
            groupBoxResult_ZDE.ResumeLayout(false);
            groupBoxResult_ZDE.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonOpen_ZDE;
        private Button buttonExec_ZDE;
        private Button buttonInfo_ZDE;
        private GroupBox groupBoxCond_ZDE;
        private Label label1;
        private GroupBox groupBoxInput_ZDE;
        private GroupBox groupBoxResult_ZDE;
        private TextBox textBoxInput_ZDE;
        private TextBox textBoxResult_ZDE;
        private OpenFileDialog openFileDialogTask_ZDE;
        private ToolTip toolTipTask_ZDE;
    }
}

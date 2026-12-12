namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task7.V19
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
            panelOfButtons_ZDE = new Panel();
            buttonSaveFile_ZDE = new Button();
            buttonInfo_ZDE = new Button();
            buttonExec_ZDE = new Button();
            buttonOpen_ZDE = new Button();
            groupBoxCond_ZDE = new GroupBox();
            labelCond_ZDE = new Label();
            groupBoxInput_ZDE = new GroupBox();
            dataGridViewInput_ZDE = new DataGridView();
            groupBoxResult_ZDE = new GroupBox();
            dataGridViewResult_ZDE = new DataGridView();
            openFileDialogTask = new OpenFileDialog();
            saveFileDialogMatrix = new SaveFileDialog();
            toolTipOpen = new ToolTip(components);
            toolTipExec = new ToolTip(components);
            toolTipSave = new ToolTip(components);
            toolTipInfo = new ToolTip(components);
            panelOfButtons_ZDE.SuspendLayout();
            groupBoxCond_ZDE.SuspendLayout();
            groupBoxInput_ZDE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInput_ZDE).BeginInit();
            groupBoxResult_ZDE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_ZDE).BeginInit();
            SuspendLayout();
            // 
            // panelOfButtons_ZDE
            // 
            panelOfButtons_ZDE.Controls.Add(buttonSaveFile_ZDE);
            panelOfButtons_ZDE.Controls.Add(buttonInfo_ZDE);
            panelOfButtons_ZDE.Controls.Add(buttonExec_ZDE);
            panelOfButtons_ZDE.Controls.Add(buttonOpen_ZDE);
            panelOfButtons_ZDE.Location = new Point(12, 12);
            panelOfButtons_ZDE.Name = "panelOfButtons_ZDE";
            panelOfButtons_ZDE.Size = new Size(1126, 64);
            panelOfButtons_ZDE.TabIndex = 0;
            // 
            // buttonSaveFile_ZDE
            // 
            buttonSaveFile_ZDE.Image = (Image)resources.GetObject("buttonSaveFile_ZDE.Image");
            buttonSaveFile_ZDE.Location = new Point(197, 3);
            buttonSaveFile_ZDE.Name = "buttonSaveFile_ZDE";
            buttonSaveFile_ZDE.Size = new Size(99, 58);
            buttonSaveFile_ZDE.TabIndex = 2;
            toolTipSave.SetToolTip(buttonSaveFile_ZDE, "Сохранить обработанные данные в файл в формате CSV");
            buttonSaveFile_ZDE.UseVisualStyleBackColor = true;
            buttonSaveFile_ZDE.Click += buttonSaveFile_ZDE_Click;
            // 
            // buttonInfo_ZDE
            // 
            buttonInfo_ZDE.Image = (Image)resources.GetObject("buttonInfo_ZDE.Image");
            buttonInfo_ZDE.Location = new Point(1032, 3);
            buttonInfo_ZDE.Name = "buttonInfo_ZDE";
            buttonInfo_ZDE.Size = new Size(91, 58);
            buttonInfo_ZDE.TabIndex = 1;
            toolTipInfo.SetToolTip(buttonInfo_ZDE, "Сведения о программе");
            buttonInfo_ZDE.UseVisualStyleBackColor = true;
            buttonInfo_ZDE.Click += buttonHelp_ZDE_Click;
            // 
            // buttonExec_ZDE
            // 
            buttonExec_ZDE.Image = (Image)resources.GetObject("buttonExec_ZDE.Image");
            buttonExec_ZDE.Location = new Point(100, 3);
            buttonExec_ZDE.Name = "buttonExec_ZDE";
            buttonExec_ZDE.Size = new Size(91, 58);
            buttonExec_ZDE.TabIndex = 1;
            toolTipExec.SetToolTip(buttonExec_ZDE, "Выполнить обработку данных");
            buttonExec_ZDE.UseVisualStyleBackColor = true;
            buttonExec_ZDE.Click += buttonDone_ZDE_Click;
            // 
            // buttonOpen_ZDE
            // 
            buttonOpen_ZDE.Image = (Image)resources.GetObject("buttonOpen_ZDE.Image");
            buttonOpen_ZDE.Location = new Point(3, 3);
            buttonOpen_ZDE.Name = "buttonOpen_ZDE";
            buttonOpen_ZDE.Size = new Size(91, 58);
            buttonOpen_ZDE.TabIndex = 0;
            toolTipOpen.SetToolTip(buttonOpen_ZDE, "Открыть файл для обработки данных в CSV");
            buttonOpen_ZDE.UseVisualStyleBackColor = true;
            buttonOpen_ZDE.Click += buttonOpenFile_ZDE_Click;
            // 
            // groupBoxCond_ZDE
            // 
            groupBoxCond_ZDE.Controls.Add(labelCond_ZDE);
            groupBoxCond_ZDE.Location = new Point(12, 82);
            groupBoxCond_ZDE.Name = "groupBoxCond_ZDE";
            groupBoxCond_ZDE.Size = new Size(1132, 83);
            groupBoxCond_ZDE.TabIndex = 1;
            groupBoxCond_ZDE.TabStop = false;
            groupBoxCond_ZDE.Text = "Условие:";
            // 
            // labelCond_ZDE
            // 
            labelCond_ZDE.Location = new Point(0, 19);
            labelCond_ZDE.Name = "labelCond_ZDE";
            labelCond_ZDE.Size = new Size(1126, 61);
            labelCond_ZDE.TabIndex = 0;
            labelCond_ZDE.Text = resources.GetString("labelCond_ZDE.Text");
            // 
            // groupBoxInput_ZDE
            // 
            groupBoxInput_ZDE.Controls.Add(dataGridViewInput_ZDE);
            groupBoxInput_ZDE.Location = new Point(12, 171);
            groupBoxInput_ZDE.Name = "groupBoxInput_ZDE";
            groupBoxInput_ZDE.Size = new Size(561, 350);
            groupBoxInput_ZDE.TabIndex = 2;
            groupBoxInput_ZDE.TabStop = false;
            groupBoxInput_ZDE.Text = "Ввод";
            // 
            // dataGridViewInput_ZDE
            // 
            dataGridViewInput_ZDE.AllowUserToAddRows = false;
            dataGridViewInput_ZDE.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInput_ZDE.ColumnHeadersVisible = false;
            dataGridViewInput_ZDE.Dock = DockStyle.Fill;
            dataGridViewInput_ZDE.Location = new Point(3, 19);
            dataGridViewInput_ZDE.Name = "dataGridViewInput_ZDE";
            dataGridViewInput_ZDE.RowHeadersVisible = false;
            dataGridViewInput_ZDE.Size = new Size(555, 328);
            dataGridViewInput_ZDE.TabIndex = 0;
            // 
            // groupBoxResult_ZDE
            // 
            groupBoxResult_ZDE.Controls.Add(dataGridViewResult_ZDE);
            groupBoxResult_ZDE.Location = new Point(579, 171);
            groupBoxResult_ZDE.Name = "groupBoxResult_ZDE";
            groupBoxResult_ZDE.Size = new Size(561, 350);
            groupBoxResult_ZDE.TabIndex = 3;
            groupBoxResult_ZDE.TabStop = false;
            groupBoxResult_ZDE.Text = "Вывод";
            // 
            // dataGridViewResult_ZDE
            // 
            dataGridViewResult_ZDE.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_ZDE.ColumnHeadersVisible = false;
            dataGridViewResult_ZDE.Dock = DockStyle.Fill;
            dataGridViewResult_ZDE.Location = new Point(3, 19);
            dataGridViewResult_ZDE.Name = "dataGridViewResult_ZDE";
            dataGridViewResult_ZDE.RowHeadersVisible = false;
            dataGridViewResult_ZDE.Size = new Size(555, 328);
            dataGridViewResult_ZDE.TabIndex = 1;
            // 
            // openFileDialogTask
            // 
            openFileDialogTask.FileName = "openFileDialog1";
            // 
            // toolTipOpen
            // 
            toolTipOpen.ToolTipIcon = ToolTipIcon.Info;
            toolTipOpen.ToolTipTitle = "Открыть файл";
            // 
            // toolTipExec
            // 
            toolTipExec.ToolTipIcon = ToolTipIcon.Info;
            toolTipExec.ToolTipTitle = "Выполнить";
            // 
            // toolTipSave
            // 
            toolTipSave.ToolTipIcon = ToolTipIcon.Info;
            toolTipSave.ToolTipTitle = "Сохранить в файл";
            // 
            // toolTipInfo
            // 
            toolTipInfo.ToolTipIcon = ToolTipIcon.Info;
            toolTipInfo.ToolTipTitle = "Справка";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1156, 533);
            Controls.Add(groupBoxResult_ZDE);
            Controls.Add(groupBoxInput_ZDE);
            Controls.Add(groupBoxCond_ZDE);
            Controls.Add(panelOfButtons_ZDE);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 7 | Вариант 19 | Залялетдинов Д. Э.";
            panelOfButtons_ZDE.ResumeLayout(false);
            groupBoxCond_ZDE.ResumeLayout(false);
            groupBoxInput_ZDE.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewInput_ZDE).EndInit();
            groupBoxResult_ZDE.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_ZDE).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelOfButtons_ZDE;
        private Button buttonInfo_ZDE;
        private Button buttonExec_ZDE;
        private Button buttonOpen_ZDE;
        private GroupBox groupBoxCond_ZDE;
        private Label labelCond_ZDE;
        private GroupBox groupBoxInput_ZDE;
        private GroupBox groupBoxResult_ZDE;
        private DataGridView dataGridViewInput_ZDE;
        private DataGridView dataGridViewResult_ZDE;
        private OpenFileDialog openFileDialogTask;
        private SaveFileDialog saveFileDialogMatrix;
        private Button buttonSaveFile_ZDE;
        private ToolTip toolTipOpen;
        private ToolTip toolTipExec;
        private ToolTip toolTipSave;
        private ToolTip toolTipInfo;
    }
}

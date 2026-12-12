using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.ZalyaletdinovDE.Sprint6.Task6.V4.Lib;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task6.V4
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();
        string openFilePath;

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask_ZDE.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogTask_ZDE.FileName;
                textBoxInput_ZDE.Text = File.ReadAllText(openFilePath);
                groupBoxResult_ZDE.Text = "Вывод " + openFileDialogTask_ZDE.FileName;
                buttonExec_ZDE.Enabled = true;
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            textBoxResult_ZDE.Text = ds.CollectTextFromFile(openFilePath);
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
    }
}
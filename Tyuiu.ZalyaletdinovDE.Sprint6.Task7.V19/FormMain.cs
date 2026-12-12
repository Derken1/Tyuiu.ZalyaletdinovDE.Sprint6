using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.ZalyaletdinovDE.Sprint6.Task7.V19.Lib;
using Tyuiu.ZalyaletdinovDE.Sprint6.Task7.V19;

namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task7.V19
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();
        static int rows;
        static int columns;
        static string openFilePath;

        public FormMain()
        {
            InitializeComponent();

            buttonExec_ZDE.Enabled = false;
            buttonSaveFile_ZDE.Enabled = false;
        }

        public static int[,] LoadFromFileData(string filePath)
        {
            string fileData = File.ReadAllText(filePath);
            fileData = fileData.Replace('\n', '\r');
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            rows = lines.Length;
            columns = lines[0].Split(';').Length;

            int[,] arrayValues = new int[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                string[] line_r = lines[r].Split(';');
                for (int c = 0; c < columns; c++)
                {
                    arrayValues[r, c] = Convert.ToInt32(line_r[c]);
                }
            }

            return arrayValues;
        }

        private void buttonOpenFile_ZDE_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogTask.FileName;

                int[,] arrayValues = LoadFromFileData(openFilePath);

                dataGridViewInput_ZDE.ColumnCount = columns;
                dataGridViewInput_ZDE.RowCount = rows;
                dataGridViewResult_ZDE.ColumnCount = columns;
                dataGridViewResult_ZDE.RowCount = rows;

                for (int i = 0; i < columns; i++)
                {
                    dataGridViewInput_ZDE.Columns[i].Width = 35;
                    dataGridViewResult_ZDE.Columns[i].Width = 35;
                }

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        dataGridViewInput_ZDE.Rows[r].Cells[c].Value = arrayValues[r, c];
                    }
                }

                buttonExec_ZDE.Enabled = true;
            }
        }

        private void buttonDone_ZDE_Click(object sender, EventArgs e)
        {
            int[,] arrayValues = ds.GetMatrix(openFilePath);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    dataGridViewResult_ZDE.Rows[r].Cells[c].Value = arrayValues[r, c];
                }
            }

            buttonSaveFile_ZDE.Enabled = true;
        }

        private void buttonSaveFile_ZDE_Click(object sender, EventArgs e)
        {
            saveFileDialogMatrix.FileName = "OutPutFileTask7.csv";
            saveFileDialogMatrix.InitialDirectory = Directory.GetCurrentDirectory();

            if (saveFileDialogMatrix.ShowDialog() == DialogResult.OK)
            {
                string path = saveFileDialogMatrix.FileName;

                FileInfo fileInfo = new FileInfo(path);
                if (fileInfo.Exists)
                {
                    File.Delete(path);
                }

                string str = "";
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        if (j != columns - 1)
                        {
                            str = str + dataGridViewResult_ZDE.Rows[i].Cells[j].Value + ";";
                        }
                        else
                        {
                            str = str + dataGridViewResult_ZDE.Rows[i].Cells[j].Value;
                        }
                    }
                    File.AppendAllText(path, str + Environment.NewLine);
                    str = "";
                }
            }
        }

        private void buttonHelp_ZDE_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
    }
}
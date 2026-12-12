using System;
using System.Windows.Forms;
using Tyuiu.ZalyaletdinovDE.Sprint6.Task3.V23.Lib;

namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task3.V23
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();

        int[,] mtrx = new int[5, 5]
        {
            {   0, -19,  25,  34,  0 },
            { -19, -16,   1,  -5, 34 },
            {   1,  13,  -5, -17, -5 },
            {   3,  -9, -15,  -1,  0 },
            {   1,  20,  15,  -5, 31 }
        };

        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            int rows = mtrx.GetLength(0);
            int cols = mtrx.GetLength(1);

            dataGridViewResult_ZDE.ColumnCount = cols;
            dataGridViewResult_ZDE.RowCount = rows;

            for (int i = 0; i < cols; i++)
            {
                dataGridViewResult_ZDE.Columns[i].Width = 45;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    dataGridViewResult_ZDE.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }
            }
        }

        private void buttonDone_ZDE_Click(object sender, EventArgs e)
        {
            int[,] resMtrx = ds.Calculate(mtrx);

            int rows = resMtrx.GetLength(0);
            int cols = resMtrx.GetLength(1);

            dataGridViewResult_ZDE.ColumnCount = cols;
            dataGridViewResult_ZDE.RowCount = rows;

            for (int i = 0; i < cols; i++)
            {
                dataGridViewResult_ZDE.Columns[i].Width = 45;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    dataGridViewResult_ZDE.Rows[i].Cells[j].Value = Convert.ToString(resMtrx[i, j]);
                }
            }
        }
    }
}
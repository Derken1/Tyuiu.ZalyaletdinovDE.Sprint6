using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.ZalyaletdinovDE.Sprint6.Task5.V29.Lib;

namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task5.V29
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();

        string path = $@"{Directory.GetCurrentDirectory()}\InPutDataFileTask5V29.txt";

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonExec_ZDE_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridViewResult_ZDE.Rows.Clear();
                dataGridViewResult_ZDE.ColumnCount = 2;
                dataGridViewResult_ZDE.Columns[0].Width = 35;
                dataGridViewResult_ZDE.Columns[1].Width = 70;

                this.chartResult_ZDE.ChartAreas[0].AxisX.Title = "Ось X";
                this.chartResult_ZDE.ChartAreas[0].AxisY.Title = "Ось Y";

                this.chartResult_ZDE.Series[0].ChartType = SeriesChartType.Column;
                this.chartResult_ZDE.Series[0].Points.Clear();

                double[] numsMass = ds.LoadFromDataFile(path);

                for (int i = 0; i < numsMass.Length; i++)
                {
                    dataGridViewResult_ZDE.Rows.Add(Convert.ToString(i), Convert.ToString(numsMass[i]));
                    chartResult_ZDE.Series[0].Points.AddXY(i, numsMass[i]);
                }
            }
            catch
            {
                MessageBox.Show("Ошибка при чтении файла InPutFileTask5V29.txt", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonOpen_ZDE_Click(object sender, EventArgs e)
        {
            try
            {
                Process txt = new Process();
                txt.StartInfo.FileName = "notepad.exe";
                txt.StartInfo.Arguments = path;
                txt.Start();
            }
            catch
            {
                MessageBox.Show("Файл не найден по пути:\n" + path, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonInfo_ZDE_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Таск 5 выполнил студент группы РППб-26-1 Залялетдинов Д. Э.",
                "Сообщение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.ZalyaletdinovDE.Sprint6.Task4.V2.Lib;

namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task4.V2
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_ZDE_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_ZDE.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_ZDE.Text);

                double[] valueArray = ds.GetMassFunction(startStep, stopStep);
                int len = valueArray.Length;

                this.chartResult_ZDE.ChartAreas[0].AxisX.Title = "Ось X";
                this.chartResult_ZDE.ChartAreas[0].AxisY.Title = "Ось Y";

                this.chartResult_ZDE.Series[0].Points.Clear();
                textBoxResult_ZDE.Text = "";

                for (int i = 0; i < len; i++)
                {
                    this.chartResult_ZDE.Series[0].Points.AddXY(startStep, valueArray[i]);
                    textBoxResult_ZDE.AppendText(valueArray[i] + Environment.NewLine);
                    startStep++;
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSave_ZDE_Click(object sender, EventArgs e)
        {
            try
            {
                string path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask4.txt";
                File.WriteAllText(path, textBoxResult_ZDE.Text);

                DialogResult dialogResult = MessageBox.Show(
                    "Файл " + path + " сохранен успешно!\n Открыть его в блокноте?",
                    "Сообщение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (dialogResult == DialogResult.Yes)
                {
                    Process txt = new Process();
                    txt.StartInfo.FileName = "notepad.exe";
                    txt.StartInfo.Arguments = path;
                    txt.Start();
                }
            }
            catch
            {
                MessageBox.Show("Сбой при сохранении файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_ZDE_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Таск 4 выполнил студент группы РППб-26-1 Залялетдинов Д. Э.",
                "Сообщение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
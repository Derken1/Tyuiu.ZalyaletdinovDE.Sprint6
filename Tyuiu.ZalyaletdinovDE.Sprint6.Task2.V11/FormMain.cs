using Tyuiu.ZalyaletdinovDE.Sprint6.Task2.V11.Lib;
namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task2.V11
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        DataService ds = new DataService();

        private void buttonExec_ZDE_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_ZDE.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_ZDE.Text);

                int len = ds.GetMassFunction(startStep, stopStep).Length;

                double[] valueArray;
                valueArray = new double[len];

                valueArray = ds.GetMassFunction(startStep, stopStep);

                this.chartFunc_ZDE.Titles.Add("График функции Math.Cos(x) / (x + 1) - Math.Cos(x) * 1.3 + 3 * x");

                this.chartFunc_ZDE.ChartAreas[0].AxisX.Title = "Ось X";
                this.chartFunc_ZDE.ChartAreas[0].AxisX.Title = "Ось Y";

                for (int i = 0; i < len; i++)
                {
                    this.dataGridViewFunc_ZDE.Rows.Add(Convert.ToString(startStep), Convert.ToString(valueArray[i]));

                    this.chartFunc_ZDE.Series[0].Points.AddXY(startStep, valueArray[i]);

                    startStep++;
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonExec_ZDE_MouseEnter(object sender, EventArgs e)
        {
            buttonExec_ZDE.BackColor = Color.Red;
        }

        private void buttonExec_ZDE_MouseLeave(object sender, EventArgs e)
        {
            buttonExec_ZDE.BackColor = Color.Green;
        }

        private void buttonExec_ZDE_MouseDown(object sender, MouseEventArgs e)
        {
            buttonExec_ZDE.BackColor = Color.Blue;
        }
    }
}

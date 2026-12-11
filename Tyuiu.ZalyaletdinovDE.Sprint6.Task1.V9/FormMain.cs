using Tyuiu.ZalyaletdinovDE.Sprint6.Task1.V9.Lib;
namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task1.V9
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        private void buttonExec_ZDE_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_ZDE.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_ZDE.Text);

                string strLine;

                int len = ds.GetMassFunction(startStep, stopStep).Length;

                double[] valueArray;
                valueArray = new double[len];

                valueArray = ds.GetMassFunction(startStep, stopStep);
                textBoxResult_ZDE.Text = "";
                textBoxResult_ZDE.AppendText("+----------+----------+" + Environment.NewLine);
                textBoxResult_ZDE.AppendText("|    X     |   f(X)   |" + Environment.NewLine);
                textBoxResult_ZDE.AppendText("+----------+----------+" + Environment.NewLine);

                for (int i = 0; i < len; i++)
                {
                    strLine = String.Format("|{0,6:d}    |{1, 8:f2}  |", startStep, valueArray[i]);
                    textBoxResult_ZDE.AppendText(strLine + Environment.NewLine);
                    startStep++;
                }
                textBoxResult_ZDE.AppendText("+----------+----------+");
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

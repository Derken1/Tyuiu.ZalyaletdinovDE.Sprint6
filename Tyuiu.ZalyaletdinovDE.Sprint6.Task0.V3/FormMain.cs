using Tyuiu.ZalyaletdinovDE.Sprint6.Task0.V3.Lib;
namespace Tyuiu.ZalyaletdinovDE.Sprint6.Task0.V3
{
    public partial class FormMain : System.Windows.Forms.Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void buttonDone_ZDE_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                textBoxResult_ZDE.Text = Convert.ToString(ds.Calculate(Convert.ToInt32(textBoxVarA_ZDE.Text)));
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

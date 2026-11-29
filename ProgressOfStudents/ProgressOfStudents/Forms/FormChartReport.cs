using ProgressOfStudents.Reports;
using Unity;

namespace ProgressOfStudents.Forms;

public partial class FormChartReport : Form
{
    private readonly IUnityContainer _container;

    public FormChartReport(IUnityContainer container)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));
    }

    private void ButtonSelectPath_Click(object sender, EventArgs e)
    {
        var sfd = new SaveFileDialog { Filter = "Pdf Files | *.pdf" };
        if (sfd.ShowDialog() == DialogResult.OK)
        {
            labelFilePath.Text = sfd.FileName;
        }
    }

    private void ButtonBuild_Click(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(labelFilePath.Text) ||
                labelFilePath.Text == "Файл не выбран")
            {
                throw new Exception("Не выбран файл для сохранения отчета");
            }

            if (_container.Resolve<ChartReport>().CreateChart(
                labelFilePath.Text, dateTimePickerDate.Value))
            {
                MessageBox.Show("Отчет сформирован", "Отчеты",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("При создании отчета возникли ошибки, подробности в логах",
                    "Отчеты", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при создании отчета",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

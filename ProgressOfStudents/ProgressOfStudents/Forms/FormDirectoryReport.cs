using ProgressOfStudents.Reports;
using Unity;

namespace ProgressOfStudents.Forms;

public partial class FormDirectoryReport : Form
{
    private readonly IUnityContainer _container;

    public FormDirectoryReport(IUnityContainer container)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));
    }

    private void buttonBuild_Click(object sender, EventArgs e)
    {
        try
        {
            if (!checkBoxDeanOffices.Checked && !checkBoxDepartments.Checked &&
                !checkBoxDisciplines.Checked && !checkBoxTeachers.Checked)
            {
                throw new Exception("Не выбран ни один справочник для выгрузки");
            }

            var sfd = new SaveFileDialog { Filter = "Docx Files | *.docx" };
            if (sfd.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            if (_container.Resolve<DocReport>().CreateDoc(sfd.FileName,
                checkBoxDeanOffices.Checked, checkBoxDepartments.Checked,
                checkBoxDisciplines.Checked, checkBoxTeachers.Checked))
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

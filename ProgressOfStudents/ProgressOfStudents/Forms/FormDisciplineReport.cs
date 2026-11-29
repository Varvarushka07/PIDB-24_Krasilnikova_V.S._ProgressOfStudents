using ProgressOfStudents.Reports;
using ProgressOfStudents.Repositories;
using Unity;

namespace ProgressOfStudents.Forms;

public partial class FormDisciplineReport : Form
{
    private readonly IDisciplineRepository _disciplineRepository;
    private readonly IUnityContainer _container;

    public FormDisciplineReport(IDisciplineRepository disciplineRepository,
        IUnityContainer container)
    {
        InitializeComponent();
        _disciplineRepository = disciplineRepository ?? throw new ArgumentNullException(nameof(disciplineRepository));
        _container = container ?? throw new ArgumentNullException(nameof(container));

        comboBoxDiscipline.DataSource = _disciplineRepository.ReadDisciplines();
        comboBoxDiscipline.DisplayMember = "Name";
        comboBoxDiscipline.ValueMember = "Id";
    }

    private void ButtonSelectPath_Click(object sender, EventArgs e)
    {
        var sfd = new SaveFileDialog { Filter = "Excel Files | *.xlsx" };
        if (sfd.ShowDialog() == DialogResult.OK)
        {
            textBoxFilePath.Text = sfd.FileName;
        }
    }

    private void ButtonBuild_Click(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(textBoxFilePath.Text))
            {
                throw new Exception("Не выбран файл для сохранения отчета");
            }
            if (comboBoxDiscipline.SelectedItem == null ||
                comboBoxDiscipline.SelectedIndex == -1)
            {
                throw new Exception("Не выбрана дисциплина");
            }
            if (dateTimePickerStart.Value.Date > dateTimePickerEnd.Value.Date)
            {
                throw new Exception("Дата начала должна быть раньше даты окончания");
            }

            if (_container.Resolve<TableReport>().CreateTable(textBoxFilePath.Text,
                (int)comboBoxDiscipline.SelectedValue!,
                dateTimePickerStart.Value, dateTimePickerEnd.Value))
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

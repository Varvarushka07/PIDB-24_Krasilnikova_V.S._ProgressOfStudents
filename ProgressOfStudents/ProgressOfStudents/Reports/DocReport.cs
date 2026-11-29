using Microsoft.Extensions.Logging;
using ProgressOfStudents.Repositories;

namespace ProgressOfStudents.Reports;

internal class DocReport
{
    private readonly IDeanOfficeRepository _deanOfficeRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IDisciplineRepository _disciplineRepository;
    private readonly ITeacherRepository _teacherRepository;
    private readonly ILogger<DocReport> _logger;

    public DocReport(IDeanOfficeRepository deanOfficeRepository,
        IDepartmentRepository departmentRepository,
        IDisciplineRepository disciplineRepository,
        ITeacherRepository teacherRepository,
        ILogger<DocReport> logger)
    {
        _deanOfficeRepository = deanOfficeRepository ?? throw new ArgumentNullException(nameof(deanOfficeRepository));
        _departmentRepository = departmentRepository ?? throw new ArgumentNullException(nameof(departmentRepository));
        _disciplineRepository = disciplineRepository ?? throw new ArgumentNullException(nameof(disciplineRepository));
        _teacherRepository = teacherRepository ?? throw new ArgumentNullException(nameof(teacherRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public bool CreateDoc(string filePath,
        bool includeDeanOffices, bool includeDepartments,
        bool includeDisciplines, bool includeTeachers)
    {
        try
        {
            _logger.LogInformation("Формирование документа со справочниками: деканаты={DeanOffices}, кафедры={Departments}, дисциплины={Disciplines}, преподаватели={Teachers}",
                includeDeanOffices, includeDepartments, includeDisciplines, includeTeachers);

            var builder = new WordBuilder(filePath)
                .AddHeader("Документ со справочниками");

            if (includeDeanOffices)
            {
                builder.AddParagraph("Деканаты")
                    .AddTable([2500, 2500, 1500], GetDeanOffices());
            }

            if (includeDepartments)
            {
                builder.AddParagraph("Кафедры")
                    .AddTable([2000, 2000, 1500, 2500], GetDepartments());
            }

            if (includeDisciplines)
            {
                builder.AddParagraph("Дисциплины")
                    .AddTable([3000, 1500], GetDisciplines());
            }

            if (includeTeachers)
            {
                builder.AddParagraph("Преподаватели")
                    .AddTable([3000], GetTeachers());
            }

            builder.Build();

            _logger.LogInformation("Документ со справочниками успешно сформирован: {FilePath}", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании документа со справочниками");
            return false;
        }
    }

    private List<string[]> GetDeanOffices()
    {
        return
        [
            ["Название", "ФИО декана", "Телефон"],
            .. _deanOfficeRepository.ReadDeanOffices()
                .Select(x => new string[] { x.Name, x.DeanFullName, x.Phone }),
        ];
    }

    private List<string[]> GetDepartments()
    {
        var deanOffices = _deanOfficeRepository.ReadDeanOffices();

        return
        [
            ["Название", "ФИО заведующего", "Телефон", "Деканат"],
            .. _departmentRepository.ReadDepartments()
                .Select(x => new string[]
                {
                    x.Name,
                    x.HeadFullName,
                    x.Phone,
                    deanOffices.FirstOrDefault(d => d.Id == x.DeanOfficeId)?.Name ?? "—"
                }),
        ];
    }

    private List<string[]> GetDisciplines()
    {
        return
        [
            ["Название", "Часы"],
            .. _disciplineRepository.ReadDisciplines()
                .Select(x => new string[] { x.Name, x.Hours.ToString() }),
        ];
    }

    private List<string[]> GetTeachers()
    {
        return
        [
            ["ФИО"],
            .. _teacherRepository.ReadTeachers()
                .Select(x => new string[] { x.FullName }),
        ];
    }
}

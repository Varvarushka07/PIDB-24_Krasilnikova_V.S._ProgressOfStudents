using Microsoft.Extensions.Logging;
using ProgressOfStudents.Entities.Enums;
using ProgressOfStudents.Repositories;

namespace ProgressOfStudents.Reports;

internal class TableReport
{
    private readonly IDisciplineAssignmentRepository _assignmentRepository;
    private readonly IAcademicPerformanceRepository _performanceRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly ILogger<TableReport> _logger;

    public TableReport(IDisciplineAssignmentRepository assignmentRepository,
        IAcademicPerformanceRepository performanceRepository,
        IStudentRepository studentRepository,
        ILogger<TableReport> logger)
    {
        _assignmentRepository = assignmentRepository ?? throw new ArgumentNullException(nameof(assignmentRepository));
        _performanceRepository = performanceRepository ?? throw new ArgumentNullException(nameof(performanceRepository));
        _studentRepository = studentRepository ?? throw new ArgumentNullException(nameof(studentRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public bool CreateTable(string filePath, int disciplineId, DateTime startDate, DateTime endDate)
    {
        try
        {
            _logger.LogInformation("Формирование отчета по дисциплине {DisciplineId} за период с {StartDate} по {EndDate}",
                disciplineId, startDate, endDate);

            new ExcelBuilder(filePath)
                .AddHeader("Сводка по дисциплине", 0, 5)
                .AddParagraph($"за период с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}", 0)
                .AddTable([12, 12, 10, 10, 15], GetData(disciplineId, startDate, endDate))
                .Build();

            _logger.LogInformation("Отчет успешно сформирован: {FilePath}", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании отчета");
            return false;
        }
    }

    private List<string[]> GetData(int disciplineId, DateTime startDate, DateTime endDate)
    {
        var students = _studentRepository.ReadStudents();
        var assignments = _assignmentRepository.ReadAssignments();

        var performances = _performanceRepository.ReadPerformances()
            .Where(x => x.ExamDate.Date >= startDate.Date && x.ExamDate.Date <= endDate.Date)
            .ToList();

        var grades = performances
            .Where(x => assignments.Any(a => a.Id == x.AssignmentId && a.DisciplineId == disciplineId))
            .Select(x =>
            {
                var assignment = assignments.FirstOrDefault(a => a.Id == x.AssignmentId);
                return new
                {
                    Name = students.FirstOrDefault(s => s.Id == x.StudentId)?.FullName ?? "—",
                    Date = (DateTime?)x.ExamDate,
                    Grade = (int?)x.Grade,
                    Control = x.ControlType switch
                    {
                        ControlType.Exam => "Экзамен",
                        ControlType.Credit => "Зачет",
                        ControlType.Test => "Контрольная",
                        ControlType.Coursework => "Курсовая",
                        _ => string.Empty
                    },
                    Semester = (int?)assignment?.Semester,
                    AcademicYear = assignment?.AcademicYear ?? string.Empty,
                };
            });

        var assignmentsRows = assignments
            .Where(x => x.DisciplineId == disciplineId)
            .Where(x => performances.All(p => p.AssignmentId != x.Id))
            .Select(x => new
            {
                Name = string.Empty,
                Date = (DateTime?)null,
                Grade = (int?)null,
                Control = string.Empty,
                Semester = (int?)x.Semester,
                AcademicYear = x.AcademicYear,
            });

        var data = grades.Union(assignmentsRows).OrderBy(x => x.Date ?? DateTime.MaxValue);

        return
        [
            ["Студент", "Дата", "Оценка", "Контроль", "Семестр"],
            .. data.Select(x =>
            {
                var semesterText = x.Semester == null
                    ? x.AcademicYear
                    : string.IsNullOrEmpty(x.AcademicYear)
                        ? x.Semester.Value.ToString()
                        : $"{x.Semester} ({x.AcademicYear})";
                return new string[]
                {
                    x.Name,
                    x.Date?.ToString("dd.MM.yyyy") ?? string.Empty,
                    x.Grade?.ToString() ?? string.Empty,
                    x.Control,
                    semesterText,
                };
            }),
            ["Всего", "", data.Sum(x => x.Grade ?? 0).ToString(), "", ""],
        ];
    }
}

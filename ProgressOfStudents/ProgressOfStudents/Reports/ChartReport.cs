using Microsoft.Extensions.Logging;
using ProgressOfStudents.Repositories;

namespace ProgressOfStudents.Reports;
internal class ChartReport
{
    private readonly IDisciplineRepository _disciplineRepository;
    private readonly IDisciplineAssignmentRepository _assignmentRepository;
    private readonly IAcademicPerformanceRepository _performanceRepository;
    private readonly ILogger<ChartReport> _logger;

    public ChartReport(IDisciplineRepository disciplineRepository,
        IDisciplineAssignmentRepository assignmentRepository,
        IAcademicPerformanceRepository performanceRepository,
        ILogger<ChartReport> logger)
    {
        _disciplineRepository = disciplineRepository ?? throw new ArgumentNullException(nameof(disciplineRepository));
        _assignmentRepository = assignmentRepository ?? throw new ArgumentNullException(nameof(assignmentRepository));
        _performanceRepository = performanceRepository ?? throw new ArgumentNullException(nameof(performanceRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public bool CreateChart(string filePath, DateTime dateTime)
    {
        try
        {
            _logger.LogInformation("Формирование диаграммы на дату {Date}", dateTime);

            new PdfBuilder(filePath)
                .AddHeader("Успеваемость студентов")
                .AddPieChart($"Распределение оценок по дисциплинам на {dateTime:dd.MM.yyyy}", GetData(dateTime))
                .Build();

            _logger.LogInformation("Диаграмма успешно сформирована: {FilePath}", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании диаграммы");
            return false;
        }
    }

    private List<(string Caption, double Value)> GetData(DateTime dateTime)
    {
        var assignments = _assignmentRepository.ReadAssignments();
        var disciplines = _disciplineRepository.ReadDisciplines();

        return _performanceRepository.ReadPerformances()
            .Where(x => x.ExamDate.Date == dateTime.Date)
            .GroupBy(x => assignments.FirstOrDefault(a => a.Id == x.AssignmentId)?.DisciplineId ?? 0,
                (key, group) => new { DisciplineId = key, Count = group.Count() })
            .Select(x => (
                disciplines.FirstOrDefault(d => d.Id == x.DisciplineId)?.Name
                    ?? $"Дисциплина #{x.DisciplineId}",
                (double)x.Count))
            .ToList();
    }
}

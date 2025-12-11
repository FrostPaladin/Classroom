using Domain.Interfaces;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Business_Logic.Services
{
    public class GradeService : IGradeService
    {
        private readonly IRepositoryWrapper _repositoryWrapper;

        public GradeService(IRepositoryWrapper repositoryWrapper)
        {
            _repositoryWrapper = repositoryWrapper;
        }

        public async Task<List<Grade>> GetAll()
        {
            return await _repositoryWrapper.Grade.FindAll();
        }

        public async Task<Grade> GetById(int id)
        {
            var grades = await _repositoryWrapper.Grade.FindByCondition(x => x.Id == id);
            return grades.FirstOrDefault() ?? throw new Exception($"Grade with id {id} not found");
        }

        public async Task<Grade> Create(Grade grade)
        {
            // Проверяем существование submission
            var submission = await _repositoryWrapper.Submission
                .FindByCondition(s => s.Id == grade.SubmissionId);
            if (!submission.Any())
                throw new Exception($"Submission with id {grade.SubmissionId} not found");

            // Проверяем, не оценена ли уже работа
            var existingGrade = await _repositoryWrapper.Grade
                .GetBySubmissionId(grade.SubmissionId);
            if (existingGrade != null)
                throw new Exception($"Submission already graded");

            grade.GradedAt = DateTime.UtcNow;
            await _repositoryWrapper.Grade.Create(grade);
            await _repositoryWrapper.Save();
            return grade;
        }

        public async Task Update(Grade grade)
        {
            _repositoryWrapper.Grade.Update(grade);
            await _repositoryWrapper.Save();
        }

        public async Task Delete(int id)
        {
            var grade = await GetById(id);
            await _repositoryWrapper.Grade.Delete(grade);
            await _repositoryWrapper.Save();
        }

        public async Task<List<Grade>> GetByStudent(int studentId)
        {
            return await _repositoryWrapper.Grade.GetGradesByStudent(studentId);
        }

        public async Task<List<Grade>> GetByAssignment(int assignmentId)
        {
            return await _repositoryWrapper.Grade.GetGradesByAssignment(assignmentId);
        }

        public async Task<List<Grade>> GetByCourse(int courseId)
        {
            return await _repositoryWrapper.Grade.GetGradesByCourse(courseId);
        }

        public async Task<decimal> GetStudentAverage(int studentId)
        {
            return await _repositoryWrapper.Grade.GetStudentAverageGrade(studentId);
        }

        public async Task<GradeStatistics> GetAssignmentStatistics(int assignmentId)
        {
            var grades = await GetByAssignment(assignmentId);
            var graded = grades.Where(g => g.PointsEarned.HasValue).ToList();

            if (!graded.Any())
                return new GradeStatistics { TotalGraded = 0 };

            var pointsEarned = graded.Select(g => g.PointsEarned!.Value).ToList();
            var maxPoints = graded.First().MaxPoints ?? 100;

            return new GradeStatistics
            {
                AverageGrade = pointsEarned.Average(),
                HighestGrade = pointsEarned.Max(),
                LowestGrade = pointsEarned.Min(),
                TotalGraded = graded.Count,
                TotalUngraded = grades.Count - graded.Count,
                GradeDistribution = CalculateGradeDistribution(graded, maxPoints)
            };
        }

        private Dictionary<string, int> CalculateGradeDistribution(List<Grade> grades, decimal maxPoints)
        {
            var distribution = new Dictionary<string, int>
            {
                ["A (90-100%)"] = 0,
                ["B (80-89%)"] = 0,
                ["C (70-79%)"] = 0,
                ["D (60-69%)"] = 0,
                ["F (<60%)"] = 0
            };

            foreach (var grade in grades)
            {
                if (!grade.PointsEarned.HasValue || grade.MaxPoints == 0)
                    continue;

                var percentage = (grade.PointsEarned.Value / maxPoints) * 100;

                if (percentage >= 90) distribution["A (90-100%)"]++;
                else if (percentage >= 80) distribution["B (80-89%)"]++;
                else if (percentage >= 70) distribution["C (70-79%)"]++;
                else if (percentage >= 60) distribution["D (60-69%)"]++;
                else distribution["F (<60%)"]++;
            }

            return distribution;
        }
    }
}
using Domain.Interfaces;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Business_Logic.Services
{
    public class SubmissionService : ISubmissionService
    {
        private readonly IRepositoryWrapper _repositoryWrapper;

        public SubmissionService(IRepositoryWrapper repositoryWrapper)
        {
            _repositoryWrapper = repositoryWrapper;
        }

        public async Task<List<Submission>> GetAll()
        {
            return await _repositoryWrapper.Submission.FindAll();
        }

        public async Task<Submission> GetById(int id)
        {
            var submissions = await _repositoryWrapper.Submission.FindByCondition(x => x.Id == id);
            return submissions.FirstOrDefault() ?? throw new Exception($"Submission with id {id} not found");
        }

        public async Task<List<Submission>> GetByAssignment(int assignmentId)
        {
            return await _repositoryWrapper.Submission.GetSubmissionsByAssignment(assignmentId);
        }

        public async Task<List<Submission>> GetByStudent(int studentId)
        {
            return await _repositoryWrapper.Submission.GetSubmissionsByStudent(studentId);
        }

        public async Task<Grade> GradeSubmission(int submissionId, Grade grade)
        {
            // Проверяем существование отправки
            var submission = await GetById(submissionId);

            // Проверяем, не оценена ли уже
            var existingGrade = await _repositoryWrapper.Grade.GetBySubmissionId(submissionId);
            if (existingGrade != null)
                throw new Exception("Submission already graded");

            grade.SubmissionId = submissionId;
            grade.StudentId = submission.StudentId;
            grade.AssignmentId = submission.AssignmentId;
            grade.GradedAt = DateTime.UtcNow;

            await _repositoryWrapper.Grade.Create(grade);

            // Обновляем статус отправки
            submission.Status = "graded";
            _repositoryWrapper.Submission.Update(submission);

            await _repositoryWrapper.Save();

            return grade;
        }

        public async Task<Grade?> GetGrade(int submissionId)
        {
            return await _repositoryWrapper.Grade.GetBySubmissionId(submissionId);
        }
    }
}
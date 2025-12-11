using Domain.Interfaces;
using Domain.Models;

namespace Business_Logic.Services
{
    public class AssignmentService : IAssignmentService
    {
        private readonly IRepositoryWrapper _repositoryWrapper;

        public AssignmentService(IRepositoryWrapper repositoryWrapper)
        {
            _repositoryWrapper = repositoryWrapper;
        }

        public async Task<List<Assignment>> GetAll()
        {
            return await _repositoryWrapper.Assignment.FindAll();
        }

        public async Task<Assignment> GetById(int id)
        {
            var assignments = await _repositoryWrapper.Assignment.FindByCondition(x => x.Id == id);
            return assignments.FirstOrDefault() ?? throw new Exception($"Assignment with id {id} not found");
        }

        public async Task<List<Assignment>> GetAssignmentsByCourse(int courseId)
        {
            return await _repositoryWrapper.Assignment.GetAssignmentsByCourse(courseId);
        }

        public async Task<List<Assignment>> GetAssignmentsByTeacher(int teacherId)
        {
            return await _repositoryWrapper.Assignment.GetAssignmentsByTeacher(teacherId);
        }

        public async Task<List<Assignment>> GetAssignmentsForStudent(int studentId)
        {
            return await _repositoryWrapper.Assignment.GetAssignmentsForStudent(studentId);
        }

        public async Task<Assignment> Create(Assignment assignment)
        {
            // Проверяем существование курса
            var course = await _repositoryWrapper.Course.FindByCondition(x => x.Id == assignment.CourseId);
            if (!course.Any())
                throw new Exception($"Course with id {assignment.CourseId} not found");

            await _repositoryWrapper.Assignment.Create(assignment);
            await _repositoryWrapper.Save();
            return assignment;
        }

        public async Task Update(Assignment assignment)
        {
            _repositoryWrapper.Assignment.Update(assignment);
            await _repositoryWrapper.Save();
        }

        public async Task Delete(int id)
        {
            var assignment = await GetById(id);
            await _repositoryWrapper.Assignment.Delete(assignment);
            await _repositoryWrapper.Save();
        }

        public async Task<List<Submission>> GetSubmissions(int assignmentId)
        {
            return await _repositoryWrapper.Submission.GetSubmissionsByAssignment(assignmentId);
        }

        public async Task<Submission> SubmitAssignment(int assignmentId, int studentId, Submission submission)
        {
            // Проверяем существование задания
            await GetById(assignmentId);

            // Проверяем, не отправлял ли уже студент
            var existing = await _repositoryWrapper.Submission
                .GetStudentSubmission(assignmentId, studentId);

            if (existing != null)
                throw new Exception("Student already submitted this assignment");

            submission.AssignmentId = assignmentId;
            submission.StudentId = studentId;
            submission.SubmittedAt = DateTime.UtcNow;

            await _repositoryWrapper.Submission.Create(submission);
            await _repositoryWrapper.Save();

            return submission;
        }

        public async Task<Grade> GradeSubmission(int submissionId, Grade grade)
        {
            // Проверяем существование отправки
            var submissions = await _repositoryWrapper.Submission
                .FindByCondition(x => x.Id == submissionId);

            var submission = submissions.FirstOrDefault();
            if (submission == null)
                throw new Exception($"Submission with id {submissionId} not found");

            grade.SubmissionId = submissionId;
            grade.GradedAt = DateTime.UtcNow;

            await _repositoryWrapper.Grade.Create(grade);

            // Обновляем статус отправки
            submission.Status = "graded";
            _repositoryWrapper.Submission.Update(submission);

            await _repositoryWrapper.Save();

            return grade;
        }

        public async Task<decimal> GetAssignmentAverageGrade(int assignmentId)
        {
            return await _repositoryWrapper.Grade.GetAssignmentAverageGrade(assignmentId);
        }

        public async Task<bool> IsSubmissionGraded(int submissionId)
        {
            return await _repositoryWrapper.Grade.IsSubmissionGraded(submissionId);
        }
    }
}
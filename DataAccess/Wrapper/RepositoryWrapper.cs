using Domain.Models;
using Domain.Interfaces;
using DataAccess.Repositories;

namespace DataAccess.Wrapper
{
    public class RepositoryWrapper : IRepositoryWrapper
    {
        private ClasroomContext _repoContext;

        private IUserRepository _user;
        private ICourseRepository _course;
        private IAssignmentRepository _assignment;
        private ISubmissionRepository _submission;
        private IGradeRepository _grade;
        private ICourseEnrollmentRepository _courseEnrollment;

        public IUserRepository User
        {
            get
            {
                if (_user == null)
                {
                    _user = new UserRepository(_repoContext);
                }
                return _user;
            }
        }
        public ICourseRepository Course
        {
            get
            {
                if (_course == null)
                {
                    _course = new CourseRepository(_repoContext);
                }
                return _course;
            }
        }

        public IAssignmentRepository Assignment
        {
            get
            {
                if (_assignment == null)
                {
                    _assignment = new AssignmentRepository(_repoContext);
                }
                return _assignment;
            }
        }

        public ISubmissionRepository Submission
        {
            get
            {
                if (_submission == null)
                {
                    _submission = new SubmissionRepository(_repoContext);
                }
                return _submission;
            }
        }

        public IGradeRepository Grade
        {
            get
            {
                if (_grade == null)
                {
                    _grade = new GradeRepository(_repoContext);
                }
                return _grade;
            }
        }

        public ICourseEnrollmentRepository CourseEnrollment
        {
            get
            {
                if (_courseEnrollment == null)
                {
                    _courseEnrollment = new CourseEnrollmentRepository(_repoContext);
                }
                return _courseEnrollment;
            }
        }
        public RepositoryWrapper(ClasroomContext repositoryContext)
        {
            _repoContext = repositoryContext;
        }

        public async Task Save()
        {
            await _repoContext.SaveChangesAsync();
        }
    }
}

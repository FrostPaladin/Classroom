using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IRepositoryWrapper
    {
        IUserRepository User { get; }
        ICourseRepository Course { get; }
        IAssignmentRepository Assignment { get; }
        ISubmissionRepository Submission { get; }
        IGradeRepository Grade { get; }
        ICourseEnrollmentRepository CourseEnrollment { get; }
        Task Save();
    }
}

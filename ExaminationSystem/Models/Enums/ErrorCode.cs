namespace ExaminationSystem.Models.Enums
{
    public enum ErrorCode
    {
        NoError = 0,
        // range 100-199 for Course related errors
        InvalidCouseID = 100,
        CourseNotFound = 101,
        // range 200-299 for Instructor related errors
        InstructorNotFound = 201,

    }
}

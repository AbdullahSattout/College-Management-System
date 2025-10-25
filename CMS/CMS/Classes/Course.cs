using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS.Classes
{
    /// <summary>
    ///  åæ ßáÇÓ áÊãËíá ÇáãæÇÏ İí ÇáäÙÇãCourse 
    /// </summary>
    public class Course
    {
        //ÍŞæá ÎÇÕÉ áÊÎÒíã ÈíÇäÇÊ ÇáãÇÏÉ
        private readonly string _courseId;
        private string _courseName;
        private string _description;
        private Teacher _assignedTeacher;
        private readonly List<Student> _enrolledStudents;

        // ÇáÎÕÇÆÕ
        public string CourseId => _courseId;
        public string CourseName 
        { 
            get => _courseName;
            set => _courseName = value ?? throw new ArgumentNullException(nameof(value));
        }
        public string Description 
        { 
            get => _description;
            set => _description = value ?? throw new ArgumentNullException(nameof(value));
        }
        public Teacher AssignedTeacher 
        { 
            get => _assignedTeacher;
            set => _assignedTeacher = value;
        }
        public IReadOnlyList<Student> EnrolledStudents => _enrolledStudents.AsReadOnly();

        // ÎÇÕíÉ ÓÇßäÉ áÚÏ ÇáãæÇÏ
        public static int TotalCourses { get; private set; }

        // ÇáÊÇÈÚ ÇáÈÇä
        public Course(string courseId, string courseName, string description)
        {
            _courseId = courseId ?? throw new ArgumentNullException(nameof(courseId));
            CourseName = courseName;
            Description = description;
            _enrolledStudents = new List<Student>();
            TotalCourses++;
        }

        // ÎÇÕíÉ ÊÓÊÎÏã áÊÚííä ãÏÑÓ ãÚ ÇáãÇÏÉ
        public void AssignTeacher(Teacher teacher)
        {
            if (teacher == null) throw new ArgumentNullException(nameof(teacher));
            _assignedTeacher = teacher;
        }

        // ÎÇÕíÉ áÊÓÌíá ÇáØáÇÈ Úáì ÇáãÇÏÉ
        public bool EnrollStudent(Student student)
        {
            if (student == null) return false;
            if (_enrolledStudents.Contains(student)) return false; // ÊÊÍŞŞ ÇĞÇ ßÇä ãÓÌá ãÓÈŞÇ

            _enrolledStudents.Add(student);
            return true;
        }

        // ØÑíŞÉ áÍĞİ ÇáØÇáÈ ãä ãÇÏÉ
        public bool RemoveStudent(Student student)
        {
            return _enrolledStudents.Remove(student);
        }

        //ØÑíŞÉ ÊÑÌÚ ÚÏÏ ÇáØáÇÈ ÇáãÓÌáíä Úáì ÇáãÇÏÉ
        public int GetEnrollmentCount()
        {
            return _enrolledStudents.Count;
        }

        // ØÑíŞÉ ÊÚíÏ ÊÚÑíİ ÇáÊãËíá ÇáäÕí ááÛÑÖ æÊÙåÑ ãÚáæãÇÊ ÇáãŞÑÑ æÇáãÏÑÓ æÚÏÏ ÇáØáÇÈ
        public override string ToString()
        {
            string teacherInfo = _assignedTeacher != null 
                ? $"Taught by: {_assignedTeacher.GetFullName()}" 
                : "No teacher assigned";
            return $"{CourseId}: {CourseName} - {Description} | {teacherInfo} | Students: {_enrolledStudents.Count}";
        }
    }
}


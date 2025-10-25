using System;
using CMS.AbstractClasses;

namespace CMS.Classes
{
    /// <summary>
    ///  åæ ßáÇÓ íÑË ãä ßáÇÓ ÇáÇÔÎÇÕ Teacher 
    /// íÓÊÍÏã áÊãËíá ÇáãÏÑÓíä ÈÇáäÙÇã
    /// íØÈŞ ãÈÇÏÆ ÇáæÑÇËÉ æ ÊÚÏÏ ÇáÇÔßÇá 
    /// </summary>
    public class Teacher : Staff
    {
        // ÍŞæá ÎÇÕÉ áÊÍÒíä ÈíÇäÇÊ ÇáãÏÑÓ
        private string _specialization;
        private int _courseLoad;
        private Course _assignedCourse;

        // ÎÇÕíÉ ÇáÊÎÕÕ ÇáÇßÇÏíãí ááãÏÑÓ
        public string Specialization 
        { 
            get => _specialization; 
            set => _specialization = value ?? throw new ArgumentNullException(nameof(value)); 
        }

        //ÍæÇÕ ÊÍÏÏ ÇáãÇÏÉ ÇáÊí íÏÑÓåÇ ÇáãÏÑÓ 
        public int CourseLoad 
        { 
            get => _courseLoad; 
            set => _courseLoad = value >= 0 ? value : throw new ArgumentException("Course load cannot be negative"); 
        }
        public Course AssignedCourse 
        { 
            get => _assignedCourse;
            set => _assignedCourse = value;
        }

        // ÎÇÕíÉ ÓÇßäÉ áÚÏ ÇáãÏÑÓíä
        public static int TotalTeachers { get; private set; }

        // ÇáÊÇÈÚ ÇáÈÇä
    public Teacher(string firstName, string lastName, string email, string phone, 
                    DateTime dateOfBirth, string department, string specialization, 
                    int courseLoad = 0) 
        : base(firstName, lastName, email, phone, dateOfBirth, department)
        {
            Specialization = specialization;
            CourseLoad = courseLoad;
            TotalTeachers++;
        }

        public override string GetRole()
        {
            return "Teacher";
        }


        public override string GetFullName()
        {
            return $"Teacher. {base.GetFullName()}";
        }

        public void AssignCourse()
        {
            CourseLoad++;
        }

        public void RemoveCourse()
        {
            if (CourseLoad > 0)
                CourseLoad--;
        }

        // ØÑíŞÉ áÊÚííä ÇáãÏÑÓ áãÇÏÉ ãÚíäÉ
        public void AssignToCourse(Course course)
        {
            if (course == null) throw new ArgumentNullException(nameof(course));
            _assignedCourse = course;
            course.AssignTeacher(this);
        }

        public override string ToString()
        {
            string courseInfo = _assignedCourse != null 
                ? $"Teaching: {_assignedCourse.CourseName}" 
                : "No course assigned";
            return $"{base.ToString()} - {Specialization} - {courseInfo}";
        }
    }
}

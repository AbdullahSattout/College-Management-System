using System;
using System.Collections.Generic;
using CMS.AbstractClasses;

namespace CMS.Classes
{
    /// <summary>
    ///  åæ ßáÇÓ íÑË ãä ßáÇÓ ÇáÇÔÎÇÕ Student 
    /// íÓÊÍÏã áÊãËíá ÇáØáÇÈ ÈÇáäÙÇã
    /// íØÈŞ ãÈÇÏÆ ÇáæÑÇËÉ æ ÊÚÏÏ ÇáÇÔßÇá 
    /// </summary>
    public class Student : Person
    {
        // ÍËæá ÎÇÕÉ áÊÎÒíä ãÚáæãÇÊ ÇáØáÇÈ
        private readonly string _studentId;
        private string _department;
        private int _yearLevel;
        private double _gpa;
        private readonly List<Course> _enrolledCourses;

        //ÎÇÕíÉ ááŞÑÇÁÉ İŞØ áÇ íãßä ÊÛííÑÎ ÈÚÏ ÇáÇäÔÇÁ
        public string StudentId => _studentId; 

        //ÍÇÕíÉ ÊÑÌÚ ÇáãæÇÏ ÇáãÓÌá ÚáíåÇ ÇáØÇáÈ ÈÕíÛÉ ŞÇÈáÉ ááŞÑÇÁÉ İŞØ
        public IReadOnlyList<Course> EnrolledCourses => _enrolledCourses.AsReadOnly();

        //ÎÇÕíÉ ÇáİÑÚ  ÊÊÍŞ ãä ÚÏã ßæä ÇáŞíãÉ İÇÑÛÉ
        public string Department 
        { 
            get => _department; 
            set => _department = value ?? throw new ArgumentNullException(nameof(value)); 
        }

        // ÎÇÕíÉ ÊÍÏíÏ Çí ÓäÉ ÇáØÇáÈ 
        public int YearLevel 
        { 
            get => _yearLevel; 
            set 
            {
                if (value < 1 || value > 4)
                    throw new ArgumentException("Year must be between 1 and 4");
                _yearLevel = value;
            }
        }

        // ÎÇÕíÉ ÍÓÇÈ ãÚÏá ÇáØÇáÈ
        public double GPA 
        { 
            get => _gpa; 
            set 
            {
                if (value < 0.0 || value > 4.0)
                    throw new ArgumentException("GPA must be between 0.0 and 4.0");
                _gpa = value;
            }
        }

        // ÎÇÕíÉ ÓÇßäÉ áÍÓÇÈ ÇáÚÏÏ Çáßáí ááØáÇÈ
        public static int TotalStudents { get; private set; }

        // ÇáÊÇÈÚ ÇáÈÇä
        public Student(string firstName, string lastName, string email, string phone, 
                      DateTime dateOfBirth, string department, int yearLevel, double gpa = 0.0) 
            : base(firstName, lastName, email, phone, dateOfBirth)
        {
            _studentId = $"SVU{DateTime.Now.Year}{TotalStudents + 1:D4}";
            Department = department;
            YearLevel = yearLevel;
            GPA = gpa;
            _enrolledCourses = new List<Course>();
            TotalStudents++;
        }

        public override string GetRole()
        {
            return "Student";
        }

        // ÇÚÇÏÉ ÊÚÑíİ ØÑíŞÉ ÇáÇÓã ÇáßÇãá ÈÇÓÊÎÏÇã ÇáßáÇÓ ÇáÇÓÇÓí
        public override string GetFullName()
        {
            return $"Student {base.GetFullName()}";
        }

        public void PromoteToNextYear()
        {
            if (YearLevel < 4)
                YearLevel++;
        }

        // ØÑíŞÉ ÊÓÊÎÏã áÊÓÌíá ÇáØÇáÈ İí ãÇÏÉ ãÚíäÉ
        public bool EnrollInCourse(Course course)
        {
            if (course == null) return false;
            if (_enrolledCourses.Contains(course)) return false; // ãÓÌá ãÓÈŞÇ

            _enrolledCourses.Add(course);
            course.EnrollStudent(this); // ÇÖÇİÉ ÇáØÇáÈ áŞÇÆãÉ ÇáãÇÏÉ
            return true;
        }


        // ØÑíŞÉ ÊÓÊÎÏã áÍĞİ ÇáØÇáÈ ãä ãŞÑÑ ãÚíä
        public bool DropCourse(Course course)
        {
            if (_enrolledCourses.Remove(course))
            {
                course.RemoveStudent(this);
                return true;
            }
            return false;
        }

        //ØÑíŞÉ ÊÑÌÚ ÚÏÏ ÇáãæÇÏ ÇáãÓÌá ÚáíåÇ ÇáØÇáÈ
        public int GetEnrolledCourseCount()
        {
            return _enrolledCourses.Count;
        }

        public override string ToString()
        {
            return $"{base.ToString()} - {Department} (Year {YearLevel}) - GPA: {GPA:F2} - Courses: {_enrolledCourses.Count}";
        }
    }
}

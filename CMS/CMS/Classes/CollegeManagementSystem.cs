using System;
using System.Collections.Generic;
using System.Linq;
using CMS.AbstractClasses;
using CMS.Events;

namespace CMS.Classes
{
    /// <summary>
    /// ßáÇÓ áÇÏÇÑÉ ÇáÇÔÎÇÕ æ ÇáãæÇÏ İí ÇáäÙÇã ÇáÇßÇÏíãí
    /// </summary>
    public class CollegeManagementSystem
    {
        // ÍŞæá ÎÇÕÉ ÊÎÒä ÌãíÚ ÇáÇÔÎÇÕ æ ÇáãæÇÏ
        private readonly List<Person> _allPersons;
        private readonly List<Course> _allCourses;

        // ÎÇÕíÉ ÊÑÌÚ ŞÇÆãÉ ÇáÇÔÎÇÕ ÈÕÓÛÉ ááŞÑÇÁÉ İŞØ
        public IReadOnlyList<Person> AllPersons => _allPersons.AsReadOnly();
      
        // ÎÇÕíÉ ÊÑÌÚ ŞÇÆãÉ ÇáãæÇÏ ÈÕíÛÉ ááŞÑÇÁÉ İŞØ 
        public IReadOnlyList<Course> AllCourses => _allCourses.AsReadOnly();

        // ÎÇÕíÉ ÓÇßäÉ áÍÓÇÈ ÚÏÏ ãÓÊÎÏãíä ÇáäÙÇã
        public static int TotalSystemUsers { get; private set; }

        // ÇáÃÍÏÇË ÇáÊí ÊØáŞ ÚäÏ ÅÖÇİÉ Ãæ ÍĞİ ÔÎÕ Ãæ ÚäÏ ÊÌÇæÒ ÇáÓÚÉ
        public event EventHandler<PersonEventArgs> PersonAdded;
        public event EventHandler<PersonEventArgs> PersonRemoved;
        public event EventHandler<PersonEventArgs> CapacityWarning;


        //ÇáÊÇÈÚ ÇáÈÇä
        public CollegeManagementSystem()
        {
            _allPersons = new List<Person>();
            _allCourses = new List<Course>();
        }

        // ÏÇáÉ áÇÖÇİÉ ãÓÊÎÏã ááäÙÇã
        public bool AddPerson(Person person)
        {
            if (person == null) return false;

            _allPersons.Add(person);
            TotalSystemUsers++;

            // ÇØáÇŞ ÇáÍÏË
            OnPersonAdded(new PersonEventArgs(person, $"{person.GetRole()} added to system"));

            //ÍÏË íÊã ÇØáÇŞå ÈäÇÁ Úáì ÔÑØ ãÚíä
            if (_allPersons.Count >= 10)
            {
                OnCapacityWarning(new PersonEventArgs(person, 
                    $"Warning: System now has {_allPersons.Count} users!"));
            }

            return true;
        }

        public bool RemovePerson(string personId)
        {
            var person = _allPersons.FirstOrDefault(p => p.Id == personId);
            if (person == null) return false;

            _allPersons.Remove(person);
            TotalSystemUsers--;

            OnPersonRemoved(new PersonEventArgs(person, $"{person.GetRole()} removed from system"));
            return true;
        }

        // ÊØÈíŞ ãÈÏÃ ÇáÊÚÏÏ _ íÚãá ãÚ Çí ãÔÊŞ ãä áßáÇÓ
        public void DisplayAllPersons()
        {
            Console.WriteLine("\n=== All Persons in System ===");
            foreach (var person in _allPersons)
            {
                // ÇÓÊÏÚÇÁ ãÊÚÏÏ ÇáÇÔßÇá
                Console.WriteLine($"- {person.GetFullName()} [{person.GetRole()}]");
            }
        }

        // ÏÇáÉ ÊÓÊÎÏã ááÍÕæá Úáì ÇáÃÔÎÇÕ ÍÓÈ äæÚ ÇáÏæÑ (ØÇáÈ¡ ãÏÑÓ¡ ÇÏãä
        public List<Person> GetPersonsByRole(string role)
        {
            return _allPersons.Where(p => p.GetRole().Equals(role, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        // ØÑŞ ÇØáÇŞ ÇáÇÍÏÇË
        protected virtual void OnPersonAdded(PersonEventArgs e)
        {
            PersonAdded?.Invoke(this, e);
        }

        protected virtual void OnPersonRemoved(PersonEventArgs e)
        {
            PersonRemoved?.Invoke(this, e);
        }

        protected virtual void OnCapacityWarning(PersonEventArgs e)
        {
            CapacityWarning?.Invoke(this, e);
        }

        // ØÑíŞÉ ÊÑÌÚ ÇáÚÏÏ Çáßáí áãÓÊÎÏãíä ÇáäÙÇã
        public int GetTotalCount() => _allPersons.Count;

        // ØÑíŞÉ áÇÖÇİÉ ãÇÏÉ ÌÏíÏÉ ááäÙÇã
        public bool AddCourse(Course course)
        {
            if (course == null) return false;
            _allCourses.Add(course);
            return true;
        }

        // ØÑíŞÉ ááÍÕæá Úáì ÇáãÇÏÉ ãä ÎáÇá ÇáãÚÑİ ÇáÎÇÕ ÈåÇ
        public Course GetCourseById(string courseId)
        {
            return _allCourses.FirstOrDefault(c => c.CourseId.Equals(courseId, StringComparison.OrdinalIgnoreCase));
        }

        // ØÑíŞÉ áÚÑÖ ßá ÇáãæÇÏ ÇáãæÍæÏÉ ÈÇáäÙÇã
        public void DisplayAllCourses()
        {
            Console.WriteLine("\n=== All Courses ===");
            foreach (var course in _allCourses)
            {
                Console.WriteLine($"- {course}");
            }
        }

        public int GetTotalCourseCount() => _allCourses.Count;
    }
}

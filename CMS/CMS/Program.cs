using System;
using System.Collections.Generic;
using System.Linq;
using CMS.AbstractClasses;
using CMS.Classes;
using CMS.Events;
using CMS.Interfaces;
using CMS.StaticClasses;

namespace CMS
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" COLLEGE MANAGEMENT SYSTEM ");
            Console.WriteLine("            (CMS)          \n");


            var cms = new CollegeManagementSystem();
    
            cms.PersonAdded += OnPersonAdded;
            cms.PersonRemoved += OnPersonRemoved;
            cms.CapacityWarning += OnCapacityWarning;

            Console.WriteLine( " 1. ABSTRACTION (Interface + Abstract Class)");
            DemonstrateAbstraction();

            Console.WriteLine("\n 2. INHERITANCE & POLYMORPHISM ");
            DemonstrateInheritanceAndPolymorphism(cms);

            Console.WriteLine("\n 3. ENCAPSULATION ");
            DemonstrateEncapsulation();

            Console.WriteLine("\n 4. DELEGATES & EVENTS (Condition-Based) ");
            DemonstrateDelegatesAndEvents(cms);

            Console.WriteLine("\n 5. STATIC CLASSES & MEMBERS ");
            DemonstrateStaticMembers();

            Console.WriteLine("\n 6. COURSE MANAGEMENT SYSTEM ");
            DemonstrateCourseManagement(cms);

            Console.WriteLine("\n SYSTEM SUMMARY ═══");
            DisplaySummary(cms);

            Console.WriteLine("\n\nPress any key to exit...");
            Console.ReadKey();
        }

        static void DemonstrateAbstraction()
        {
            Console.WriteLine("Using interface (IPerson) and abstract classes (Person, Staff):\n");
            
            // استخدام رفرنس الواجهة - تطبيق مبدأ التجريد
            IPerson person1 = new Student("Abdullah", "Sattout", "abdullah_320864@svuonline.org", "0947662800", 
                                        new DateTime(2004, 11, 06), "TIC", 1, 3.5);
            IPerson person2 = new Teacher("Dr.Ghayth", "Moustapha", "t_gmoustapha@svuonline.org", "0944444444", 
                                      new DateTime(1989, 3, 20), "TIC", 
                                      "Object Oriented Programming", 3);

            Console.WriteLine($" {person1.GetFullName()} - Role: {person1.GetRole()}");
            Console.WriteLine($" {person2.GetFullName()} - Role: {person2.GetRole()}");
        }

        static void DemonstrateInheritanceAndPolymorphism(CollegeManagementSystem cms)
        {
            Console.WriteLine("Multi-level inheritance: Person → Staff → Teacher/System Administrator");
            Console.WriteLine("Creating 3 concrete classes (Student + 2 Staff types):\n");

            // انشاء طالب 1
            var student = new Student("AbdelHady", "Sfo Ammar", "abdel_hady_33090@svuonline.org", "0968358687", 
                                    new DateTime(2003, 7, 12), "TIC", 2, 3.8);
            
         // انشاء 2 موظف - مدرس و ادمن 
        var teacher = new Teacher("Dr. Ahmad", "Saeed", "t_asaeed@svuonline.org", "0945154845", 
                                    new DateTime(1975, 4, 25), "TIC", "Event driven programming", 3);
        
        var admin = new Administrator("Lama", "Mohammad", "lamaM@svuonline.org", "0945126845", 
                                    new DateTime(1982, 6, 30), "IT Operations", "Education Platform Manager", "Student Portal & LMS");

            // تطبيق التعدد الشكلي
            cms.AddPerson(student);
            cms.AddPerson(teacher);
            cms.AddPerson(admin);

            Console.WriteLine("\n Method Overriding demonstrated:");
            Console.WriteLine($"  Student.GetRole(): {student.GetRole()}");
            Console.WriteLine($"  Teacher.GetRole(): {teacher.GetRole()}");
            Console.WriteLine($"  Administrator.GetRole(): {admin.GetRole()}");

            // عرض سلوك التعدد الشكلي
            cms.DisplayAllPersons();
        }

        static void DemonstrateEncapsulation()
        {
            Console.WriteLine("Private fields with controlled access via properties:\n");

            var student = new Student("Joudy", "AbuRasheed", "joudy_223361@svuonline.org", "0968210576", 
                                    new DateTime(2002, 2, 18), "TIC", 2, 3.5);

            // تطبيق على عدم القدرة على تعديل المعرفات بعد انشائها
            Console.WriteLine($"✓ Immutable Student ID: {student.StudentId}");
            Console.WriteLine($"✓ Read-only Created Date: {student.CreatedDate:yyyy-MM-dd}");
            Console.WriteLine($"✓ Read-only Date of Birth: {student.DateOfBirth:yyyy-MM-dd}");

            // توضيح كيفية تقييد الوصول للخصائص و الطرق باستخدام محددات الوصول
            try
            {
                student.UpdateContactInfo("joudy_New@svuonline.org", "0947654879");
                Console.WriteLine($" Contact updated successfully via method with validation");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error: {ex.Message}");
            }



            try
            {
                student.GPA = 3.5;
                Console.WriteLine($" GPA updated to: {student.GPA:F2} (validated 0.0-4.0)");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error: {ex.Message}");
            }
        }

        static void DemonstrateDelegatesAndEvents(CollegeManagementSystem cms)
        {
            Console.WriteLine("Events trigger based on conditions (e.g., capacity >= 10):\n");

            // اضاقة المزبد من الاشخاص لتشغيل حدث بناء على شرط معين
            Console.WriteLine("Adding 6 more students to reach capacity threshold...\n");
            for (int i = 0; i < 6; i++)
            {
                var student = new Student($"Student{i}", $"Test{i}", $"test{i}@college.edu", 
                                        $"555-{1000 + i}", new DateTime(2000, 1, 1), "General", 1, 2.5);
                cms.AddPerson(student);
            }

            Console.WriteLine("\nRemoving one person to trigger PersonRemoved event:");
            if (cms.AllPersons.Count > 0)
            {
                cms.RemovePerson(cms.AllPersons[0].Id);
            }
        }

        static void DemonstrateStaticMembers()
        {
            Console.WriteLine("Static class (Validator) with static methods and properties:\n");

            // Validatorطرائق ساكنة من كلاس 
            // للتحقق من صحة البيانات
            Console.WriteLine("Static Validation Methods:");
            Console.WriteLine($"   Validator.IsValidEmail(\"test@college.edu\"): {Validator.IsValidEmail("test@college.edu")}");
            Console.WriteLine($"   Validator.IsValidEmail(\"invalid-email\"): {Validator.IsValidEmail("invalid-email")}");
            Console.WriteLine($"   Validator.IsValidGPA(3.5): {Validator.IsValidGPA(3.5)}");
            Console.WriteLine($"   Validator.IsValidGPA(5.0): {Validator.IsValidGPA(5.0)}");

            // خصائص ساكنة لاحصاء العدد الكلي للاغراض
            Console.WriteLine("\nStatic Properties (Totals across all instances):");
            Console.WriteLine($"  Total Persons Created: {Person.TotalPersons}");
            Console.WriteLine($"  Total Staff Created: {Staff.TotalStaff}");
            Console.WriteLine($"  Total Students: {Student.TotalStudents}");
            Console.WriteLine($"  Total Teachers: {Teacher.TotalTeachers}");
            Console.WriteLine($"  Total Administrators: {Administrator.TotalAdministrators}");
            Console.WriteLine($"  Total Courses: {Course.TotalCourses}");
            Console.WriteLine($"  Total System Users: {CollegeManagementSystem.TotalSystemUsers}");
            Console.WriteLine($"  {Validator.GetValidationStatistics()}");
        }

        static void DemonstrateCourseManagement(CollegeManagementSystem cms)
        {
            Console.WriteLine("Creating college courses and assigning teachers and students:\n");

            // انشاء ثلاث مواد
            var courseOOP = new Course("IPG203", "Object Oriented Programming", "Teaches basics of OOP");
            var courseEDP = new Course("IPG201", "Event Driven Programming", "Teaches Windows form Application development");
            var courseWeb = new Course("IWB201", "Web Development", "Teaches basics of web development");

            // اضافة المواد للنظام
            cms.AddCourse(courseOOP);
            cms.AddCourse(courseEDP);
            cms.AddCourse(courseWeb);

            Console.WriteLine("  Created 3 courses:");
            Console.WriteLine($"  - {courseOOP.CourseId}: {courseOOP.CourseName}");
            Console.WriteLine($"  - {courseEDP.CourseId}: {courseEDP.CourseName}");
            Console.WriteLine($"  - {courseWeb.CourseId}: {courseWeb.CourseName}");

        // انشاء ثلاث مدرسين و تعيين مواد خاصة بهم
        Console.WriteLine("\n✓ Creating 3 teachers and assigning to courses:");
        var teacher1 = new Teacher("Dr. Mona", "Jihad", "t_mjihad@svuonline.org", "0984752654",
                                  new DateTime(1978, 5, 10), "BAIT", "Object Oriented Programming", 1);
        var teacher2 = new Teacher("Dr. Marwa", "Kamal", "t_mkamal@svuonline.org", "0994625143",
                                  new DateTime(1982, 8, 22), "BAIT", "Event Driven Systems", 1);
        var teacher3 = new Teacher("Dr. Mohammed", "Saeed", "t_msaeed@svuonline.org", "0988452156",
                                  new DateTime(1985, 11, 15), "TIC", "Web development", 1);

            // تعيين المدرسين للمواد
            teacher1.AssignToCourse(courseOOP);
            teacher2.AssignToCourse(courseEDP);
            teacher3.AssignToCourse(courseWeb);

            cms.AddPerson(teacher1);
            cms.AddPerson(teacher2);
            cms.AddPerson(teacher3);

            Console.WriteLine($"  - {teacher1.GetFullName()} → {courseOOP.CourseName}");
            Console.WriteLine($"  - {teacher2.GetFullName()} → {courseEDP.CourseName}");
            Console.WriteLine($"  - {teacher3.GetFullName()} → {courseWeb.CourseName}");

            // انشاء الطلاب و تسجيلهم على المواد عشوائيا
            Console.WriteLine("\n Creating students and randomly enrolling them in courses:");
            var students = new List<Student>
            {
                new Student("Haya", "Zamzam", "Hzamzam@svuonline.org", "0945785485", 
                           new DateTime(2003, 1, 5), "BAIT", 2, 3.6),
                new Student("Sara", "Zamzam", "Sazmzm@svuonline.org", "0955648745", 
                           new DateTime(2002, 3, 18), "BAIT", 2, 3.7),
                new Student("Abdulrahman", "Hallaq", "mhallaq@svuonline.org", "0944652654", 
                           new DateTime(2003, 6, 25), "TIC", 1, 3.4),
                new Student("Maher", "Mahmoud", "mmhmoud@svuonline.org", "0944551234", 
                           new DateTime(2002, 9, 12), "TIC", 3, 3.9),
                new Student("Sawsan", "Nasaan", "snasan@svuonline.org", "0988745621", 
                           new DateTime(2003, 2, 28), "TIC", 1, 3.3)
            };

            var random = new Random();
            var courses = new List<Course> { courseOOP, courseEDP, courseWeb };

            foreach (var student in students)
            {
                cms.AddPerson(student);
                
                // تحدبد بشكل عشوائي غدد المواد
                int numCourses = random.Next(1, 4);
                
                // تحديد المواد بشكل عشوائي بدزن تكرار
                var selectedCourses = courses.OrderBy(x => random.Next()).Take(numCourses).ToList();
                
                Console.Write($"  - {student.GetFullName()}: ");
                foreach (var course in selectedCourses)
                {
                    student.EnrollInCourse(course);
                    Console.Write($"{course.CourseId} ");
                }
                Console.WriteLine($"({selectedCourses.Count} course{(selectedCourses.Count > 1 ? "s" : "")})");
            }

            // عرض تفاصيل المواد
            Console.WriteLine("\n Course enrollment summary:");
            cms.DisplayAllCourses();
        }

        static void DisplaySummary(CollegeManagementSystem cms)
        {
            Console.WriteLine($"Total Persons in System: {cms.GetTotalCount()}");
            Console.WriteLine($"Students: {cms.GetPersonsByRole("Student").Count}");
            Console.WriteLine($"Teachers: {cms.GetPersonsByRole("Teacher").Count}");
            Console.WriteLine($"System Administrators: {cms.GetPersonsByRole("System Administrator").Count}");
            Console.WriteLine($"Total Courses: {cms.GetTotalCourseCount()}");
        }

        // طرق معالجة الاحداث - تظهر استخدام المفوضات
        static void OnPersonAdded(object sender, PersonEventArgs e)
        {
            Console.WriteLine($"   EVENT: {e.Person.GetRole()} added - {e.Message}");
        }

        static void OnPersonRemoved(object sender, PersonEventArgs e)
        {
            Console.WriteLine($"   EVENT: {e.Person.GetRole()} removed - {e.Message}");
        }

        static void OnCapacityWarning(object sender, PersonEventArgs e)
        {
            Console.WriteLine($"\n    CONDITION BASED EVENT TRIGGERED!");
            Console.WriteLine($"   {e.Message}\n");
        }
    }
}

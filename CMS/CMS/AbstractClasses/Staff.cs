using System;

namespace CMS.AbstractClasses
{
    /// <summary>
    ///كلاس مجرد اساسي لجميع كلاسات الموظفين 
    ///يطبق مبادئ الوراثة المتعددة
    /// </summary>
    public abstract class Staff : Person
    {
    //حقول خاصة لتخزين بيانات الموظف
    private readonly string _employeeId;
    private string _department;

        // خاصية للقراءة فقط : معرف الموظف
        public string EmployeeId => _employeeId;

    // خاصية قسم الموظف  
    public string Department 
    { 
        get => _department; 
        protected set => _department = value ?? throw new ArgumentNullException(nameof(value)); 
    }

        // حاصية ساكنة لحساب العدد الكل للموظفين
        public static int TotalStaff { get; private set; }

    // التابع البان
    protected Staff(string firstName, string lastName, string email, string phone, 
                   DateTime dateOfBirth, string department) 
        : base(firstName, lastName, email, phone, dateOfBirth)
    {
        _employeeId = $"EMP{DateTime.Now.Year}{TotalStaff + 1:D4}";
        Department = department;
        TotalStaff++;
    }



    public void ChangeDepartment(string newDepartment)
        {
            Department = newDepartment;
        }

        public int GetYearsOfService()
        {
            return DateTime.Now.Year - CreatedDate.Year;
        }

    public override string ToString()
    {
        return $"{base.ToString()} - {Department}";
    }
    }
}


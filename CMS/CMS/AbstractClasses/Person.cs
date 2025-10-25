using System;
using CMS.Interfaces;
using CMS.StaticClasses;

namespace CMS.AbstractClasses
{
    /// <summary>
    /// كلاس الاشحاص المجردالذي يمثل اساس لجميع انواع الاشخاص بالنظام
    /// يحقق مبادئ التجريد و الوراثة
    /// "IPerson" ويطبق واجهة
    /// </summary>
    public abstract class Person : IPerson
    {
        
        private readonly string _id;
        private string _firstName;
        private string _lastName;
        private string _email;
        private string _phone;
        private readonly DateTime _dateOfBirth;
        private readonly DateTime _createdDate;

       
        // الخواص

        public string Id => _id; // خاصية للقراءة فقط ترجع معرف الغرض و لايمكن تغييره بعد الانشاء
        public string FirstName //خاصية الاسم الاول يمكن تعديلها داخليا فقط و لا يمكن ان تكون بلا قيمة
        { 
            get => _firstName; 
            protected set => _firstName = value ?? throw new ArgumentNullException(nameof(value)); 
        }
        public string LastName  // خاصية الكنية  نفس الاسم الاول
        { 
            get => _lastName; 
            protected set => _lastName = value ?? throw new ArgumentNullException(nameof(value)); 
        }
        public string Email  // خاصية البريد الالكتروني يمكن تعديلها و تتحق من عدم تركها بلا قيمة
        { 
            get => _email; 
            private set => _email = value ?? throw new ArgumentNullException(nameof(value)); 
        }
        public string Phone   // خاصية رقم الهاتف نفس البريد الالكتروني
        { 
            get => _phone; 
            private set => _phone = value ?? throw new ArgumentNullException(nameof(value)); 
        }
        public DateTime DateOfBirth => _dateOfBirth; // خاصية للقراءة فقط ترجع تاريخ الميلاد ولا يمكن تعديله 
        public DateTime CreatedDate => _createdDate; // خاصية للقراءة فقط ترجع تاريخ انشاء الغرض 

        //خاصية ساكنة لحساب عدد الاغراض من نوع الاشخاص
        public static int TotalPersons { get; private set; }

        // التابع البان
        protected Person(string firstName, string lastName, string email, string phone, DateTime dateOfBirth)
        {
            _id = Guid.NewGuid().ToString();
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Phone = phone;
            _dateOfBirth = dateOfBirth;
            _createdDate = DateTime.Now;
            TotalPersons++;
        }

        // طريقة تجبر الكلاس المشتف تحديد نوع الدور  
        public abstract string GetRole();

        //طريقة افتراضية ترجع الاسم الكامل و يمكن اعادة تعريفها بالكلاسات المشتقة
        public virtual string GetFullName()
        {
            return $"{FirstName} {LastName}";
        }

        // خاصية افتراضسة ترجع مغلومات التواصل و يمكن تعديلها حسب نوع الغرض
        public virtual string GetContactInfo()
        {
            return $"Email: {Email}, Phone: {Phone}";
        }


        // خاصية افتراضية لتحديث معلومات التواصل
        public virtual void UpdateContactInfo(string email, string phone)
        {
            if (Validator.IsValidEmail(email) && Validator.IsValidPhone(phone))
            {
                Email = email;
                Phone = phone;
            }
            else
            {
                throw new ArgumentException("Invalid email or phone format");
            }
        }

        public override string ToString()
        {
            return $"{GetRole()}: {GetFullName()} (ID: {Id})";
        }
    }
}

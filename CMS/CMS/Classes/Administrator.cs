using System;
using CMS.AbstractClasses;

namespace CMS.Classes
{
    /// <summary>
    ///  åæ ßáÇÓ íÑË ãä ßáÇÓ ÇáãæÙİíäAdministrator
    /// íãËá ÇáãÓÄæáíä Úáì ÇäÙãÉ ÇáÌÇãÚÉ
    /// íØÈŞ ãÈÇÏÆ ÇáæÑÇËÉ æ ÊÚÏÏ ÇáÇÔßÇá 
    /// </summary>
    public class Administrator : Staff
    {
        //ÍŞæá ÎÇÕÉ áÊÎÒíä ÈíÇäÇÊ ÇáÇÏãä
        private string _position;
        private string _systemResponsibility;

        //ÍÇÕíÉ ÊÍÏÏ Úãá ÇáÇÏãä æ íÊã ÇáÊÍŞŞ ãä ÚÏã ÊÑß ÇáŞíãÉ İÇÑÛÉ
        public string Position 
        { 
            get => _position; 
            set => _position = value ?? throw new ArgumentNullException(nameof(value)); 
        }

        //ÎÇÕíÉ ÊÍÏÏ ãÓÄæáíÉ ÇáÇÏãä ÈÇáäÙÇã
        public string SystemResponsibility 
        { 
            get => _systemResponsibility; 
            set => _systemResponsibility = value ?? throw new ArgumentNullException(nameof(value)); 
        }

        // ÎÇÕíÉ ÓÇßäÉ áÍÓÇÈ ÚÏÏ ÇáÇÏãäÒ 
        public static int TotalAdministrators { get; private set; }

    public Administrator(string firstName, string lastName, string email, string phone, 
                       DateTime dateOfBirth, string department, string position, 
                       string systemResponsibility = "General Systems") 
        : base(firstName, lastName, email, phone, dateOfBirth, department)
        {
            Position = position;
            SystemResponsibility = systemResponsibility;
            TotalAdministrators++;
        }

        // ÇÚÇÏÉ ÊÚÑíİ ÇáØÑíŞÉ ÇáãÌÑÏÉ áÊÍÏíÏ áÈÏæÑ ÇáÎÇÕ ÈÇáÇÏãä
        public override string GetRole()
        {
            return "System Administrator";
        }


        public override string GetFullName()
        {
            return $"SysAdmin {base.GetFullName()}";
        }

        public void UpdatePosition(string newPosition)
        {
            Position = newPosition;
        }

        public override string ToString()
        {
            return $"{base.ToString()} - {Position} - System: {SystemResponsibility}";
        }
    }
}

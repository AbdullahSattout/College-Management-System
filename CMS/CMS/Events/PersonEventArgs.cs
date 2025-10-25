using System;
using CMS.AbstractClasses;

namespace CMS.Events
{
    /// <summary>
    /// ßáÇÓ ááÇÍÏÇË ÇáãÊÚáŞÉ ÈÇáÇÔÎÇÕ
    /// </summary>
    public class PersonEventArgs 
    {
        // ÎÇÕíÉ ÊÑÌÚ ÇáßÇÆä ÇáãÑÊÈØ ÈÇáÍÏË
        public Person Person { get; }

        // ÎÇÕíÉ ÊÑÌÚ ÇáÑÓÇáÉ ÇáãÑÊÈØÉ ÈÇáÍÏË
        public string Message { get; }

        // ÎÇÕíÉ ÊÑÌÚ ÊæŞíÊ ÍÏæË ÇáÍÏË
        public DateTime Timestamp { get; }


        //ÇáÊÇÈÚ ÇáÈÇä
        public PersonEventArgs(Person person, string message)
        {
            Person = person ?? throw new ArgumentNullException(nameof(person));
            Message = message ?? throw new ArgumentNullException(nameof(message));
            Timestamp = DateTime.Now;
        }
    }
}

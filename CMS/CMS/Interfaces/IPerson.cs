using System;

namespace CMS.Interfaces
{
    /// <summary>
    /// æÇÌåÉ ÇáÇÔÎÇÕ ÊÓÊÎÏã áÊÚÑíİ ÇáÚãáíÇÊ ÇáãÌÑÏÉ ÇáÊí íÌÈ Ãä ÊäİĞåÇ ÌãíÚ ÃäæÇÚ ÇáÃÔÎÇÕ.
    /// ÊÙåÑ ãÈÏÃ ÇáÊÌÑíÏ İí ÇáÈÑãÌÉ ÛÑÖíÉ ÇáÊæÌå¡ æÊõÓÊÎÏã áÊæÍíÏ ÇáÓáæß Èíä ßáÇÓÇÊ ÇáØáÇÈ æ ÇáãÏÑÓíä æ ÇáÇÏãäÒ
    /// </summary>
    public interface IPerson
    {     
        string GetFullName();
        string GetContactInfo();
        void UpdateContactInfo(string email, string phone);
        string GetRole();
    }
}

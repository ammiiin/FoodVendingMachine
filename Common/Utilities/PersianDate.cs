using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace System
{
    public static class PersianDate
    {
        public static string ToPersianDate(this DateTime englishDate)
        {
            System.Globalization.PersianCalendar calendar = new System.Globalization.PersianCalendar();
            
             return $"{calendar.GetYear(englishDate)}/{calendar.GetMonth(englishDate).ToString().PadLeft(2, '0')}/{calendar.GetDayOfMonth(englishDate):00}";
        }
        public static string ToPersianDate(this DateTime? date) => (date.HasValue) ? ToPersianDate(date.Value) : string.Empty;
    }
}

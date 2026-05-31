using System;

namespace TestDataGenerator
{
    /// <summary>
    /// Генератор дат.
    /// </summary>
    public class DateGenerator : IDataGenerator
    {
        public string Generate()
        {
            return DateTime.Now.ToShortDateString();
        }
    }
}
namespace TestDataGenerator
{
    /// <summary>
    /// Генератор телефонов.
    /// </summary>
    public class PhoneGenerator : IDataGenerator
    {
        public string Generate()
        {
            return "+7-900-123-45-67";
        }
    }
}
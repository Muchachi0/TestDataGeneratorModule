namespace TestDataGenerator
{
    /// <summary>
    /// Генератор адресов.
    /// </summary>
    public class AddressGenerator : IDataGenerator
    {
        public string Generate()
        {
            return "г. Москва, ул. Ленина, д. 10";
        }
    }
}
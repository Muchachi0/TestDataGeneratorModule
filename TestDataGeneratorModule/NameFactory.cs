namespace TestDataGenerator
{
    /// <summary>
    /// Фабрика генератора имен.
    /// </summary>
    public class NameFactory : GeneratorFactory
    {
        public override IDataGenerator CreateGenerator()
        {
            return new NameGenerator();
        }
    }
}
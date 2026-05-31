namespace TestDataGenerator
{
    /// <summary>
    /// Абстрактная фабрика генераторов.
    /// </summary>
    public abstract class GeneratorFactory
    {
        public abstract IDataGenerator CreateGenerator();
    }
}
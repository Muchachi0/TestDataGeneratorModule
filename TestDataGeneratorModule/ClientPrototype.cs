using System;

namespace TestDataGenerator
{
    /// <summary>
    /// Класс клиента с поддержкой клонирования.
    /// </summary>
    public class ClientPrototype : ICloneable
    {
        public string Name { get; set; }

        public string Phone { get; set; }

        public object Clone()
        {
            return MemberwiseClone();
        }
    }
}
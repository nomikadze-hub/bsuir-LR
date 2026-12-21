namespace Liubarski.Domain.Entities
{
    /// Должностная обязанность (категория сотрудников)
    public class Duty
    {
        public int Id { get; set; }

        /// Название обязанности/должности
        public string Name { get; set; } = string.Empty;

        /// Название на английском в kebab-case для маршрута (например, manager, driver)
        public string NormalizedName { get; set; } = string.Empty;

        /// Важность обязанности по 10-балльной шкале (1..10)
        public int Importance { get; set; }
    }
}
namespace Liubarski.Domain.Entities
{
    /// Сотрудник
    public class Employee
    {
        public int Id { get; set; }

        /// ФИО / короткое имя сотрудника
        public string Name { get; set; } = string.Empty;

        /// Дополнительное описание (должность, стаж и т.п.)
        public string Description { get; set; } = string.Empty;

        /// Оклад / числовой параметр для математической обработки
        public int Salary { get; set; }

        /// Путь к файлу изображения сотрудника
        public string? Image { get; set; }

        // Навигационные свойства
        /// Должностная обязанность (категория)
        public int DutyId { get; set; }
        public Duty? Duty { get; set; }
    }
}
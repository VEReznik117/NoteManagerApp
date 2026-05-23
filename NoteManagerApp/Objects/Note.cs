using NoteManagerApp.Enums;

namespace NoteManagerApp.Objects
{
    /// <summary>
    /// Класс для описания заметки
    /// </summary>
    public class Note
    {
        /// <summary>
        /// ID Заметки
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Название заметки
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Дата и время 
        /// </summary>
        public required DateTime Time { get; set; }

        /// <summary>
        /// Приоритет выполнения заметки
        /// </summary>
        public required Priorities Priority { get; set; }

        /// <summary>
        /// Статус заметки
        /// </summary>
        public required Status Status { get; set; } = Status.NotCompleted;
    }
}

namespace NoteManagerApp.Classes
{
    /// <summary>
    /// Класс для работы с частыми ошибками в программе.
    /// </summary>
    public class ErrorHandler
    {
        /// <summary>
        /// Метод для вывода сообщения с информацией пользователю.
        /// </summary>
        /// <param name="message">Информация для пользователя.</param>
        public static void ShowInformation(string message)
        {
            MessageBox.Show(message, "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Метод для вывода уведомления пользователю.
        /// </summary>
        /// <param name="message">Текст уведомления.</param>
        public static void ShowAlert(string message)
        {
            MessageBox.Show(message, "Уведомление", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        /// <summary>
        /// Метод для вывода сообщения об ошибке пользователю.
        /// </summary>
        /// <param name="message">Текст ошибки.</param>
        /// <param name="messageTryAgain">Указание, необходимо ли добавить сообщение, чтобы пользовать попробовал ещё раз.</param>
        public static void ShowError(string message, bool messageTryAgain = false)
        {
            if (messageTryAgain)
                MessageBox.Show(message + $"\n\nПожалуйста, попробуйте ещё раз!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
                MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>
        /// Метод для вывода предупреждения пользователю.
        /// </summary>
        /// <param name="message">Текст предупреждения.</param>
        /// <param name="messageTryAgain">Указание, необходимо ли добавить сообщение, чтобы пользовать попробовал ещё раз.</param>
        public static void ShowWarning(string message, bool messageTryAgain = false)
        {
            if (messageTryAgain)
                MessageBox.Show(message + $"\n\nПожалуйста, попробуйте ещё раз!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
                MessageBox.Show(message, "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>
        /// Метод для вывода сообщения для подтверждения какого-либо действия пользователем.
        /// </summary>
        /// <param name="message">Текст для подтверждения.</param>
        public static DialogResult ShowConfirmation(string message)
        {
            var answer = MessageBox.Show(message, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            return answer;
        }
    }
}

namespace Liubarski.Domain.Models
{
    /// Формат данных, получаемых от сервисов
    public class ResponseData<T>
    {
        public ResponseData()
        {
        }

        /// Запрашиваемые данные
        public T? Data { get; set; }

        /// Признак успешного завершения запроса
        public bool Success { get; set; } = true;

        /// Сообщение в случае неуспешного завершения
        public string? ErrorMessage { get; set; } = string.Empty;

        /// Успешный ответ
        public static ResponseData<T> OK(T? data)
        {
            return new ResponseData<T> { Data = data };
        }

        /// Ошибка
        public static ResponseData<T> Error(string message)
        {
            return new ResponseData<T>
            {
                ErrorMessage = message,
                Success = false,
                Data = (T?)Activator.CreateInstance(typeof(T))
            };
        }
    }
}
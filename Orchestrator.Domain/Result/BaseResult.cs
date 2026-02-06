namespace Orchestrator.Domain.Result;

/// <summary>
/// Базовый результат работы сервиса без данных.
/// </summary>
public class BaseResult
{
    /// <summary>
    /// Успешность выполнения (true, если ErrorMassage пустое или null).
    /// </summary>
    public bool IsSuccess => string.IsNullOrEmpty(ErrorMassage);

    /// <summary>
    /// Сообщение об ошибке.
    /// </summary>
    public string? ErrorMassage { get; set; }

    /// <summary>
    /// Дополнительный текст ошибки (например, стек трейсы).
    /// </summary>
    public string? ErrorText { get; set; }

    /// <summary>
    /// Код ошибки.
    /// </summary>
    public int ErrorCode { get; set; }

    #region Фабричные методы

    /// <summary>
    /// Создает объект BaseResult с ошибкой.
    /// </summary>
    /// <param name="message">Сообщение об ошибке.</param>
    /// <param name="code">Код ошибки.</param>
    /// <param name="errorText">Дополнительный текст ошибки.</param>
    /// <returns>Экземпляр BaseResult с заполненной информацией об ошибке.</returns>
    public static BaseResult Failure(string message, int code = 0, string? errorText = null)
    {
        return new BaseResult
        {
            ErrorMassage = message,
            ErrorCode = code,
            ErrorText = errorText
        };
    }

    /// <summary>
    /// Создает успешный объект BaseResult без данных.
    /// </summary>
    /// <returns>Экземпляр BaseResult без ошибок.</returns>
    public static BaseResult Success()
    {
        return new BaseResult();
    }

    #endregion
}

/// <summary>
/// Результат работы сервиса с данными.
/// </summary>
/// <typeparam name="T">Тип данных.</typeparam>
public class BaseResult<T> : BaseResult
{
    /// <summary>
    /// Данные результата.
    /// </summary>
    public T? Data { get; set; }

    #region Фабричные методы

    /// <summary>
    /// Создает объект BaseResult с ошибкой и типом данных T.
    /// </summary>
    /// <param name="message">Сообщение об ошибке.</param>
    /// <param name="code">Код ошибки.</param>
    /// <param name="errorText">Дополнительный текст ошибки.</param>
    /// <returns>Экземпляр BaseResult&lt;T&gt; с ошибкой.</returns>
    public static BaseResult<T> Failure(string message, int code = 0, string? errorText = null)
    {
        return new BaseResult<T>
        {
            ErrorMassage = message,
            ErrorCode = code,
            ErrorText = errorText
        };
    }

    /// <summary>
    /// Создает успешный объект BaseResult с данными.
    /// </summary>
    /// <param name="data">Данные.</param>
    /// <returns>Экземпляр BaseResult&lt;T&gt; с данными.</returns>
    public static BaseResult<T> Success(T data)
    {
        return new BaseResult<T> { Data = data };
    }

    #endregion
}

/// <summary>
/// Результат работы сервиса с коллекцией данных.
/// </summary>
/// <typeparam name="T">Тип элементов коллекции.</typeparam>
public class CollectionResult<T> : BaseResult<IEnumerable<T>>
{
    #region Фабричные методы

    /// <summary>
    /// Создает объект CollectionResult с ошибкой.
    /// </summary>
    /// <param name="message">Сообщение об ошибке.</param>
    /// <param name="code">Код ошибки.</param>
    /// <param name="errorText">Дополнительный текст ошибки.</param>
    /// <returns>Экземпляр CollectionResult&lt;T&gt; с ошибкой.</returns>
    public static CollectionResult<T> Failure(string message, int code = 0, string? errorText = null)
    {
        return new CollectionResult<T>
        {
            ErrorMassage = message,
            ErrorCode = code,
            ErrorText = errorText
        };
    }

    /// <summary>
    /// Создает успешный объект CollectionResult с данными.
    /// </summary>
    /// <param name="data">Коллекция данных.</param>
    /// <returns>Экземпляр CollectionResult&lt;T&gt; с данными.</returns>
    public static CollectionResult<T> Success(IEnumerable<T> data)
    {
        return new CollectionResult<T> { Data = data };
    }

    #endregion
}




using Parse.Infrastructure;
using UnityEngine;

public class RussianTextErrorParseServer : MonoBehaviour
{
    public static string GetRussianError(ParseFailureException exception)
    {
        ParseFailureException.ErrorCode errorCode = exception.Code;

        return errorCode switch
        {
            // --- СИСТЕМНЫЕ И СЕТЕВЫЕ ОШИБКИ (-1, 1, 100, 107, 109, 124) ---
            ParseFailureException.ErrorCode.OtherCause => "Неизвестная ошибка, не связанная с Parse.",
            ParseFailureException.ErrorCode.InternalServerError => "Внутренняя ошибка сервера. Проблема на стороне Parse.",
            ParseFailureException.ErrorCode.ConnectionFailed => "Не удалось подключиться к серверу. Проверьте интернет-соединение.",
            ParseFailureException.ErrorCode.InvalidJSON => "Сервер получил некорректный формат JSON или произошел сбой сети.",
            ParseFailureException.ErrorCode.NotInitialized => "Библиотека Parse не была инициализирована через Parse.Initialize().",
            ParseFailureException.ErrorCode.Timeout => "Время ожидания запроса на сервере истекло (запрос слишком ресурсоемкий).",

            // --- ОШИБКИ БАЗЫ ДАННЫХ И СХЕМЫ (101-106, 111, 116, 121, 137) ---
            ParseFailureException.ErrorCode.ObjectNotFound => "Запрашиваемый объект не найден в базе данных.",
            ParseFailureException.ErrorCode.InvalidQuery => "Попытка выполнить запрос с неподдерживаемым типом данных.",
            ParseFailureException.ErrorCode.InvalidClassName => "Неверное имя класса (таблицы). Имена регистрозависимы и должны начинаться с буквы.",
            ParseFailureException.ErrorCode.MissingObjectId => "В запросе не указан ID объекта.",
            ParseFailureException.ErrorCode.InvalidKeyName => "Недопустимое имя поля (ключа).",
            ParseFailureException.ErrorCode.InvalidPointer => "Ошибка структуры данных: неверно сформирован указатель (Pointer).",
            ParseFailureException.ErrorCode.IncorrectType => "Попытка записать в поле данные несоответствующего типа.",
            ParseFailureException.ErrorCode.ObjectTooLarge => "Объект слишком большой для сохранения.",
            ParseFailureException.ErrorCode.InvalidNestedKey => "Использован недопустимый ключ внутри вложенного объекта JSON.",
            ParseFailureException.ErrorCode.DuplicateValue => "Это значение уже занято (нарушение уникальности поля).",

            // --- ДОСТУП И ОГРАНИЧЕНИЯ (108, 119, 120, 123, 139, 140, 155) ---
            ParseFailureException.ErrorCode.CommandUnavailable => "Этот функционал доступен только внутри компании для тестирования.",
            ParseFailureException.ErrorCode.OperationForbidden => "Это действие запрещено для клиентов (проверьте настройки доступа CLP/ACL).",
            ParseFailureException.ErrorCode.CacheMiss => "Результат не найден в локальном кэше.",
            ParseFailureException.ErrorCode.InvalidACL => "Указан некорректный список прав доступа (ACL).",
            ParseFailureException.ErrorCode.InvalidRoleName => "Недопустимое имя роли пользователя.",
            ParseFailureException.ErrorCode.ExceededQuota => "Превышена квота приложения. Требуется обновление тарифного плана.",
            ParseFailureException.ErrorCode.RequestLimitExceeded => "Приложение превысило лимит частоты запросов.",

            // --- ФАЙЛЫ, ПУШИ И ОБЛАЧНЫЙ КОД (112, 115, 122, 141, 142, 153, 160) ---
            ParseFailureException.ErrorCode.InvalidChannelName => "Неверное имя канала для пуш-уведомлений.",
            ParseFailureException.ErrorCode.PushMisconfigured => "Ошибка отправки Push-уведомлений: неверная конфигурация на сервере.",
            ParseFailureException.ErrorCode.InvalidFileName => "Недопустимое имя файла. Разрешены только символы a-zA-Z0-9_. длиной от 1 до 128.",
            ParseFailureException.ErrorCode.ScriptFailed => "Ошибка выполнения скрипта Cloud Code на сервере.",
            ParseFailureException.ErrorCode.ValidationFailed => "Ошибка валидации в Cloud Code (запрос отклонен сервером).",
            ParseFailureException.ErrorCode.FileDeleteFailed => "Не удалось удалить файл с сервера.",
            ParseFailureException.ErrorCode.InvalidEventName => "Указано некорректное имя события.",

            // --- АУТЕНТИФИКАЦИЯ И ПОЛЬЗОВАТЕЛИ (125, 200-209) ---
            ParseFailureException.ErrorCode.InvalidEmailAddress => "Указан неправильный адрес почты.",
            ParseFailureException.ErrorCode.UsernameMissing => "Имя пользователя не указано или пустое.",
            ParseFailureException.ErrorCode.PasswordMissing => "Пароль не указан или пустой.",
            ParseFailureException.ErrorCode.UsernameTaken => "Это имя пользователя уже занято.",
            ParseFailureException.ErrorCode.EmailTaken => "Этот Email уже зарегистрирован в системе.",
            ParseFailureException.ErrorCode.EmailMissing => "Адрес электронной почты обязателен, но не указан.",
            ParseFailureException.ErrorCode.EmailNotFound => "Пользователь с таким Email не найден.",
            ParseFailureException.ErrorCode.SessionMissing => "Невозможно изменить данные пользователя без активной сессии.",
            ParseFailureException.ErrorCode.MustCreateUserThroughSignup => "Пользователь может быть создан только через регистрацию (Sign Up).",
            ParseFailureException.ErrorCode.AccountAlreadyLinked => "Этот сторонний аккаунт уже привязан к другому пользователю.",
            ParseFailureException.ErrorCode.InvalidSessionToken => "Сессия устарела или недействительна. Пожалуйста, перезайдите в игру.",

            // --- СТОРОННИЕ ПРОВАЙДЕРЫ (250-252) ---
            ParseFailureException.ErrorCode.LinkedIdMissing => "Не удалось привязать аккаунт: отсутствует ID внешнего профиля.",
            ParseFailureException.ErrorCode.InvalidLinkedSession => "Сессия внешнего провайдера (например, Facebook) недействительна.",
            ParseFailureException.ErrorCode.UnsupportedService => "Этот сторонний сервис авторизации не поддерживается.",

            // --- ДЕФОЛТ ---
            _ => $"Неизвестная ошибка Parse: {errorCode} (Код: {(int)errorCode})"
        };
    }
}

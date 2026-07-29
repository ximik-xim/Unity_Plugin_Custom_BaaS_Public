using Firebase;
using Firebase.Auth;
using UnityEngine;

public class RussianTextErrorFirebaseException : MonoBehaviour
{
    public static string GetRussianError(FirebaseException exception)
    {
        // Приводим код ошибки к перечислению AuthError
        AuthError errorCode = (AuthError)exception.ErrorCode;

      return errorCode switch
    {
        // --- ОСНОВНЫЕ И СИСТЕМНЫЕ (0-1, 58) ---
        AuthError.None => "Ошибок нет.",
        AuthError.Failure => "Критическая ошибка сервиса.",
        AuthError.Unimplemented => "Функция еще не реализована в данной версии SDK.",
        AuthError.Cancelled => "Операция была отменена.",

        // --- РЕГИСТРАЦИЯ И ВХОД (Email/Password) (8, 11-12, 14, 23, 37-38, 74, 78) ---
        AuthError.EmailAlreadyInUse => "Данный Email уже используется другим аккаунтом.",
        AuthError.InvalidEmail => "Некорректный адрес электронной почты.",
        AuthError.WrongPassword => "Неверный пароль.",
        AuthError.UserNotFound => "Пользователь с таким Email не найден.",
        AuthError.WeakPassword => "Слишком слабый пароль (минимум 6 символов).",
        AuthError.MissingEmail => "Адрес электронной почты не указан.",
        AuthError.MissingPassword => "Пароль не указан.",
        AuthError.UnverifiedEmail => "Вход запрещен: электронная почта не подтверждена.",
        AuthError.EmailChangeNeedsVerification => "Для смены адреса требуется подтверждение новой почты.",

        // --- ДОСТУП И БЕЗОПАСНОСТЬ (5, 6, 9, 13, 22, 24, 73) ---
        AuthError.UserDisabled => "Аккаунт отключен администратором.",
        AuthError.AccountExistsWithDifferentCredentials => "Аккаунт существует, но использует другой метод входа (например, Google).",
        AuthError.RequiresRecentLogin => "Требуется повторный вход в систему для выполнения этого действия.",
        AuthError.TooManyRequests => "Слишком много попыток. Попробуйте позже.",
        AuthError.UserMismatch => "Учетные данные не соответствуют текущему пользователю.",
        AuthError.NoSignedInUser => "Пользователь не вошел в систему.",
        AuthError.AdminRestrictedOperation => "Действие заблокировано администратором консоли.",

        // --- ТОКЕНЫ И ПРОВАЙДЕРЫ (2-4, 10, 15-18, 59, 65) ---
        AuthError.InvalidCustomToken => "Неверный пользовательский токен.",
        AuthError.CustomTokenMismatch => "Несоответствие пользовательского токена.",
        AuthError.InvalidCredential => "Недопустимые учетные данные провайдера.",
        AuthError.CredentialAlreadyInUse => "Эти данные уже привязаны к другому аккаунту.",
        AuthError.ProviderAlreadyLinked => "Этот способ входа уже подключен к аккаунту.",
        AuthError.NoSuchProvider => "Провайдер аутентификации не найден.",
        AuthError.InvalidUserToken => "Недействительный токен сессии. Попробуйте перезайти.",
        AuthError.UserTokenExpired => "Срок действия сессии истек. Пожалуйста, войдите снова.",
        AuthError.InvalidProviderId => "Неверный идентификатор провайдера.",
        AuthError.RejectedCredential => "Учетные данные были отклонены сервером.",

        // --- СЕТЬ И КОНФИГУРАЦИЯ (19-21, 25, 42-43, 45-54, 57, 64, 68) ---
        AuthError.NetworkRequestFailed => "Ошибка сети. Проверьте интернет-соединение.",
        AuthError.InvalidApiKey => "Ошибка конфигурации: неверный API-ключ приложения.",
        AuthError.AppNotAuthorized => "Приложение не авторизовано (проверьте SHA-1 в консоли).",
        AuthError.ApiNotAvailable => "Сервисы Firebase Auth временно недоступны.",
        AuthError.AppNotVerified => "Приложение не прошло проверку безопасности Google.",
        AuthError.AppVerificationFailed => "Ошибка верификации целостности приложения.",
        AuthError.InvalidAppCredential => "Неверные учетные данные приложения.",
        AuthError.MissingAppCredential => "Данные приложения отсутствуют.",
        AuthError.InvalidClientId => "Неверный ID клиента.",
        AuthError.InvalidContinueUri => "Недопустимый URL возврата (Continue URI).",
        AuthError.MissingContinueUri => "Отсутствует URL возврата.",
        AuthError.KeychainError => "Ошибка доступа к безопасному хранилищу (Keychain/Keystore).",
        AuthError.MissingAppToken => "Отсутствует токен приложения.",
        AuthError.MissingIosBundleId => "Отсутствует iOS Bundle ID.",
        AuthError.NotificationNotForwarded => "Уведомление не было доставлено приложению.",
        AuthError.UnauthorizedDomain => "Домен не разрешен для авторизации (проверьте настройки Firebase).",
        AuthError.DynamicLinkNotActivated => "Динамические ссылки не настроены в проекте.",
        AuthError.InvalidLinkDomain => "Недопустимый домен ссылки.",
        AuthError.MissingClientIdentifier => "Отсутствует идентификатор клиента.",

        // --- КОДЫ ПОДТВЕРЖДЕНИЯ (Email/SMS) (26-28, 31-36, 39-41) ---
        AuthError.ExpiredActionCode => "Срок действия кода подтверждения (ссылки) истек.",
        AuthError.InvalidActionCode => "Код подтверждения недействителен или испорчен.",
        AuthError.InvalidMessagePayload => "Некорректное содержимое проверочного сообщения.",
        AuthError.InvalidRecipientEmail => "Некорректный Email получателя.",
        AuthError.InvalidSender => "Неверный отправитель сообщения.",
        AuthError.InvalidVerificationCode => "Неверный код подтверждения.",
        AuthError.InvalidVerificationId => "Неверный ID сессии подтверждения.",
        AuthError.MissingVerificationCode => "Код подтверждения не введен.",
        AuthError.MissingVerificationId => "Отсутствует ID верификации.",
        AuthError.QuotaExceeded => "Квота на отправку запросов (SMS/Email) исчерпана.",
        AuthError.RetryPhoneAuth => "Ошибка верификации телефона. Попробуйте еще раз.",
        AuthError.SessionExpired => "Срок действия сессии подтверждения истек.",

        // --- ТЕЛЕФОН И SMS (29-30, 66) ---
        AuthError.InvalidPhoneNumber => "Введен некорректный номер телефона.",
        AuthError.MissingPhoneNumber => "Номер телефона не указан.",
        AuthError.PhoneNumberNotFound => "Указанный номер телефона не найден в базе.",

        // --- ВЕБ, КАПЧА И МНОГОФАКТОРКА (MFA) (44, 55-56, 60-63, 67, 69-72, 75-77) ---
        AuthError.CaptchaCheckFailed => "Проверка reCAPTCHA не пройдена.",
        AuthError.WebContextAlreadyPresented => "Окно браузера для входа уже открыто.",
        AuthError.WebContextCancelled => "Вход через браузер был отменен пользователем.",
        AuthError.WebInternalError => "Внутренняя ошибка в веб-интерфейсе Firebase.",
        AuthError.WebStorateUnsupported => "Браузер не поддерживает хранилище для авторизации.",
        AuthError.TenantIdMismatch => "Несоответствие ID арендатора (Tenant).",
        AuthError.UnsupportedTenantOperation => "Эта операция не поддерживается для текущего арендатора.",
        AuthError.InvalidTenantId => "Указан неверный ID арендатора.",
        AuthError.MissingMultiFactorSession => "Отсутствует активная сессия MFA.",
        AuthError.MissingMultiFactorInfo => "Информация о втором факторе аутентификации не найдена.",
        AuthError.InvalidMultiFactorSession => "Недействительная сессия MFA.",
        AuthError.MultiFactorInfoNotFound => "Данные многофакторной аутентификации отсутствуют.",
        AuthError.SecondFactorAlreadyEnrolled => "Второй фактор уже подключен к этому аккаунту.",
        AuthError.MaximumSecondFactorCountExceeded => "Достигнут предел подключенных вторых факторов.",
        AuthError.UnsupportedFirstFactor => "Основной метод входа не поддерживает добавление MFA.",

        // --- ЗЕМЛЯ ОБЕТОВАННАЯ (ДЕФОЛТ) ---
        _ => $"Неизвестная ошибка: {errorCode} (Код: {(int)errorCode})"
    };
           
    }
}

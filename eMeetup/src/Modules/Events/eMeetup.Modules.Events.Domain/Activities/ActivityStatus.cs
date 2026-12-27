namespace eMeetup.Modules.Events.Domain.Activities;

public enum ActivityStatus
{
    Scheduled = 1,   // Запланирована
    InProgress = 2,  // В процессе
    Completed = 3,   // Завершена
    Cancelled = 4,   // Отменена
    Postponed = 5    // Отложена
}

public enum RsvpStatus
{
    Pending = 1,      // Приглашён, ещё не ответил
    Accepted = 2,     // Подтвердил участие
    Declined = 3,     // Отказался
    Maybe = 4,        // Возможно придёт
    Waitlisted = 5,   // В листе ожидания
    Cancelled = 6     // Отменил участие
}

public enum ParticipantRole
{
    Organizer = 1,    // Организатор
    CoOrganizer = 2,  // Соорганизатор
    Participant = 3,  // Обычный участник
    Guest = 4,        // Гость (приглашённый)
    Observer = 5      // Наблюдатель
}

public enum AttendanceStatus
{
    Unknown = 1,      // Ещё не отмечен
    Attended = 2,     // Пришёл
    NoShow = 3,       // Не пришёл
    Late = 4,         // Опоздал
    LeftEarly = 5     // Ушёл раньше
}

using System;
using System.Collections.Generic;

namespace F1DriverSystem.Shared
{
    /// <summary>
    /// Интерфейс главного представления каталога гонщиков.
    /// Генерирует события действий пользователя и отображает данные через DTO.
    /// </summary>
    public interface IMainView : IView
    {
        event EventHandler LoadDriversRequested;
        event EventHandler AddDriverRequested;
        event EventHandler EditDriverRequested;
        event EventHandler DeleteDriverRequested;
        event EventHandler FilterByTeamRequested;
        event EventHandler ResetFilterRequested;
        event EventHandler CalculateAverageRequested;

        /// <summary>Выбранный в таблице гонщик или null.</summary>
        DriverDto SelectedDriver { get; }

        /// <summary>Текущее значение фильтра по команде.</summary>
        string FilterTeam { get; }

        /// <summary>Обновляет таблицу гонщиков.</summary>
        void ShowDrivers(IReadOnlyList<DriverDto> drivers);

        /// <summary>Отображает рассчитанное среднее количество очков.</summary>
        void ShowAveragePoints(double average);

        /// <summary>Заполняет список команд в фильтре.</summary>
        void SetTeams(IReadOnlyList<string> teams);

        /// <summary>
        /// Запрашивает у пользователя данные гонщика (добавление при initial == null или редактирование).
        /// </summary>
        bool RequestDriverInput(DriverDto initial, out DriverDto result);
    }
}

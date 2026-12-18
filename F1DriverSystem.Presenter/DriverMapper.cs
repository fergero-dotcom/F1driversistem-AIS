using System.Collections.Generic;
using System.Linq;
using F1DriverSystem.Core;
using F1DriverSystem.Shared;

namespace F1DriverSystem.Presenter
{
    /// <summary>
    /// Преобразует доменные сущности Driver в DTO для слоя представления.
    /// </summary>
    public static class DriverMapper
    {
        public static DriverDto ToDto(Driver driver)
        {
            if (driver == null) return null;
            return new DriverDto(driver.Id, driver.Name, driver.Team, driver.Points);
        }

        public static List<DriverDto> ToDtoList(IEnumerable<Driver> drivers)
        {
            if (drivers == null) return new List<DriverDto>();
            return drivers.Select(ToDto).ToList();
        }
    }
}

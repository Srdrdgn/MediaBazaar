using DataLayer;
using LogicLayer;
using LogicLayer.Container;
using LogicLayer.Interface;
using LogicLayer.Management;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Globalization;
using System.Reflection;

namespace MediaBazaarWeb.Pages
{
    [Authorize]
    public class ScheduleModel : PageModel
    {
        private readonly IShiftAssigning iShiftAssigning = new DALShiftAssigning();
        private readonly IEmployeeDAL managerEmployee = new DALEmployeeAdministration();
        private ManagementShift managerShift;

        public void OnGet()
        {
            managerShift = new ManagementShift(iShiftAssigning, managerEmployee);
            List<Event> Events = new();

            foreach (var item in managerShift.AssignedEmployees())
            {
                if (item.Employee.Id == Convert.ToInt32(User.FindFirst("id").Value))
                {
                    DateTime date = DateTime.ParseExact(item.Date, "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    Event _event = new Event();
                    // Create a lookup table for start and end times
                    var timesLookup = new Dictionary<(bool, bool, bool), (TimeSpan, TimeSpan)>
                    {
                      {(true, false, false), (TimeSpan.FromHours(8), TimeSpan.FromHours(13))},
                      {(true, true, false), (TimeSpan.FromHours(8), TimeSpan.FromHours(17))},
                      {(true, true, true), (TimeSpan.FromHours(8), TimeSpan.FromHours(22))},
                      {(false, true, false), (TimeSpan.FromHours(13), TimeSpan.FromHours(17))},
                      {(false, true, true), (TimeSpan.FromHours(13), TimeSpan.FromHours(22))},
                      {(false, false, true), (TimeSpan.FromHours(17), TimeSpan.FromHours(22))}
                    };

                    // Get the start and end times from the lookup table
                    if (timesLookup.TryGetValue((item.Morning, item.Afternoon, item.Evening), out var times))
                    {
                        _event.start = $"{date:yyyy-MM-dd}T{times.Item1}";
                        _event.end = $"{date:yyyy-MM-dd}T{times.Item2}";
                    }
                    else
                    {
                        Event one = new();

                        one.start = $"{date:yyyy-MM-dd}T{TimeSpan.FromHours(8)}";
                        one.end = $"{date:yyyy-MM-dd}T{TimeSpan.FromHours(13)}";
                        one.title = $"Work {item.Employee.Name}";

                        _event.start = $"{date:yyyy-MM-dd}T{TimeSpan.FromHours(17)}";
                        _event.end = $"{date:yyyy-MM-dd}T{TimeSpan.FromHours(22)}";

                        Events.Add(one);
                    }

                    _event.title = $"Work {item.Employee.Name}";

                    Events.Add(_event);
                }

                if (Events.Count > 0)
                {
                    ViewData["Events"] = JsonConvert.SerializeObject(Events);
                }
                else
                {
                    ViewData["Events"] = "[]";
                }
            }
        }

        public class Event
        {
            public string title;
            public string start;
            public string end;
        }
    }
}

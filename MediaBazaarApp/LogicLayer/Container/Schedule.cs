using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Container
{
    public class Schedule
    {
        private Employee employee;
        private DateOnly date;
        private bool morning;
        private bool afternoon;
        private bool evening;

        public Employee Employee { get; private set; }
        public DateOnly Date { get; private set; }
        public bool Morning { get; private set; }
        public bool Afternoon { get; private set; }
        public bool Evening { get; private set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUI
{
    public static class Session
    {
        public static int CurrentEmployeeId { get; set; }
        public static string CurrentFullName { get; set; }
        public static string CurrentRole { get; set; }
    }
}
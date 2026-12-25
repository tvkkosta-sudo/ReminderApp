using System.Collections.Generic;

namespace ReminderApp
{
    public static class DataStore
    {
        public static List<(string Address, decimal Area)> Premises = new List<(string, decimal)>();
        public static List<(string Fio, string Phone)> Owners = new List<(string, string)>();
        public static List<(string Service, decimal Rate, string From, string To)> Tariffs = new List<(string, decimal, string, string)>();
        public static List<(string Period, string Address, string Service, decimal Amount)> Charges = new List<(string, string, string, decimal)>();
    }
}
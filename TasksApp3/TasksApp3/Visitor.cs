using System;

namespace TasksApp3
{
    public class Visitor
    {
        public string name;
        public static int totalVisitors = 0;

        public Visitor(string name)
        {
            this.name = name;
            totalVisitors++;
        }

        public string PrintInfo()
        {
            return $"Посетитель: {name}";
        }

        public static string ShowTotalVisitors()
        {
            return $"Всего посетителей: {totalVisitors}";
        }
    }
}
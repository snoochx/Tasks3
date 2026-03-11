using System;

namespace TasksApp3
{
    public class Book
    {
        public string title = "Неизвестно";
        public string author = "Неизвестен";
        public int year;

        public string GetInfo()
        {
            return $"«{title}», {author} ({year})";
        }
    }
}
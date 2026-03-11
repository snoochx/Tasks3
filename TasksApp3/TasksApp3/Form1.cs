using System;
using System.Windows.Forms;
using TasksApp3;

namespace TaskApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonRun_Click(object sender, EventArgs e)
        {
            textBoxOutput.Clear();

            textBoxOutput.AppendText("Задача 1: Книжная полка\n\n");

            Book myBook = new Book();
            myBook.title = "Война и мир";
            myBook.author = "Лев Толстой";
            myBook.year = 1869;

            textBoxOutput.AppendText(myBook.GetInfo() + "\r\n");

            Book unknownBook = new Book();
            textBoxOutput.AppendText(unknownBook.GetInfo() + "\r\n");


            textBoxOutput.AppendText("\r\nЗадача 2: Умный счетчик\r\n\r\n");

            Visitor v1 = new Visitor("Анна");
            Visitor v2 = new Visitor("Борис");
            Visitor v3 = new Visitor("Виктор");

            textBoxOutput.AppendText(v1.PrintInfo() + "\r\n");
            textBoxOutput.AppendText(v2.PrintInfo() + "\r\n");
            textBoxOutput.AppendText(v3.PrintInfo() + "\r\n");

            textBoxOutput.AppendText("\r\n" + Visitor.ShowTotalVisitors());
        }
    }
}
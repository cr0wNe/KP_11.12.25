using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KP_11._12._25
{
    internal class SQLConnection
    {
        class Program
        {
            static string _connStr = "Server=localhost\\SQLEXPRESS; Initial Catalog=adonetlibary; Integrated Security=false; User ID=w0f0x; Password=0000";

            static void Main()
            {
                //подготовка инфраструктуры для работы с БД
                var conn = new SQLConnection(_connStr);


                //открываем при старте
                conn.Open();



                #region создание автора
                //var author1 = new AuthorModel("Джон", "Толкен", new DateTime(1892, 1, 3,));
                //var author2 = new AuthorModel("Максим", "Баулин", new DateTime(1892, 1, 3,));
                #endregion

                ////формирование команд
                ////var cmdInsertAuthor1 = new SQLCommand(GetInsertAuthorCommand(author1.FName, author1.TName, author1.BDate.ToString()), conn);
                ////var cmdInsertAuthor2 = new SQLCommand(GetInsertAuthorCommand(author1.FName, author1.TName, author1.BDate.ToString()), conn);


                //cmdinsertauthor1.executenonquery();
                //cmdinsertauthor2.executenonquery();
                //вся задачя выполнена
                //conn.Close();
            }

            static string GetInsertAuthorCommand(string fName, string tName, string birthDate)
            {
                return $"nsert into Author ( FirstName, LastName, BirthDate) values ('{fName}', '{tName}', '{birthDate})";

            }

        }
        public class AuthorModel
        {
            public string FName;
            public string TName;
            public DateTime BDate;
            public int Age;
            

            public AuthorModel(string fName, string tName, DateTime bDate, int age)
            {
                FName = FName;
                TName = TName;
                BDate = BDate;
                //Age = DateTime.Now.Year - birthDate.Year;
                //FullName = fName + " " + tName;
            }
        }




        public string ConnectionString;

        public SQLConnection(string conn)
        {
            ConnectionString = conn;
        }

     
        public void Open()
        {
            Console.WriteLine("Сщединение с БД установлено");

        }

        public void Class()
        {
            Console.WriteLine("Сщединение с БД закрыто");

        }
    }
}

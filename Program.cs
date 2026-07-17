using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace StudentCodeFirst
{
    // 1. Definim entitatea Student (Structura tabelului)
    public class Student
    {
        public int StudentId { get; set; } // Entity Framework o va recunoaște automat ca cheie primară (Primary Key)
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }

    // 2. CONECTAREA LA SQL SERVER (Contextul bazei de date)
    public class SchoolContext : DbContext
    {
        // Această linie forțează EF să creeze o bază de date numită "StudentDB" pe SQL Serverul tău local
        public SchoolContext() : base("data source=(localdb)\\MSSQLLocalDB;initial catalog=StudentDB;integrated security=True;MultipleActiveResultSets=True;App=EntityFramework")
        {
        }

        // Aceasta reprezintă tabela de Studenți din baza de date SQL
        public DbSet<Student> Students { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 3. Inițializăm puntea către SQL Server
            using (var db = new SchoolContext())
            {
                Console.WriteLine("Conectare la SQL Server si inserare student...");

                // Cream obiectul cu datele studentului
                var student = new Student
                {
                    FirstName = "John",
                    LastName = "Doe",
                    DateOfBirth = new DateTime(2000, 5, 15)
                };

                // Adăugăm studentul în tabela virtuală
                db.Students.Add(student);

                // Salvarea fizică în SQL Server (Aici se creează automat baza de date și tabela!)
                db.SaveChanges();

                Console.WriteLine("Studentul a fost salvat cu succes in SQL Server!");

                // Citim datele înapoi din SQL Server ca să verificăm că funcționează
                Console.WriteLine("\nSe citesc studentii din baza de date SQL:");
                var query = from s in db.Students
                            orderby s.LastName
                            select s;

                foreach (var item in query)
                {
                    Console.WriteLine($"- ID: {item.StudentId}, Nume complet: {item.FirstName} {item.LastName}");
                }

                Console.WriteLine("\nApasati orice tasta pentru a inchide...");
                Console.ReadKey();
            }
        }
    }
}
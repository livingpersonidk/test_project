using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace testZ
{
    internal class Person
    {
        private string Name;
        private string LastName;
        private DateTime DateOfBirth;

        public Person()
        { 
            Name = "Иван";
            LastName = "Иванов";
            DateOfBirth = new DateTime(2000, 1, 1);
        }
        public Person(string Name, string LastName, DateTime DateOfBirth)
        {
            this.Name = Name;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
        }
        public string name
        {
            get => Name;
            set => Name = value;
        }
        public string lastName
        {
            get => LastName;
            set => LastName = value;
        }
        public int BirthYear
        {
            get => DateOfBirth.Year;
            set => DateOfBirth = new DateTime(value, DateOfBirth.Month, DateOfBirth.Day);
        }
        public DateTime dateOfBirth
        {
            get => DateOfBirth;
            set => DateOfBirth = value;
        }
        public override string ToString()
        {
            return $" Имя: {name}, Фамилия: {lastName}, Дата рождения: {DateOfBirth:dd.MM.yyyy}";
        }
        public virtual string ToShortString()
        {
            return $" Имя: {name}, Фамилия: {lastName}";
        }
    }
}

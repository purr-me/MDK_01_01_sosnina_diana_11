using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Overload_Sosnina.Classes
{
    public class StudentsRepo
    {
        private List<string> students;

        public StudentsRepo()
        {
            students = new List<string>
            {
                "Соснина Диана Дмитриевна",
                "Патрушева Наталья Сергеевна",
                "Кандакова Ангелина Игоревна",
                "Иванов Иван Иванович",
                "Путин Владимир Владимирович"
            };
        }

        public void AddName(string name)
        {
            students.Add(name);
        }

        public void RemoveName(string name)
        {
            students.Remove(name);
        }

        public void Clear()
        {
            students.Clear();
        }

        public List<string> GetNames()
        {
            return new List<string>(students);
        }

        public int Count
        {
            get { return students.Count; }
        }


        //разделитель «,» по умолчанию
        public string PrintNames()
        {
            return PrintNames(", ");
        }
        //строковый разделитель
        public string PrintNames(string separator)
        {
            if (students.Count == 0) return "Список студентов пуст";
            if (string.IsNullOrEmpty(separator)) separator = ", ";

            string result = "";
            for (int i = 0; i < students.Count; i++)
            {
                result += students[i].Trim();
                if (i < students.Count - 1) result += separator;
            }
            return result;
        }
        //разделитель в виде символа
        public string PrintNames(char separator)
        {
            return PrintNames(separator.ToString());
        }
        //разделитель и сортировка
        public string PrintNames(string separator, bool sort)
        {
            if (students.Count == 0) return "Список студентов пуст";
            if (string.IsNullOrEmpty(separator)) separator = ", ";

            List<string> sortedList = new List<string>();
            foreach (string s in students) sortedList.Add(s.Trim());

            if (sort) sortedList.Sort();

            string result = "";
            for (int i = 0; i < sortedList.Count; i++)
            {
                result += sortedList[i];
                if (i < sortedList.Count - 1) result += separator;
            }
            return result;
        }
        //разделитель, сортировка и обратный порядок
        public string PrintNames(string separator, bool sort, bool reverse)
        {
            if (students.Count == 0) return "Список студентов пуст";
            if (string.IsNullOrEmpty(separator)) separator = ", ";

            List<string> sortedList = new List<string>();
            foreach (string s in students) sortedList.Add(s.Trim());

            if (sort) sortedList.Sort();
            if (reverse) sortedList.Reverse();

            string result = "";
            for (int i = 0; i < sortedList.Count; i++)
            {
                result += sortedList[i];
                if (i < sortedList.Count - 1) result += separator;
            }
            return result;
        }
        //разделитель и ограничение количества
        public string PrintNames(string separator, int maxCount)
        {
            if (students.Count == 0) return "Список студентов пуст";
            if (string.IsNullOrEmpty(separator)) separator = ", ";

            string result = "";
            int count = 0;

            foreach (string s in students)
            {
                if (count >= maxCount) break;

                result += s.Trim();
                count++;
                if (count < maxCount && count < students.Count) result += separator;
            }
            return result;
        }
       



        public string PrintNames(string separator, string path)
        {
            if (students.Count == 0) return "Список студентов пуст";
            if (string.IsNullOrEmpty(separator)) separator = ", ";

            string result = "";
            for (int i = 0; i < students.Count; i++)
            {
                result += students[i].Trim();
                if (i < students.Count - 1) result += separator;
            }
            System.IO.File.WriteAllText(path, result);
            return result;
        }

        public void FromFile(string path)
        {
            if (System.IO.File.Exists(path))
            {
                string text = System.IO.File.ReadAllText(path);

                students.Clear();

                string[] fio = text.Split(',');

                foreach (string n in fio)
                {
                    AddName(n);
                }
            }
        }


    }
}

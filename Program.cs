using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

//11) предметы и перечень кафедр, на которых они присутствуют; 

namespace LB4
{
    public interface INameable
    {
        string GetName();
    }
    public interface ICountable
    {
        int GetCount();
    }
    public interface IItemList
    {
        string GetItemsInfo();
    }

    public class Program
    {
        private static List<Institute> institutes = new List<Institute>();
        public delegate void DepartmentDelegate(Department department);
        
        public class FileManager
        {
            public void WriteQueryResultToFile(List<dynamic> subjectDepartments)
            {
                try
                {
                    using (StreamWriter writer = new StreamWriter("subjects_departments_report.txt"))
                    {
                        writer.WriteLine("Предметы и перечень кафедр, на которых они присутствуют");
                        writer.WriteLine("Дата формирования: " + DateTime.Now);
                        writer.WriteLine(new string('=', 60));
                        writer.WriteLine();

                        foreach (dynamic item in subjectDepartments)
                        {
                            writer.WriteLine($"ПРЕДМЕТ: {item.SubjectName}");
                            writer.WriteLine("Кафедры:");
                            foreach (var department in item.Departments)
                            {
                                writer.WriteLine($"  • {department}");
                            }
                            writer.WriteLine();
                        }

                        writer.WriteLine(new string('=', 60));
                        writer.WriteLine($"Всего предметов: {subjectDepartments.Count}");
                    }
                    Console.WriteLine($"Результат в файле: subjects_departments_report.txt");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при записи в файл: {ex.Message}");
                }
            }
        }

        public class DataManager
        {
            public List<Institute> Institutes => institutes;

            public void AddInstitute(string name)
            {
                if (!string.IsNullOrWhiteSpace(name))
                {
                    institutes.Add(new Institute(name));
                    Console.WriteLine($"Институт '{name}' успешно добавлен!");
                }
                else
                {
                    Console.WriteLine("Название института не может быть пустым!");
                }
            }

            public void AddDepartment(int instituteIndex, string name)
            {
                if (instituteIndex < 0 || instituteIndex >= institutes.Count)
                    return;

                var institute = institutes[instituteIndex];

                if (!string.IsNullOrWhiteSpace(name))
                {
                    institute.Departments.Add(new Department(name));
                    Console.WriteLine($"Кафедра '{name}' успешно добавлена в институт '{institute.Name}'!");
                }
                else
                {
                    Console.WriteLine("Название кафедры не может быть пустым!");
                }
            }

            public void AddSubject(int instituteIndex, int departmentIndex, string name)
            {
                if (instituteIndex < 0 || instituteIndex >= institutes.Count)
                    return;

                var institute = institutes[instituteIndex];
                if (departmentIndex < 0 || departmentIndex >= institute.Departments.Count)
                    return;

                var department = institute.Departments[departmentIndex];

                if (!string.IsNullOrWhiteSpace(name))
                {
                    department.Subjects.Add(new Subject(name));
                    Console.WriteLine($"Предмет '{name}' успешно добавлен на кафедру '{department.Name}'!");
                }
                else
                {
                    Console.WriteLine("Название не может быть пустым!");
                }
            }

            public List<dynamic> ExecuteQuery()
            {
                // Собираем все предметы из всех кафедр всех институтов
                var allSubjects = institutes
                    .SelectMany(inst => inst.Departments
                        .SelectMany(dept => dept.Subjects
                            .Select(subj => new {
                                Subject = subj,
                                Department = dept
                            })));

                // Группируем по названию предмета и собираем кафедры
                var result = allSubjects
                    .GroupBy(x => x.Subject.Name)
                    .Select(group => new
                    {
                        SubjectName = group.Key,
                        Departments = group.Select(x => x.Department.Name).Distinct().OrderBy(d => d).ToList()
                    })
                    .OrderBy(item => item.SubjectName)
                    .ToList<dynamic>();

                return result;
            }
        }

        public class MenuManager
        {
            private DataManager dataManager;
            private FileManager fileManager;

            public MenuManager(DataManager dataManager, FileManager fileManager)
            {
                this.dataManager = dataManager;
                this.fileManager = fileManager;
            }

            public void DisplayMainMenu()
            {
                Console.Clear();
                Console.WriteLine("............СИСТЕМА УПРАВЛЕНИЯ ИНСТИТУТАМИ, КАФЕДРАМИ И ПРЕДМЕТАМИ.............");
                Console.WriteLine("1. Добавить институт");
                Console.WriteLine("2. Добавить кафедру");
                Console.WriteLine("3. Добавить предмет");
                Console.WriteLine("4. Просмотреть все данные");
                Console.WriteLine("5. Выполнить запрос: Предметы и кафедры");
                Console.WriteLine("0. Выход из программы");
                Console.Write("Выберите действие: ");
            }

            public void DisplayInstitutes()
            {
                var institutes = dataManager.Institutes;
                if (institutes.Count == 0)
                {
                    Console.WriteLine("Нет добавленных институтов!");
                    return;
                }

                Console.WriteLine("\nСписок институтов:");
                for (int i = 0; i < institutes.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {institutes[i]}");
                }
            }

            public void DisplayDepartments(Institute institute)
            {
                if (institute.Departments.Count == 0)
                {
                    Console.WriteLine($"В институте '{institute.Name}' нет кафедр!");
                    return;
                }

                Console.WriteLine($"\nКафедры института '{institute.Name}':");
                for (int i = 0; i < institute.Departments.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {institute.Departments[i]}");
                }
            }

            public void DisplaySubjects(Department department)
            {
                if (department.Subjects.Count == 0)
                {
                    Console.WriteLine($"На кафедре '{department.Name}' нет предметов!");
                    return;
                }

                Console.WriteLine($"\nПредметы кафедры '{department.Name}':");
                for (int i = 0; i < department.Subjects.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {department.Subjects[i]}");
                }
            }

            public void DisplayAllData()
            {
                var institutes = dataManager.Institutes;
                if (institutes.Count == 0)
                {
                    Console.WriteLine("Нет данных для отображения!");
                    return;
                }

                Console.WriteLine("=== ВСЕ ДАННЫЕ ===");
                foreach (var institute in institutes)
                {
                    Console.WriteLine($"\n{institute}");
                    foreach (var department in institute.Departments)
                    {
                        Console.WriteLine($"  {department}");
                        foreach (var subject in department.Subjects)
                        {
                            Console.WriteLine($"    - {subject}");
                        }
                    }
                }
            }

            public void AddInstituteMenu()
            {
                Console.Write("Введите название института: ");
                string name = Console.ReadLine();
                dataManager.AddInstitute(name);
            }

            public void AddDepartmentMenu()
            {
                var institutes = dataManager.Institutes;
                if (institutes.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте институт!");
                    return;
                }

                DisplayInstitutes();
                Console.Write("Введите номер института: ");

                if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= institutes.Count)
                {
                    Console.Write("Введите название кафедры: ");
                    string name = Console.ReadLine();
                    dataManager.AddDepartment(index - 1, name);
                }
                else
                {
                    Console.WriteLine("Неверный номер института!");
                }
            }

            public void AddSubjectMenu()
            {
                var institutes = dataManager.Institutes;
                if (institutes.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте институт!");
                    return;
                }

                DisplayInstitutes();
                Console.Write("Введите номер института: ");

                if (int.TryParse(Console.ReadLine(), out int instIndex) && instIndex > 0 && instIndex <= institutes.Count)
                {
                    var institute = institutes[instIndex - 1];
                    DisplayDepartments(institute);
                    Console.Write("Введите номер кафедры: ");

                    if (int.TryParse(Console.ReadLine(), out int deptIndex) && deptIndex > 0 && deptIndex <= institute.Departments.Count)
                    {
                        Console.Write("Введите название предмета: ");
                        string name = Console.ReadLine();
                        dataManager.AddSubject(instIndex - 1, deptIndex - 1, name);
                    }
                    else
                    {
                        Console.WriteLine("Неверный номер кафедры!");
                    }
                }
                else
                {
                    Console.WriteLine("Неверный номер института!");
                }
            }

            public void ExecuteQueryMenu()
            {
                Console.WriteLine("=== ВЫПОЛНЕНИЕ ЗАПРОСА ===");
                Console.WriteLine("Предметы и перечень кафедр, на которых они присутствуют:");

                var subjectDepartments = dataManager.ExecuteQuery();

                if (subjectDepartments.Count == 0)
                {
                    Console.WriteLine("Нет данных для отображения!");
                    return;
                }

                foreach (dynamic item in subjectDepartments)
                {
                    Console.WriteLine($"\nПредмет: {item.SubjectName}");
                    Console.WriteLine($"Кафедры: {string.Join(", ", item.Departments)}");
                }

                fileManager.WriteQueryResultToFile(subjectDepartments);
            }

            public void ShowDepartmentName(Department dept)
            {
                Console.WriteLine($"Инфорцация: {dept.GetName()}");
            }

            public void ShowDepartmentCount(Department dept)
            {
                Console.WriteLine($"Количество предметов: {dept.GetCount()}");
            }

            public void ShowDepartmentItems(Department dept)
            {
                Console.WriteLine(dept.GetItemsInfo());
            }
        }

        static void Main(string[] args)
        {
            FileManager fileManager = new FileManager();
            DataManager dataManager = new DataManager();
            MenuManager menuManager = new MenuManager(dataManager, fileManager);


            DepartmentDelegate delegateDemo = menuManager.ShowDepartmentName;
            delegateDemo += menuManager.ShowDepartmentCount;
            delegateDemo += menuManager.ShowDepartmentItems;

            var testDept = new Department("Тестовая кафедра");
            testDept.Subjects.Add(new Subject("Предмет1"));
            testDept.Subjects.Add(new Subject("Предмет2"));

            Console.WriteLine("=== ДЕМОНСТРАЦИЯ ИНТЕРФЕЙСОВ И ДЕЛЕГАТА ===");
            delegateDemo(testDept);
            Console.WriteLine("-------------------------------------------");
            Console.ReadKey();
            

            string choice = "1";
            while (choice != "0")
            {
                menuManager.DisplayMainMenu();
                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        menuManager.AddInstituteMenu();
                        break;
                    case "2":
                        menuManager.AddDepartmentMenu();
                        break;
                    case "3":
                        menuManager.AddSubjectMenu();
                        break;
                    case "4":
                        menuManager.DisplayAllData();
                        break;
                    case "5":
                        menuManager.ExecuteQueryMenu();
                        break;
                    case "0":
                        Console.WriteLine("Выход из программы...");
                        break;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }

                if (choice != "0")
                {
                    Console.WriteLine("\nНажмите для продолжения...");
                    Console.ReadKey();
                }
            }
        }
    }
}

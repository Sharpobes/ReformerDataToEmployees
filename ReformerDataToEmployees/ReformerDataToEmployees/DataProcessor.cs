using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using System.Xml.Xsl;

namespace ReformerDataToEmployees
{
    /// <summary>
    /// Вся логика работы с XML и XSLT-преобразованиями.
    /// Намеренно не зависит от UI — форма только вызывает методы и отображает результат.
    /// </summary>
    internal class DataProcessor
    {
        private readonly string _xsltPath;

        public DataProcessor(string xsltPath)
        {
            _xsltPath = xsltPath;
        }

        /// <summary>
        /// Запускает XSLT-преобразование.
        /// XSLT группирует item по name+surname (Muenchian grouping)
        /// и строит Employees.xml с элементами Employee/salary.
        /// </summary>
        public void Transform(string inputPath, string outputPath)
        {
            var xslt = new XslCompiledTransform();
            xslt.Load(_xsltPath);
            xslt.Transform(inputPath, outputPath);
        }

        /// <summary>
        /// Загружает список сотрудников из Employees.xml,
        /// созданного XSLT-преобразованием.
        /// </summary>
        public List<Employee> LoadEmployees(string employeesPath)
        {
            var doc = XDocument.Load(employeesPath);
            return doc.Root
                .Elements("Employee")
                .Select(e => new Employee
                {
                    Name    = (string)e.Attribute("name"),
                    Surname = (string)e.Attribute("surname"),
                    Payments = e.Elements("salary")
                        .Select(s => new Payment
                        {
                            Month  = (string)s.Attribute("mount"),
                            Amount = AmountParser.Parse((string)s.Attribute("amount"))
                        })
                        .ToList()
                })
                .ToList();
        }

        /// <summary>
        /// Сохраняет Employees.xml.
        /// Согласно заданию, дописывает атрибут total в каждый Employee
        /// (сумма всех salary/@amount этого сотрудника).
        /// </summary>
        public void SaveEmployees(List<Employee> employees, string outputPath)
        {
            var doc = new XDocument(
                new XElement("Employees",
                    employees.Select(emp =>
                        new XElement("Employee",
                            new XAttribute("name",    emp.Name),
                            new XAttribute("surname", emp.Surname),
                            new XAttribute("total",   emp.Total.ToString(CultureInfo.InvariantCulture)),
                            emp.Payments.Select(p =>
                                new XElement("salary",
                                    new XAttribute("amount", p.Amount.ToString(CultureInfo.InvariantCulture)),
                                    new XAttribute("mount",  p.Month)
                                )
                            )
                        )
                    )
                )
            );
            doc.Save(outputPath);
        }

        /// <summary>
        /// Дописывает атрибут total в корневой элемент Pay файла Data1.xml —
        /// сумма всех amount по всем сотрудникам.
        /// </summary>
        public void UpdatePayTotal(string data1Path, List<Employee> employees)
        {
            var doc   = XDocument.Load(data1Path);
            decimal total = employees.SelectMany(e => e.Payments).Sum(p => p.Amount);
            doc.Root.SetAttributeValue("total", total.ToString(CultureInfo.InvariantCulture));
            doc.Save(data1Path);
        }

        /// <summary>
        /// Добавляет новую запись item в Data1.xml (опциональный пункт задания).
        /// </summary>
        public void AddItem(string data1Path, string name, string surname, decimal amount, string month)
        {
            var doc = XDocument.Load(data1Path);
            doc.Root.Add(new XElement("item",
                new XAttribute("name",    name),
                new XAttribute("surname", surname),
                new XAttribute("amount",  amount.ToString(CultureInfo.InvariantCulture)),
                new XAttribute("mount",   month)
            ));
            doc.Save(data1Path);
        }
    }
}

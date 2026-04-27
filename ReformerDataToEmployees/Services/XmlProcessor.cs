using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using System.Xml.Xsl;
using ReformerDataToEmployees.Models;

namespace ReformerDataToEmployees.Services
{
    /// <summary>
    /// Инкапсулирует всю логику работы с XML/XSLT.
    /// UI-слой работает только с моделями (Employee, Payment),
    /// не зная деталей XML-обработки.
    /// </summary>
    public class XmlProcessor
    {
        private readonly string _xsltPath;

        public XmlProcessor(string xsltPath)
        {
            _xsltPath = xsltPath;
        }

        // ─────────────────────────────────────────────
        // Шаг 1: XSLT-преобразование
        // ─────────────────────────────────────────────

        /// <summary>
        /// Запускает XSLT-преобразование: Data1.xml (или Data2.xml) → Employees.xml (без total).
        /// Работает для обоих форматов входного файла благодаря //item в XSLT.
        /// </summary>
        public void Transform(string inputPath, string outputPath)
        {
            var xslt = new XslCompiledTransform();
            xslt.Load(_xsltPath);
            xslt.Transform(inputPath, outputPath);
        }

        // ─────────────────────────────────────────────
        // Шаг 2: Дописать total в каждый Employee
        // ─────────────────────────────────────────────

        /// <summary>
        /// Читает Employees.xml, добавляет атрибут total к каждому Employee,
        /// сохраняет файл и возвращает список моделей для отображения.
        /// </summary>
        public List<Employee> EnrichAndSaveEmployees(string employeesPath)
        {
            var doc = XDocument.Load(employeesPath);
            var employees = new List<Employee>();

            foreach (var empEl in doc.Root.Elements("Employee"))
            {
                var payments = empEl.Elements("salary")
                    .Select(s => new Payment
                    {
                        Month = (string)s.Attribute("mount"),
                        Amount = DataParser.ParseAmount((string)s.Attribute("amount"))
                    })
                    .ToList();

                decimal total = payments.Sum(p => p.Amount);

                // Записываем total в XML
                empEl.SetAttributeValue("total", FormatAmount(total));

                employees.Add(new Employee
                {
                    Name     = (string)empEl.Attribute("name"),
                    Surname  = (string)empEl.Attribute("surname"),
                    Payments = payments
                });
            }

            doc.Save(employeesPath);
            return employees;
        }

        // ─────────────────────────────────────────────
        // Шаг 3: Дописать total в корень Data1.xml
        // ─────────────────────────────────────────────

        /// <summary>
        /// Добавляет атрибут total в элемент Pay файла Data1.xml.
        /// Вычисляет сумму самостоятельно из файла (не доверяет переданному значению)
        /// чтобы избежать расхождений при ручном редактировании XML.
        /// </summary>
        public decimal UpdatePayTotal(string data1Path)
        {
            var doc = XDocument.Load(data1Path);

            decimal total = doc.Descendants("item")
                .Sum(el => DataParser.ParseAmount((string)el.Attribute("amount")));

            doc.Root.SetAttributeValue("total", FormatAmount(total));
            doc.Save(data1Path);

            return total;
        }

        // ─────────────────────────────────────────────
        // Необязательный пункт: добавление строки в Data1.xml
        // ─────────────────────────────────────────────

        /// <summary>
        /// Добавляет новый элемент item в Data1.xml.
        /// После добавления нужно заново вызвать полный цикл обработки.
        /// </summary>
        public void AddItem(string data1Path, string name, string surname, decimal amount, string month)
        {
            var doc = XDocument.Load(data1Path);

            doc.Root.Add(new XElement("item",
                new XAttribute("name",    name),
                new XAttribute("surname", surname),
                new XAttribute("amount",  FormatAmount(amount)),
                new XAttribute("mount",   month)
            ));

            doc.Save(data1Path);
        }

        // ─────────────────────────────────────────────
        // Вспомогательные методы
        // ─────────────────────────────────────────────

        private static string FormatAmount(decimal value)
            => value.ToString("F2", CultureInfo.InvariantCulture);
    }
}

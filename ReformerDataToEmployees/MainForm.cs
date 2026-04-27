using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ReformerDataToEmployees.Models;
using ReformerDataToEmployees.Services;

namespace ReformerDataToEmployees
{
    public partial class MainForm : Form
    {
        private static readonly string XsltFileName      = "Employees.xslt";
        private static readonly string EmployeesFileName = "Employees.xml";

        // Месяцы в логическом порядке (для ComboBox и сортировки)
        private static readonly string[] MonthOrder =
        {
            "january", "february", "march", "april", "may", "june",
            "july", "august", "september", "october", "november", "december"
        };

        private readonly XmlProcessor _processor;

        public MainForm()
        {
            InitializeComponent();
            _processor = new XmlProcessor(XsltFileName);

            // Заполняем комбобокс месяцев
            cmbMonth.Items.AddRange(MonthOrder);
            cmbMonth.SelectedIndex = 0;

            // Настраиваем колонки ListView
            lvEmployees.Columns.Add("Месяц", 200);
            lvEmployees.Columns.Add("Сумма выплаты", 150, HorizontalAlignment.Right);
        }

        // ─────────────────────────────────────────────
        // Выбор файла
        // ─────────────────────────────────────────────

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog
            {
                Title  = "Выберите исходный XML-файл",
                Filter = "XML-файлы (*.xml)|*.xml|Все файлы (*.*)|*.*",
                InitialDirectory = Application.StartupPath
            })
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                    txtFilePath.Text = dlg.FileName;
            }
        }

        // ─────────────────────────────────────────────
        // Основной запуск
        // ─────────────────────────────────────────────

        private void btnRun_Click(object sender, EventArgs e)
        {
            string inputPath = txtFilePath.Text.Trim();

            if (string.IsNullOrEmpty(inputPath))
            {
                SetStatus("Укажите исходный файл.", error: true);
                return;
            }

            if (!File.Exists(inputPath))
            {
                SetStatus($"Файл не найден: {inputPath}", error: true);
                return;
            }

            try
            {
                btnRun.Enabled = false;
                SetStatus("Выполняется XSLT-преобразование...");

                // Шаг 1: XSLT → Employees.xml (без total)
                _processor.Transform(inputPath, EmployeesFileName);
                SetStatus("Обогащение данными и сохранение...");

                // Шаг 2: Добавляем total к каждому Employee, сохраняем
                var employees = _processor.EnrichAndSaveEmployees(EmployeesFileName);

                // Шаг 3: Добавляем total в корень Data1.xml (только для плоского формата)
                string data1Path = ResolveData1Path(inputPath);
                decimal grandTotal = 0;
                if (File.Exists(data1Path))
                {
                    grandTotal = _processor.UpdatePayTotal(data1Path);
                }

                // Обновляем UI
                ShowData(employees, grandTotal);
                SetStatus($"Готово. Файл сохранён: {EmployeesFileName}");
            }
            catch (Exception ex)
            {
                SetStatus($"Ошибка: {ex.Message}", error: true);
                MessageBox.Show(ex.ToString(), "Ошибка обработки",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRun.Enabled = true;
            }
        }

        // ─────────────────────────────────────────────
        // Добавление новой записи (необязательный пункт)
        // ─────────────────────────────────────────────

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name    = txtName.Text.Trim();
            string surname = txtSurname.Text.Trim();
            string amountStr = txtAmount.Text.Trim();
            string month   = cmbMonth.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(surname))
            {
                SetStatus("Заполните имя и фамилию.", error: true);
                return;
            }

            string data1Path = ResolveData1Path(txtFilePath.Text.Trim());
            if (!File.Exists(data1Path))
            {
                SetStatus($"Data1.xml не найден по пути: {data1Path}", error: true);
                return;
            }

            decimal amount;
            try
            {
                amount = DataParser.ParseAmount(amountStr);
            }
            catch
            {
                SetStatus("Некорректное значение суммы. Используйте числа, например: 1500.50", error: true);
                return;
            }

            try
            {
                _processor.AddItem(data1Path, name, surname, amount, month);
                SetStatus($"Запись добавлена. Нажмите «Запустить» для пересчёта.");

                // Очищаем поля
                txtName.Clear();
                txtSurname.Clear();
                txtAmount.Clear();
                cmbMonth.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                SetStatus($"Ошибка при добавлении: {ex.Message}", error: true);
            }
        }

        // ─────────────────────────────────────────────
        // Отображение данных в ListView
        // ─────────────────────────────────────────────

        private void ShowData(List<Employee> employees, decimal grandTotal)
        {
            lvEmployees.BeginUpdate();
            lvEmployees.Items.Clear();
            lvEmployees.Groups.Clear();

            foreach (var emp in employees)
            {
                // Группа с именем и итогом в заголовке
                var group = new ListViewGroup(
                    $"{emp.FullName}  —  итого: {emp.Total:F2}");
                lvEmployees.Groups.Add(group);

                // Строки по месяцам (в логическом порядке)
                var sortedPayments = emp.Payments
                    .OrderBy(p => Array.IndexOf(MonthOrder, p.Month.ToLower()))
                    .ToList();

                foreach (var payment in sortedPayments)
                {
                    var item = new ListViewItem(payment.Month) { Group = group };
                    item.SubItems.Add(payment.Amount.ToString("F2"));
                    lvEmployees.Items.Add(item);
                }
            }

            // Итоговая строка по всем сотрудникам
            if (employees.Count > 0)
            {
                var totalGroup = new ListViewGroup("═══ Итого по всем сотрудникам ═══");
                lvEmployees.Groups.Add(totalGroup);
                var totalItem = new ListViewItem("Все выплаты") { Group = totalGroup };
                totalItem.SubItems.Add(grandTotal > 0
                    ? grandTotal.ToString("F2")
                    : employees.Sum(e => e.Total).ToString("F2"));
                lvEmployees.Items.Add(totalItem);
            }

            lvEmployees.EndUpdate();
        }

        // ─────────────────────────────────────────────
        // Вспомогательные методы
        // ─────────────────────────────────────────────

        /// <summary>
        /// Определяет путь к Data1.xml: рядом с выбранным файлом или в папке приложения.
        /// </summary>
        private string ResolveData1Path(string inputPath)
        {
            if (string.IsNullOrEmpty(inputPath))
                return Path.Combine(Application.StartupPath, "Data1.xml");

            string dir = Path.GetDirectoryName(inputPath);
            return Path.Combine(dir ?? Application.StartupPath, "Data1.xml");
        }

        private void SetStatus(string message, bool error = false)
        {
            statusLabel.ForeColor = error
                ? System.Drawing.Color.Red
                : System.Drawing.SystemColors.ControlText;
            statusLabel.Text = message;
            statusStrip.Refresh();
        }
    }
}

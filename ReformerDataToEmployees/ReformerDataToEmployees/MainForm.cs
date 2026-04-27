using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ReformerDataToEmployees
{
    public partial class MainForm : Form
    {
        // Пути относительно рабочего каталога приложения (bin/Debug или bin/Release)
        private const string XsltPath      = "Employees.xslt";
        private const string Data1Path     = "Data1.xml";
        private const string Data2Path     = "Data2.xml";
        private const string EmployeesPath = "Employees.xml";

        private static readonly string[] MonthOrder =
        {
            "january", "february", "march", "april", "may", "june",
            "july", "august", "september", "october", "november", "december"
        };

        private readonly DataProcessor _processor = new DataProcessor(XsltPath);

        public MainForm()
        {
            InitializeComponent();
            cmbMonth.Items.AddRange(MonthOrder);
            cmbMonth.SelectedIndex = 0;
        }

        // ─── Свойство: какой файл выбран ──────────────────────────────────────
        private string SelectedDataPath => rbData1.Checked ? Data1Path : Data2Path;

        // ─── Обработчики кнопок ───────────────────────────────────────────────

        private void btnRun_Click(object sender, EventArgs e)
        {
            RunProcessing();
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (!ValidateAddForm()) return;

            try
            {
                decimal amount = AmountParser.Parse(txtAmount.Text);
                _processor.AddItem(Data1Path,
                    txtName.Text.Trim(),
                    txtSurname.Text.Trim(),
                    amount,
                    cmbMonth.Text);

                // После добавления — пересчитываем всё (пункты 1–4 задания)
                RunProcessing();
            }
            catch (Exception ex)
            {
                ShowError("Ошибка при добавлении записи", ex);
            }
        }

        private void rbData_CheckedChanged(object sender, EventArgs e)
        {
            // Панель добавления записей доступна только для Data1
            pnlAddItem.Visible = rbData1.Checked;
        }

        // ─── Основная логика ──────────────────────────────────────────────────

        private void RunProcessing()
        {
            try
            {
                btnRun.Enabled = false;
                lblStatus.Text = "Обработка…";
                lblStatus.ForeColor = Color.DarkOrange;

                // 1. XSLT-преобразование: Data*.xml → Employees.xml
                _processor.Transform(SelectedDataPath, EmployeesPath);

                // 2. Загружаем результат XSLT
                var employees = _processor.LoadEmployees(EmployeesPath);

                // 3. Дописываем атрибут total в каждый Employee и сохраняем
                _processor.SaveEmployees(employees, EmployeesPath);

                // 4. Дописываем total в Pay элемент Data1.xml (только для Data1)
                if (rbData1.Checked)
                    _processor.UpdatePayTotal(Data1Path, employees);

                // 5. Отображаем данные
                ShowData(employees);

                lblStatus.Text = "Готово.";
                lblStatus.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Ошибка.";
                lblStatus.ForeColor = Color.DarkRed;
                ShowError("Ошибка обработки", ex);
            }
            finally
            {
                btnRun.Enabled = true;
            }
        }

        // ─── Отображение данных в DataGridView ────────────────────────────────

        private void ShowData(List<Employee> employees)
        {
            // Определяем уникальные месяцы в порядке календаря
            var months = employees
                .SelectMany(e => e.Payments)
                .Select(p => p.Month.ToLower())
                .Distinct()
                .OrderBy(m =>
                {
                    int idx = Array.IndexOf(MonthOrder, m);
                    return idx < 0 ? 99 : idx;
                })
                .ToList();

            // Строим столбцы динамически
            dgv.Columns.Clear();
            AddColumn("colName",    "Имя",     100);
            AddColumn("colSurname", "Фамилия", 120);

            foreach (var month in months)
            {
                string header = char.ToUpper(month[0]) + month.Substring(1);
                AddColumn("col_" + month, header, 100, DataGridViewContentAlignment.MiddleRight);
            }

            AddColumn("colTotal", "Итого", 110, DataGridViewContentAlignment.MiddleRight);

            // Заполняем строки
            dgv.Rows.Clear();
            foreach (var emp in employees)
            {
                var vals = new List<object> { emp.Name, emp.Surname };

                foreach (var month in months)
                {
                    decimal s = emp.Payments
                        .Where(p => p.Month.ToLower() == month)
                        .Sum(p => p.Amount);
                    vals.Add(s > 0 ? (object)s.ToString("F2") : "—");
                }

                vals.Add(emp.Total.ToString("F2"));
                dgv.Rows.Add(vals.ToArray());
            }

            // Итоговая строка по месяцам
            var parts = months.Select(m =>
            {
                decimal s = employees.SelectMany(e => e.Payments)
                    .Where(p => p.Month.ToLower() == m)
                    .Sum(p => p.Amount);
                string header = char.ToUpper(m[0]) + m.Substring(1);
                return $"{header}: {s:F2}";
            });

            decimal grandTotal = employees.SelectMany(e => e.Payments).Sum(p => p.Amount);
            lblSummary.Text = "Итого по месяцам:  " +
                              string.Join("   |   ", parts) +
                              $"   |   Всего: {grandTotal:F2}";
        }

        private void AddColumn(string name, string header, int width,
            DataGridViewContentAlignment align = DataGridViewContentAlignment.MiddleLeft)
        {
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name             = name,
                HeaderText       = header,
                Width            = width,
                DefaultCellStyle = { Alignment = align },
                SortMode         = DataGridViewColumnSortMode.NotSortable
            });
        }

        // ─── Валидация формы добавления ───────────────────────────────────────

        private bool ValidateAddForm()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                ShowWarning("Введите имя.");
                txtName.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtSurname.Text))
            {
                ShowWarning("Введите фамилию.");
                txtSurname.Focus();
                return false;
            }
            try
            {
                AmountParser.Parse(txtAmount.Text);
            }
            catch
            {
                ShowWarning("Некорректная сумма. Используйте точку или запятую как разделитель.");
                txtAmount.Focus();
                return false;
            }
            return true;
        }

        // ─── Вспомогательные методы ───────────────────────────────────────────

        private static void ShowError(string title, Exception ex)
            => MessageBox.Show(ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);

        private static void ShowWarning(string message)
            => MessageBox.Show(message, "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}

using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using StudentRegistration.Controls;
using StudentRegistration.Models;
using StudentRegistration.Services;

namespace StudentRegistration;

public sealed class StudentRegistrationForm : Form
{
    private readonly RegistrationStore _store = new();
    private readonly BindingSource _recordsBinding = new();
    private readonly TabControl _tabs = new();
    private readonly TabPage _recordsTab = new("Saved Records");
    private readonly TextBox _fullName = new();
    private readonly TextBox _fatherName = new();
    private readonly TextBox _email = new();
    private readonly TextBox _phone = new();
    private readonly TextBox _address = new();
    private readonly TextBox _city = new();
    private readonly DateTimePicker _dateOfBirth = new();
    private readonly DateTimePicker _admissionDate = new();
    private readonly RadioButton _male = new();
    private readonly RadioButton _female = new();
    private readonly RadioButton _other = new();
    private readonly ComboBox _grade = new();
    private readonly ComboBox _section = new();
    private readonly CheckedListBox _subjects = new();
    private readonly CheckBox _terms = new();
    private readonly DataGridView _recordsGrid = new();
    private readonly Label _recordsCount = new();

    public StudentRegistrationForm()
    {
        Text = "Student Registration";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1120, 860);
        MinimumSize = new Size(1000, 800);
        BackColor = Color.FromArgb(241, 245, 249);
        Font = new Font("Segoe UI", 10F);
        BuildLayout();
        RefreshRecords();
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = BackColor
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));

        var header = new GradientHeader { Dock = DockStyle.Fill };
        root.Controls.Add(header, 0, 0);

        _tabs.Dock = DockStyle.Fill;
        _tabs.Margin = new Padding(16);
        _tabs.Font = new Font("Segoe UI", 10F);
        var registrationTab = new TabPage("New Registration") { BackColor = BackColor };
        _recordsTab.BackColor = BackColor;
        _tabs.TabPages.Add(registrationTab);
        _tabs.TabPages.Add(_recordsTab);
        root.Controls.Add(_tabs, 0, 1);

        var footer = new Label
        {
            Dock = DockStyle.Fill,
            Text = "Records are stored locally on this computer.",
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(100, 116, 139),
            Padding = new Padding(18, 0, 0, 0),
            Font = new Font("Segoe UI", 9F)
        };
        root.Controls.Add(footer, 0, 2);
        Controls.Add(root);

        registrationTab.Controls.Add(BuildRegistrationCard());
        _recordsTab.Controls.Add(BuildRecordsCard());
    }

    private Control BuildRegistrationCard()
    {
        var card = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(20),
            Padding = new Padding(24),
            BackColor = Color.White
        };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 10,
            BackColor = Color.White
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        for (var row = 0; row < 5; row++)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        }
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        card.Controls.Add(layout);

        var title = new Label
        {
            Text = "Personal & academic details",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        layout.Controls.Add(title, 0, 0);
        layout.SetColumnSpan(title, 4);

        _fullName.MaxLength = 100;
        _fatherName.MaxLength = 100;
        _email.MaxLength = 120;
        _phone.MaxLength = 20;
        _city.MaxLength = 80;
        _address.MaxLength = 500;
        _address.Multiline = true;
        _address.AcceptsReturn = true;
        _address.ScrollBars = ScrollBars.Vertical;

        _dateOfBirth.Format = DateTimePickerFormat.Short;
        _dateOfBirth.MaxDate = DateTime.Today;
        _dateOfBirth.Value = DateTime.Today.AddYears(-15);
        _admissionDate.Format = DateTimePickerFormat.Short;
        _admissionDate.Value = DateTime.Today;

        _male.Text = "Male";
        _female.Text = "Female";
        _other.Text = "Other";
        foreach (var radio in new[] { _male, _female, _other })
        {
            radio.AutoSize = true;
            radio.ForeColor = Color.FromArgb(51, 65, 85);
            radio.Margin = new Padding(3, 8, 12, 3);
        }
        var genderPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false
        };
        genderPanel.Controls.Add(_male);
        genderPanel.Controls.Add(_female);
        genderPanel.Controls.Add(_other);

        _grade.DropDownStyle = ComboBoxStyle.DropDownList;
        _grade.Items.AddRange(new object[]
        {
            "Class 1", "Class 2", "Class 3", "Class 4", "Class 5", "Class 6",
            "Class 7", "Class 8", "Class 9", "Class 10", "Class 11", "Class 12",
            "Matric", "Intermediate", "Bachelor", "Master"
        });
        _grade.SelectedIndex = 0;
        _section.DropDownStyle = ComboBoxStyle.DropDownList;
        _section.Items.AddRange(new object[] { "A", "B", "C", "D", "E" });
        _section.SelectedIndex = 0;

        _subjects.CheckOnClick = true;
        _subjects.IntegralHeight = false;
        _subjects.BorderStyle = BorderStyle.FixedSingle;
        _subjects.Items.AddRange(new object[]
        {
            "Mathematics", "Science", "English", "Computer Science",
            "Physics", "Chemistry", "Biology"
        });

        _terms.AutoSize = true;
        _terms.Text = "I confirm that the information provided is correct.";
        _terms.ForeColor = Color.FromArgb(51, 65, 85);
        _terms.Cursor = Cursors.Hand;

        AddField(layout, 1, 0, "Full name *", _fullName);
        AddField(layout, 1, 2, "Father's name *", _fatherName);
        AddField(layout, 2, 0, "Email *", _email);
        AddField(layout, 2, 2, "Phone *", _phone);
        AddField(layout, 3, 0, "Date of birth *", _dateOfBirth);
        AddField(layout, 3, 2, "Gender *", genderPanel, true);
        AddField(layout, 4, 0, "Grade *", _grade);
        AddField(layout, 4, 2, "Section *", _section);
        AddField(layout, 5, 0, "City *", _city);
        AddField(layout, 5, 2, "Admission date *", _admissionDate);
        AddField(layout, 6, 0, "Address *", _address, true);
        layout.SetColumnSpan(_address, 3);
        AddField(layout, 7, 0, "Subjects *", _subjects, true);
        layout.SetColumnSpan(_subjects, 3);

        layout.Controls.Add(_terms, 1, 8);
        layout.SetColumnSpan(_terms, 3);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight
        };
        var registerButton = new RoundedButton("Register student", Color.FromArgb(15, 118, 110))
        {
            Size = new Size(170, 38),
            Margin = new Padding(0, 4, 10, 4)
        };
        var clearButton = new RoundedButton("Clear", Color.FromArgb(100, 116, 139))
        {
            Size = new Size(110, 38),
            Margin = new Padding(0, 4, 10, 4)
        };
        var viewRecordsButton = new RoundedButton("View records", Color.FromArgb(79, 70, 229))
        {
            Size = new Size(140, 38),
            Margin = new Padding(0, 4, 10, 4)
        };
        registerButton.Click += RegisterButton_Click;
        clearButton.Click += (_, _) => ClearForm();
        viewRecordsButton.Click += (_, _) =>
        {
            _tabs.SelectedTab = _recordsTab;
            RefreshRecords();
        };
        buttons.Controls.Add(registerButton);
        buttons.Controls.Add(clearButton);
        buttons.Controls.Add(viewRecordsButton);
        layout.Controls.Add(buttons, 0, 9);
        layout.SetColumnSpan(buttons, 4);

        return card;
    }

    private Control BuildRecordsCard()
    {
        var card = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(20),
            Padding = new Padding(16),
            BackColor = Color.White
        };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.White
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var header = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false
        };
        var title = new Label
        {
            Text = "Saved registrations",
            AutoSize = false,
            Size = new Size(230, 36),
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59)
        };
        _recordsCount.AutoSize = false;
        _recordsCount.Size = new Size(110, 36);
        _recordsCount.TextAlign = ContentAlignment.MiddleLeft;
        _recordsCount.ForeColor = Color.FromArgb(100, 116, 139);
        var refreshButton = new RoundedButton("Refresh", Color.FromArgb(79, 70, 229))
        {
            Size = new Size(110, 34),
            Margin = new Padding(0, 4, 8, 4)
        };
        var exportButton = new RoundedButton("Export CSV", Color.FromArgb(15, 118, 110))
        {
            Size = new Size(130, 34),
            Margin = new Padding(0, 4, 8, 4)
        };
        refreshButton.Click += (_, _) => RefreshRecords();
        exportButton.Click += ExportButton_Click;
        header.Controls.Add(title);
        header.Controls.Add(_recordsCount);
        header.Controls.Add(refreshButton);
        header.Controls.Add(exportButton);
        layout.Controls.Add(header, 0, 0);

        _recordsGrid.Dock = DockStyle.Fill;
        _recordsGrid.Margin = new Padding(0, 12, 0, 0);
        _recordsGrid.AutoGenerateColumns = true;
        _recordsGrid.ReadOnly = true;
        _recordsGrid.AllowUserToAddRows = false;
        _recordsGrid.AllowUserToDeleteRows = false;
        _recordsGrid.RowHeadersVisible = false;
        _recordsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _recordsGrid.MultiSelect = false;
        _recordsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _recordsGrid.BackgroundColor = Color.White;
        _recordsGrid.BorderStyle = BorderStyle.None;
        _recordsGrid.EnableHeadersVisualStyles = false;
        _recordsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(79, 70, 229);
        _recordsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        _recordsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _recordsGrid.DefaultCellStyle.BackColor = Color.White;
        _recordsGrid.DefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
        _recordsGrid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        _recordsGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        _recordsGrid.RowTemplate.Height = 34;
        _recordsGrid.DataSource = _recordsBinding;
        layout.Controls.Add(_recordsGrid, 0, 1);

        card.Controls.Add(layout);
        return card;
    }

    private static void AddField(
        TableLayoutPanel layout,
        int row,
        int column,
        string text,
        Control control,
        bool fill = false)
    {
        layout.Controls.Add(CreateLabel(text), column, row);
        control.Font = new Font("Segoe UI", 10F);
        if (fill)
        {
            control.Dock = DockStyle.Fill;
            control.Margin = new Padding(3, 4, 12, 4);
        }
        else
        {
            control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            control.Height = 32;
            control.Margin = new Padding(3, 6, 12, 6);
        }
        layout.Controls.Add(control, column + 1, row);
    }

    private static Label CreateLabel(string text) => new()
    {
        Text = text,
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft,
        ForeColor = Color.FromArgb(51, 65, 85),
        Font = new Font("Segoe UI", 10F),
        Margin = new Padding(3, 0, 3, 0)
    };

    private void RegisterButton_Click(object? sender, EventArgs e)
    {
        void Error(string message, Control control)
        {
            MessageBox.Show(this, message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
        }

        var fullName = _fullName.Text.Trim();
        var fatherName = _fatherName.Text.Trim();
        var email = _email.Text.Trim();
        var phone = _phone.Text.Trim();
        var address = _address.Text.Trim();
        var city = _city.Text.Trim();

        if (fullName.Length < 3)
        {
            Error("Please enter the student's full name.", _fullName);
            return;
        }
        if (fatherName.Length < 3)
        {
            Error("Please enter the father's name.", _fatherName);
            return;
        }
        try
        {
            _ = new MailAddress(email);
        }
        catch (FormatException)
        {
            Error("Please enter a valid email address.", _email);
            return;
        }
        if (!Regex.IsMatch(phone, @"^\+?[0-9\s-]{10,16}$"))
        {
            Error("Please enter a valid phone number.", _phone);
            return;
        }
        if (_dateOfBirth.Value.Date >= DateTime.Today)
        {
            Error("Date of birth must be before today.", _dateOfBirth);
            return;
        }
        var gender = _male.Checked ? "Male" : _female.Checked ? "Female" : _other.Checked ? "Other" : null;
        if (gender is null)
        {
            Error("Please select a gender.", _male);
            return;
        }
        if (string.IsNullOrWhiteSpace(address))
        {
            Error("Please enter the address.", _address);
            return;
        }
        if (string.IsNullOrWhiteSpace(city))
        {
            Error("Please enter the city.", _city);
            return;
        }
        var selectedSubjects = _subjects.CheckedItems.Cast<string>().ToArray();
        if (selectedSubjects.Length == 0)
        {
            Error("Please select at least one subject.", _subjects);
            return;
        }
        if (!_terms.Checked)
        {
            Error("Please confirm that the information is correct.", _terms);
            return;
        }

        var registration = new StudentRecord
        {
            RegistrationId = $"STU-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            FullName = fullName,
            FatherName = fatherName,
            Email = email,
            Phone = phone,
            DateOfBirth = _dateOfBirth.Value.Date,
            Gender = gender,
            Grade = _grade.SelectedItem?.ToString() ?? string.Empty,
            Section = _section.SelectedItem?.ToString() ?? string.Empty,
            Address = address,
            City = city,
            AdmissionDate = _admissionDate.Value.Date,
            Subjects = string.Join("; ", selectedSubjects),
            AcceptedTerms = _terms.Checked,
            CreatedAt = DateTime.Now
        };

        try
        {
            _store.Add(registration);
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, "Could not save the registration: " + ex.Message, "Storage error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        RefreshRecords();
        ClearForm();
        _tabs.SelectedTab = _recordsTab;
        MessageBox.Show(this, $"Registration saved successfully.\nID: {registration.RegistrationId}",
            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ClearForm()
    {
        _fullName.Clear();
        _fatherName.Clear();
        _email.Clear();
        _phone.Clear();
        _address.Clear();
        _city.Clear();
        _dateOfBirth.Value = DateTime.Today.AddYears(-15);
        _admissionDate.Value = DateTime.Today;
        _male.Checked = false;
        _female.Checked = false;
        _other.Checked = false;
        _grade.SelectedIndex = 0;
        _section.SelectedIndex = 0;
        for (var index = 0; index < _subjects.Items.Count; index++)
        {
            _subjects.SetItemChecked(index, false);
        }
        _terms.Checked = false;
        _fullName.Focus();
    }

    private void RefreshRecords()
    {
        try
        {
            var records = _store.Load().OrderByDescending(record => record.CreatedAt).ToList();
            _recordsBinding.DataSource = records;
            _recordsCount.Text = $"{records.Count} record{(records.Count == 1 ? string.Empty : "s")}";
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, "Could not load records: " + ex.Message, "Storage error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ExportButton_Click(object? sender, EventArgs e)
    {
        try
        {
            var records = _store.Load();
            if (records.Count == 0)
            {
                MessageBox.Show(this, "There are no records to export.", "Export CSV",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = "student-registrations.csv",
                DefaultExt = "csv"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            _store.ExportCsv(dialog.FileName, records);
            MessageBox.Show(this, "Records exported successfully.", "Export CSV",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, "Could not export records: " + ex.Message, "Export error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

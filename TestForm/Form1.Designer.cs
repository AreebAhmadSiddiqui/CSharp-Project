namespace TestForm;

using System;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

partial class Form1
{
    private string connectionString = "Data Source=localdata.db";
    private List<Label> labelList;
    private List<TextBox> textBoxList;
    private DateTimePicker dobPicker;
    private ComboBox deptComboBox, courseComboBox;
    private System.ComponentModel.IContainer components = null;

    private Dictionary<string, List<string>> courseList = new Dictionary<string, List<string>>();
    // {
    //     { "CSE", new List<string> { "Data Structures", "Operating Systems", "Machine Learning" } },
    //     { "ECE", new List<string> { "Digital Electronics", "Signal Processing", "Microcontrollers" } },
    //     { "EEE", new List<string> { "Power Systems", "Electrical Machines", "Control Systems" } }
    // };

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void ClearItems()
    {
        foreach (var textBox in textBoxList) textBox.Text = "";

        dobPicker.Value = DateTime.Now;
        ClearComboBox();
    }
    private void ClearComboBox()
    {
        courseComboBox.Items.Clear();
        courseComboBox.Text = "";
        deptComboBox.Text = "";
    }

    private int IsNull(List<TextBox> txtBoxList)
    {

        for (int i = 0; i < txtBoxList.Count; i++)
        {
            if (txtBoxList[i].Text.Trim().Length == 0) return i;
        }
        return -1;
    }
    private void AddField(string labelTxt, int top, int width = 200)
    {
        Label label = new Label() { Text = labelTxt, Left = 10, Top = top, Width = 120 };
        string txt = labelTxt.ToLower();
        if (txt == "department:")
        {

            deptComboBox = new ComboBox { Location = new Point(130, top), Width = width };
            deptComboBox.Items.AddRange(courseList.Keys.ToArray());
            deptComboBox.SelectedIndexChanged += (sender, e) =>
            {
                string dept = deptComboBox.SelectedItem.ToString();
                courseComboBox.Items.Clear();
                courseComboBox.Items.AddRange(courseList[dept].ToArray());
            };

            this.Controls.Add(deptComboBox);
        }
        else if (txt == "course:")
        {
            courseComboBox = new ComboBox { Location = new Point(130, top), Width = width };
            this.Controls.Add(courseComboBox);
        }
        else if (txt == "date of birth:")
        {
            dobPicker = new DateTimePicker() { Left = 130, Top = top, Width = width, Format = DateTimePickerFormat.Short};
            this.Controls.Add(dobPicker);
        }
        else
        {
            TextBox txtBox = new TextBox() { Left = 130, Top = top, Width = width };
            textBoxList.Add(txtBox);
        }
        labelList.Add(label);
    }

    private void AddFormComponents()
    {
        AddField("First Name:", 20);
        AddField("Last Name:", 60);
        AddField("Email:", 100);
        AddField("Phone:", 140);
        AddField("Address:", 180, 200);
        AddField("Date of Birth:", 220);
        AddField("Department:", 260);
        AddField("Course:", 300, 200);

        Button submitButton = new Button() { Text = "Submit", Location = new Point(50, 340), Size = new Size(150, 40) };

        submitButton.Click += SubmitButton_Click;

        this.Controls.AddRange(labelList.ToArray());
        this.Controls.AddRange(textBoxList.ToArray());
        this.Controls.Add(submitButton);
    }
    private void GetDropDownValues()
    {
        // List<string> departments = new List<string>();
        // List<string> courses =new List<string>();

        try
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string query =
                @"select departmentName,courseName
                from Department d
                join course c
                on d.departmentId=c.departmentId;";
                using var command = new SqliteCommand(query, connection);

                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    var deptName = reader.GetString(0);
                    var courseName = reader.GetString(1);
                    // MessageBox.Show(deptName, "Success");
                    System.Console.WriteLine(deptName + " " + courseName);

                    if (!courseList.ContainsKey(deptName))
                    {
                        courseList.Add(deptName, new List<string>());
                    }
                    courseList[deptName].Add(courseName);
                }

                connection.Close();
            }
            // string result = String.Join(", ", departments);
            // MessageBox.Show(result, "Success");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Exception");
        }
    }
    private void InitializeComponent()
    {

        this.Text = "Student Enrollment Portal";
        this.Width = 1024;
        this.Height = 720;

        labelList = new List<Label>();
        textBoxList = new List<TextBox>();

        GetDropDownValues();

        AddFormComponents();

    }

    private void SubmitButton_Click(object sender, EventArgs e)
    {
        int idx = IsNull(textBoxList);
        if (idx != -1)
        {
            MessageBox.Show($"{labelList[idx].Text.Trim()} can't be empty");
            return;
        }

        // Get the data from the form fields
        string fname = textBoxList[0].Text.Trim();
        string lname = textBoxList[1].Text.Trim();
        string email = textBoxList[2].Text.Trim();
        string phone = textBoxList[3].Text.Trim();
        string address = textBoxList[4].Text.Trim();
        string dob = dobPicker.Value.ToShortDateString();

        try
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Student (
                studentId INTEGER PRIMARY KEY AUTOINCREMENT,
                firstName TEXT,
                lastName TEXT,
                email TEXT UNIQUE,
                phone TEXT,
                address TEXT,
                dob TEXT,
                enrollmentDate DATE DEFAULT (datetime('now','localtime'))
                );";
                command.ExecuteNonQuery();

                command.CommandText = "INSERT INTO Student (firstName,lastName,email,phone,address,dob) VALUES ($fname,$lname,$email,$phone,$address,$dob);";
                command.Parameters.AddWithValue("$fname", fname);
                command.Parameters.AddWithValue("$lname", lname);
                command.Parameters.AddWithValue("$email", email);
                command.Parameters.AddWithValue("$phone", phone);
                command.Parameters.AddWithValue("$address", address);
                command.Parameters.AddWithValue("$dob", dob);
                command.ExecuteNonQuery();

                connection.Close();

                ClearItems();
                MessageBox.Show($"Welcome! {fname} {lname} ", "Success!!");
            }
        }
        catch (SqliteException sq)
        {
            string msg = sq.Message;
            if (msg.ToLower().Contains("unique")) MessageBox.Show("Email Already Exists","Error");
            else MessageBox.Show(msg, "SQL Exception");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Exception");
        }
    }

    #endregion
}






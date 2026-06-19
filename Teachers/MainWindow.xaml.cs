using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Text.RegularExpressions;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;
using Teachers.Data;
using Teachers.Models;
using PdfSharp.Pdf;
using PdfSharp.Drawing;
using Microsoft.Win32;

namespace Teachers
{
    public partial class MainWindow : Window
    {
        public bool IsGuest { get; set; }
        private Teacher selectedTeacher;
        private Subject selectedSubject;

        private Database db = new Database(); // один экземпляр для всего окна

        public MainWindow()
        {
            InitializeComponent();
            StatusComboBox.SelectedIndex = 0;
            db.Initialize(); 
            LoadTeachers();
            LoadSubjects();
            LoadLessons();
            LoadAttendance();
            LoadTeachersToComboBox();
            LoadSubjectsToComboBox();
            LoadLessonsToComboBox();

        }

        #region Авторизация
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (IsGuest)
            {
                DisableEditing();
            }
        }
        private void DisableEditing()
        {
            TeacherNameBox.IsEnabled = false;
            AddTeacherButton.IsEnabled = false;
            UpdateTeacherButton.IsEnabled = false;
            DeleteTeacherButton.IsEnabled = false;
            SubjectNameBox.IsEnabled = false;
            AddSubjectButton.IsEnabled = false;
            UpdateSubjectButton.IsEnabled = false;
            DeleteSubjectButton.IsEnabled = false;
            AddLessonButton.IsEnabled = false;
            AddAttendanceButton.IsEnabled = false;  
            LoadStatsButton.IsEnabled = false;
            ExportPdf.IsEnabled = false;
            TeacherComboBox.IsEnabled = false;
            SubjectComboBox.IsEnabled = false;
            TimeBox.IsEnabled = false;
            DatePicker.IsEnabled = false;
            StatusComboBox.IsEnabled = false;
            LessonComboBox.IsEnabled = false;   
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }
        #endregion

        #region Преподаватели
        private void AddTeacher_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TeacherNameBox.Text))
            {
                MessageBox.Show("Введите ФИО");
                return;
            }
            db.AddTeacher(TeacherNameBox.Text);
            TeacherNameBox.Clear();
            LoadTeachers();
            LoadTeachersToComboBox();
        }

        private void UpdateTeacher_Click(object sender, RoutedEventArgs e)
        {
            if (selectedTeacher == null)
            {
                MessageBox.Show("Выберите преподавателя");
                return;
            }

            if (string.IsNullOrWhiteSpace(TeacherNameBox.Text))
            {
                MessageBox.Show("Введите ФИО");
                return;
            }

            db.UpdateTeacher(selectedTeacher.Id, TeacherNameBox.Text);
            TeacherNameBox.Clear();
            LoadTeachers();
            LoadTeachersToComboBox();
        }

        private void DeleteTeacher_Click(object sender, RoutedEventArgs e)
        {
            if (selectedTeacher != null)
            {
                db.DeleteTeacher(selectedTeacher.Id);
                TeacherNameBox.Clear();
                LoadTeachers();
                LoadTeachersToComboBox();
            }
            if (!db.DeleteTeacher(selectedTeacher.Id))
            {
                MessageBox.Show(
                    "Нельзя удалить преподавателя, так как он используется в занятиях",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }
        }

        private void TeachersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TeachersGrid.SelectedItem is Teacher teacher)
            {
                selectedTeacher = teacher;
                TeacherNameBox.Text = teacher.Name;
            }
        }
        private void LoadTeachers()
        {
            TeachersGrid.ItemsSource = db.GetTeachers();
        }
        private void LoadTeachers_Click(object sender, RoutedEventArgs e)
        {
            LoadTeachers();
        }
        private void TeacherNameBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[а-яА-ЯёЁ\s-]+$");
        }
        #endregion

        #region Предмет
        private void AddSubject_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SubjectNameBox.Text))
            {
                MessageBox.Show("Введите предмет");
                return;
            }

            db.AddSubject(SubjectNameBox.Text);
            SubjectNameBox.Clear();
            LoadSubjects();
            LoadSubjectsToComboBox();
        }
        private void UpdateSubject_Click(object sender, RoutedEventArgs e)
        {
            if (selectedSubject == null)
            {
                MessageBox.Show("Выберите предмет");
                return;
            }

            if (string.IsNullOrWhiteSpace(SubjectNameBox.Text))
            {
                MessageBox.Show("Введите предмет");
                return;
            }

            db.UpdateSubject(selectedSubject.Id, SubjectNameBox.Text);
            SubjectNameBox.Clear();
            LoadSubjects();
            LoadSubjectsToComboBox();
        }

        private void SubjectsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SubjectsGrid.SelectedItem is Subject subject)
            {
                selectedSubject = subject;
                SubjectNameBox.Text = subject.Name;
            }
        }
        private void DeleteSubject_Click(object sender, RoutedEventArgs e)
        {
            if (selectedSubject != null)
            {
                db.DeleteSubject(selectedSubject.Id);
                SubjectNameBox.Clear();
                LoadSubjects();
                LoadSubjectsToComboBox();
            }
            if (!db.DeleteSubject(selectedSubject.Id))
            {
                MessageBox.Show(
                    "Нельзя удалить предмет, так как он используется в занятиях", "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }
        }
        private void LoadSubjects()
        {
            SubjectsGrid.ItemsSource = db.GetSubjects();
        }
        private void LoadSubjects_Click(object sender, RoutedEventArgs e)
        {
            LoadSubjects();
        }
        private void SubjectNameBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[а-яА-ЯёЁ\s-]+$");
        }
        #endregion

        #region Занятия
        private void AddLesson_Click(object sender, RoutedEventArgs e)
        {
            var teacher = TeacherComboBox.SelectedItem as Teacher;
            var subject = SubjectComboBox.SelectedItem as Subject;
            if (teacher == null || DatePicker.SelectedDate == null || subject == null)
            {
                MessageBox.Show("заполните все поля");
                return;
            }

            DateTime date = DatePicker.SelectedDate.Value;

            if (!TimeSpan.TryParse(TimeBox.Text, out TimeSpan time))
            {
                MessageBox.Show("Введите время в формате ЧЧ:ММ");
                return;
            }

            if (time.Hours > 23 || time.Minutes > 59)
            {
                MessageBox.Show("Некорректное время");
                return;
            }

            DateTime fullDateTime = date.Date + time;

            var lesson = new Lesson
            {
                TeacherId = teacher.Id,
                SubjectId = subject.Id,
                DateTime = fullDateTime
            };

            db.AddLesson(lesson);

            // очистка полей после добавления
            TeacherNameBox.Clear();
            SubjectNameBox.Clear();
            TimeBox.Clear();
            DatePicker.SelectedDate = null;
            LoadLessons();
            LoadLessonsToComboBox();
        }

        private void LoadLessons()
        {
            LessonsGrid.ItemsSource = db.GetLessons();
        }
        private bool isUpdatingTime = false;

        private void TimeBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            //разрешаю только цифры
            e.Handled = !char.IsDigit(e.Text, 0);
        }

        private void TimeBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (isUpdatingTime)
                return;

            isUpdatingTime = true;
            string text = TimeBox.Text.Replace(":", "");
            //только 4 цифры максимум
            if (text.Length > 4)
                text = text.Substring(0, 4);

            //автоматическое добавление :
            if (text.Length >= 3)
                text = text.Insert(2, ":");
            TimeBox.Text = text;
            TimeBox.CaretIndex = TimeBox.Text.Length;
            isUpdatingTime = false;
        }

        private void DatePicker_Loaded(object sender, RoutedEventArgs e)
        {
            DatePicker datePicker = sender as DatePicker;
            var textBox = (DatePickerTextBox)
                datePicker.Template.FindName("PART_TextBox", datePicker);
            if (textBox != null)
            {
                textBox.IsReadOnly = true;
                textBox.Focusable = false;
            }
        }
        private void DatePicker_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true;
        }
        #endregion

        #region Посещаемость
        private void AddAttendance_Click(object sender, RoutedEventArgs e)
        {
            if (LessonComboBox.SelectedItem == null || StatusComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите занятие и статус");
                return;
            }

            int lessonId = (int)LessonComboBox.SelectedValue;
            string status = (StatusComboBox.SelectedItem as ComboBoxItem).Content.ToString();

            db.AddAttendance(new Attendance
            {
                LessonId = lessonId,
                Status = status
            });

            LoadAttendance();
        }

        private void LoadAttendance()
        {
            AttendanceGrid.ItemsSource = db.GetAttendance();
        }
        #endregion

        #region Комбо-боксы
        private void LoadTeachersToComboBox()
        {
            Database db = new Database();
            var teachers = db.GetTeachers();
            TeacherComboBox.ItemsSource = teachers;
        }
        private void LoadLessonsToComboBox()
        {
            Database db = new Database();
            var lessons = db.GetLessons();
            LessonComboBox.ItemsSource = lessons;
        }
        private void LoadSubjectsToComboBox()
        {
            Database db = new Database();
            var subjects = db.GetSubjects();
            SubjectComboBox.ItemsSource = subjects;
        }
        #endregion

        #region Статистика
        private void LoadStats_Click(object sender, RoutedEventArgs e)
        {
            StatsGrid.ItemsSource = db.GetAttendanceStats();
        }
        private void ExportPdf_Click(object sender, RoutedEventArgs e)
        {
            if (StatsGrid.ItemsSource == null)
            {
                MessageBox.Show("Сначала загрузите статистику.");
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "PDF файл (*.pdf)|*.pdf",
                FileName = "ОтчетПосещаемости.pdf"
            };

            if (saveFileDialog.ShowDialog() != true)
                return;

            try
            {
                PdfDocument document = new PdfDocument();
                document.Info.Title = "Отчет по посещаемости преподавателей";

                PdfPage page = document.AddPage();
                page.Size = PdfSharp.PageSize.A4;

                XGraphics gfx = XGraphics.FromPdfPage(page);

                XFont titleFont = new XFont("Times New Roman", 16);
                XFont headerFont = new XFont("Times New Roman", 12);
                XFont textFont = new XFont("Times New Roman", 11);

                double y = 40;

                // Заголовок
                gfx.DrawString(
                    "НКЭиВТ",
                    titleFont,
                    XBrushes.Black,
                    new XRect(0, y, page.Width, 30),
                    XStringFormats.TopCenter);

                y += 35;

                gfx.DrawString(
                    "Отчет по посещаемости преподавателей",
                    headerFont,
                    XBrushes.Black,
                    new XRect(0, y, page.Width, 20),
                    XStringFormats.TopCenter);

                y += 35;

                gfx.DrawString(
                    "Дата формирования: " +
                    DateTime.Now.ToString("dd.MM.yyyy HH:mm"),
                    textFont,
                    XBrushes.Black,
                    40,
                    y);

                y += 35;

                // Таблица
                double tableX = 20;
                double rowHeight = 25;

                double colTeacher = 250;
                double colTotal = 65;
                double colMissed = 65;
                double colPresent = 95;
                double colLate = 65;

                double tableWidth =
                    colTeacher +
                    colTotal +
                    colMissed +
                    colPresent +
                    colLate;

                // Заголовок таблицы
                gfx.DrawRectangle(
                    XPens.Black,
                    tableX,
                    y,
                    tableWidth,
                    rowHeight);

                gfx.DrawString(
                    "Преподаватель",
                    headerFont,
                    XBrushes.Black,
                    new XRect(tableX, y, colTeacher, rowHeight),
                    XStringFormats.Center);

                gfx.DrawString(
                    "Всего",
                    headerFont,
                    XBrushes.Black,
                    new XRect(tableX + colTeacher, y, colTotal, rowHeight),
                    XStringFormats.Center);

                gfx.DrawString(
                    "Пропуски",
                    headerFont,
                    XBrushes.Black,
                    new XRect(tableX + colTeacher + colTotal, y, colMissed, rowHeight),
                    XStringFormats.Center);

                gfx.DrawString(
                    "Присутствовал",
                    headerFont,
                    XBrushes.Black,
                    new XRect(tableX + colTeacher + colTotal + colMissed, y, colPresent, rowHeight),
                    XStringFormats.Center);

                gfx.DrawString(
                    "Опоздал",
                    headerFont,
                    XBrushes.Black,
                    new XRect(tableX + colTeacher + colTotal + colMissed + colPresent, y, colLate, rowHeight),
                    XStringFormats.Center);

                y += rowHeight;

                // Данные
                foreach (dynamic row in StatsGrid.ItemsSource)
                {
                    if (y > 760)
                    {
                        page = document.AddPage();
                        gfx = XGraphics.FromPdfPage(page);
                        y = 40;
                    }

                    gfx.DrawRectangle(
                        XPens.Black,
                        tableX,
                        y,
                        tableWidth,
                        rowHeight);

                    // Вертикальные разделители
                    gfx.DrawLine(
                        XPens.Black,
                        tableX + colTeacher,
                        y,
                        tableX + colTeacher,
                        y + rowHeight);

                    gfx.DrawLine(
                        XPens.Black,
                        tableX + colTeacher + colTotal,
                        y,
                        tableX + colTeacher + colTotal,
                        y + rowHeight);

                    gfx.DrawLine(
                        XPens.Black,
                        tableX + colTeacher + colTotal + colMissed,
                        y,
                        tableX + colTeacher + colTotal + colMissed,
                        y + rowHeight);

                    gfx.DrawLine(
                        XPens.Black,
                        tableX + colTeacher + colTotal + colMissed + colPresent,
                        y,
                        tableX + colTeacher + colTotal + colMissed + colPresent,
                        y + rowHeight);

                    gfx.DrawString(
                        row.Teacher?.ToString() ?? "",
                        textFont,
                        XBrushes.Black,
                        new XRect(tableX, y, colTeacher, rowHeight),
                        XStringFormats.CenterLeft);

                    gfx.DrawString(
                        row.Total?.ToString() ?? "",
                        textFont,
                        XBrushes.Black,
                        new XRect(tableX + colTeacher, y, colTotal, rowHeight),
                        XStringFormats.Center);

                    gfx.DrawString(
                        row.Missed?.ToString() ?? "",
                        textFont,
                        XBrushes.Black,
                        new XRect(tableX + colTeacher + colTotal, y, colMissed, rowHeight),
                        XStringFormats.Center);

                    gfx.DrawString(
                        row.Present?.ToString() ?? "",
                        textFont,
                        XBrushes.Black,
                        new XRect(tableX + colTeacher + colTotal + colMissed, y, colPresent, rowHeight),
                        XStringFormats.Center);

                    gfx.DrawString(
                        row.Late?.ToString() ?? "",
                        textFont,
                        XBrushes.Black,
                        new XRect(tableX + colTeacher + colTotal + colMissed + colPresent, y, colLate, rowHeight),
                        XStringFormats.Center);

                    y += rowHeight;
                }

                y += 30;

                gfx.DrawString(
                    "Отчет сформирован автоматически системой учета посещаемости преподавателей.",
                    textFont,
                    XBrushes.Black,
                    40,
                    y);

                document.Save(saveFileDialog.FileName);

                MessageBox.Show(
                    "PDF успешно сохранён!",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
        #endregion
    }
}
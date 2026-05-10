using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;
using Teachers.Data;
using Teachers.Models;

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

            if (!TimeSpan.TryParseExact(TimeBox.Text, @"hh\:mm", null, out TimeSpan time))
            {
                MessageBox.Show("введите время в формате HH:mm (18:35)");
                return;
            }

            // доп защита
            if (time.Hours > 23 || time.Minutes > 59)
            {
                MessageBox.Show("некорректное время");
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
        private void TimeBox_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            e.Handled = !System.Text.RegularExpressions.Regex.IsMatch(e.Text, "[0-9:]");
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
            TeacherComboBox.ItemsSource = db.GetTeachers();
            TeacherComboBox.SelectedIndex = -1;
        }

        private void LoadLessonsToComboBox()
        {
            LessonComboBox.ItemsSource = db.GetLessons();
            LessonComboBox.SelectedIndex = -1;
        }
        private void LoadSubjectsToComboBox()
        {
            SubjectComboBox.ItemsSource = db.GetSubjects();
            SubjectComboBox.SelectedIndex = -1;
        }
        #endregion

        #region Статистика
        private void LoadStats_Click(object sender, RoutedEventArgs e)
        {
            StatsGrid.ItemsSource = db.GetAttendanceStats();
        }
        #endregion

    }
}
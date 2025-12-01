using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace LabProject3.ViewModels
{
    public class AddClassViewModel : INotifyPropertyChanged
    {
        private readonly Action<UniversityClass> _onClassSaved;
        private readonly bool _isEdit;

        public string PageTitle => _isEdit ? "Edit Class" : "Add New Class";
        public string SubmitButtonText => _isEdit ? "Save" : "Add";

        private string _subject;
        public string Subject
        {
            get => _subject;
            set => SetProperty(ref _subject, value);
        }

        private string _groupNumber;
        public string GroupNumber
        {
            get => _groupNumber;
            set => SetProperty(ref _groupNumber, value);
        }

        private string _specialization;
        public string Specialization
        {
            get => _specialization;
            set => SetProperty(ref _specialization, value);
        }

        private string _lecturer;
        public string Lecturer
        {
            get => _lecturer;
            set => SetProperty(ref _lecturer, value);
        }

        private string _courseText;
        public string CourseText
        {
            get => _courseText;
            set => SetProperty(ref _courseText, value);
        }

        private string _scheduleText;
        public string ScheduleText
        {
            get => _scheduleText;
            set => SetProperty(ref _scheduleText, value);
        }

        public ICommand SubmitCommand { get; }
        public ICommand CancelCommand { get; }

       
        public AddClassViewModel(Action<UniversityClass> onClassSaved, UniversityClass classToEdit = null)
        {
            _onClassSaved = onClassSaved ?? throw new ArgumentNullException(nameof(onClassSaved));

            if (classToEdit != null)
            {
                _isEdit = true;
                Subject = classToEdit.Subject;
                GroupNumber = classToEdit.GroupNumber;
                Specialization = classToEdit.Specialization;
                Lecturer = classToEdit.Lecturer;
                CourseText = classToEdit.Course.ToString();
                ScheduleText = string.Join(", ", classToEdit.Schedule ?? new List<string>());
            }
            else
            {
                _isEdit = false;
            }

            SubmitCommand = new Command(async () => await Submit());
            CancelCommand = new Command(async () => await Cancel());
        }

        private async Task Submit()
        {
            if (string.IsNullOrWhiteSpace(Subject) ||
                string.IsNullOrWhiteSpace(GroupNumber) ||
                string.IsNullOrWhiteSpace(Specialization) ||
                string.IsNullOrWhiteSpace(Lecturer) ||
                string.IsNullOrWhiteSpace(CourseText))
            {
                await App.Current.MainPage.DisplayAlert(
                    "Validation error",
                    "Please fill in all required fields.",
                    "OK");
                return;
            }

            if (!int.TryParse(CourseText, out int course))
            {
                await App.Current.MainPage.DisplayAlert(
                    "Validation error",
                    "Course must be a number.",
                    "OK");
                return;
            }

            var schedule = (ScheduleText ?? string.Empty)
                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(d => d.Trim())
                .ToList();

            var uniClass = new UniversityClass(
                Subject,
                schedule,
                GroupNumber,
                Specialization,
                course,
                Lecturer);

            _onClassSaved(uniClass);

            await Application.Current.MainPage.Navigation.PopAsync();
        }

        private async Task Cancel()
        {
            await Application.Current.MainPage.Navigation.PopAsync();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T backingField, T value, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(backingField, value))
                return false;

            backingField = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}


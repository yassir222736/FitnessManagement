using FitnessWPF.Dto;
using FitnessWPF.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;

namespace FitnessWPF
{
    public partial class MainWindow : Window
    {
        private readonly MemberService _memberService;
        private readonly EquipmentService _equipmentService;
        private readonly ReservationService _reservationService;

        private ObservableCollection<MemberDetailDto> _allMembers;
        private ObservableCollection<MemberDetailDto> _filteredMembers;
        private ObservableCollection<EquipmentDto> _equipmentList;
        private ObservableCollection<TimeSlotDto> _timeSlots;


        public MainWindow()
        {
            InitializeComponent();
            _memberService = new MemberService();
            _equipmentService = new EquipmentService();
            _reservationService = new ReservationService();

            _allMembers = new ObservableCollection<MemberDetailDto>();
            _filteredMembers = new ObservableCollection<MemberDetailDto>();
            _equipmentList = new ObservableCollection<EquipmentDto>();
            _timeSlots = new ObservableCollection<TimeSlotDto>();

            MembersListBox.ItemsSource = _filteredMembers;
            EquipmentComboBox.ItemsSource = _equipmentList;
            TimeSlotListBox.ItemsSource = _timeSlots;

            LoadAllMembers();
            LoadAllEquipment();
            InitializeTimeSlots();

            // Beperk datumselectie
            ReservationDate.DisplayDateStart = DateTime.Today;
            ReservationDate.DisplayDateEnd = DateTime.Today.AddDays(7);
            ReservationDate.SelectedDate = DateTime.Today; // Standaardwaarde
            ReservationDate.SelectedDateChanged += ReservationDate_SelectedDateChanged;

        }

        private void InitializeTimeSlots()
        {
            _timeSlots.Clear();
            for (int hour = 8; hour < 22; hour++)
            {
                _timeSlots.Add(new TimeSlotDto
                {
                    TimeSlotId = hour, // TimeSlotId gelijk aan het uur
                    StartTime = hour,
                    EndTime = hour + 1,
                    PartOfDay = GetPartOfDay(hour)
                });
            }
        }

        private string GetPartOfDay(int hour)
        {
            if (hour >= 8 && hour < 12) return "Morning";
            if (hour >= 12 && hour < 18) return "Afternoon";
            return "Evening";
        }

        private async void LoadAllMembers()
        {
            try
            {
                var members = await _memberService.GetAllMembersAsync();
                _allMembers.Clear();
                foreach (var member in members)
                {
                    _allMembers.Add(member);
                }
                FilterMembers("");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fout bij het laden van leden: {ex.Message}");
            }
        }

        private async void LoadAllEquipment()
        {
            try
            {
                var equipment = await _equipmentService.GetAllEquipmentAsync();
                _equipmentList.Clear();
                foreach (var item in equipment)
                {
                    _equipmentList.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fout bij het laden van toestellen: {ex.Message}");
            }
        }

        private void SearchMemberTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = SearchMemberTextBox.Text.ToLower();
            FilterMembers(searchText);
        }

        private void FilterMembers(string searchText)
        {
            _filteredMembers.Clear();
            var filtered = _allMembers.Where(m =>
                m.FirstName.ToLower().Contains(searchText) ||
                m.LastName.ToLower().Contains(searchText));

            foreach (var member in filtered)
            {
                _filteredMembers.Add(member);
            }
        }

        private void MembersListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MembersListBox.SelectedItem is MemberDetailDto selectedMember)
            {
                SelectedMemberName.Text = $"{selectedMember.FirstName} {selectedMember.LastName}";
                SelectedMemberEmail.Text = selectedMember.Email;
                SelectedMemberType.Text = $"Type: {selectedMember.MemberType}";
                SelectedMemberPanel.Visibility = Visibility.Visible;
            }
        }

       

        private void ClearSelections()
        {
            MembersListBox.SelectedItem = null;
            EquipmentComboBox.SelectedItem = null;
            TimeSlotListBox.SelectedItem = null;
        }


        private async void ReserveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedMember = MembersListBox.SelectedItem as MemberDetailDto;
                var selectedEquipment = EquipmentComboBox.SelectedItem as EquipmentDto;
                var selectedDate = ReservationDate.SelectedDate;
                var selectedTimeSlot = TimeSlotListBox.SelectedItem as TimeSlotDto;

                if (selectedMember == null || selectedEquipment == null || !selectedDate.HasValue || selectedTimeSlot == null)
                {
                    MessageBox.Show("Selecteer een lid, toestel, datum en tijdslot.",
                        "Validatie Fout", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var reservationDetail = new ReservationDetailDto
                {
                    EquipmentId = selectedEquipment.EquipmentId,
                    StartTime = selectedTimeSlot.StartTime  // Gebruik StartTime i.p.v. TimeSlotId
                };

                var reservation = new CreateReservationDto
                {
                    MemberId = selectedMember.MemberId,
                    Date = selectedDate.Value,
                    Details = new List<ReservationDetailDto> { reservationDetail }
                };

                var result = await _reservationService.CreateReservationAsync(reservation);
                MessageBox.Show("Reservatie succesvol aangemaakt.",
                    "Succes", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fout", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void ReservationDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateAvailableTimeSlots();
        }


        private void UpdateAvailableTimeSlots()
        {
            var selectedEquipment = EquipmentComboBox.SelectedItem as EquipmentDto;
            var selectedDate = ReservationDate.SelectedDate;

            if (selectedEquipment != null && selectedDate.HasValue)
            {
                try
                {
                    // Instead of calling unavailable endpoint, use existing reservations
                    var filteredSlots = _timeSlots
                        .OrderBy(ts => ts.StartTime)
                        .ToList();
                    TimeSlotListBox.ItemsSource = filteredSlots;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading time slots: {ex.Message}",
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                TimeSlotListBox.ItemsSource = _timeSlots
                    .OrderBy(ts => ts.StartTime)
                    .ToList();
            }
        }
    }
}

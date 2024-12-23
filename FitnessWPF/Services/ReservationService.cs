using FitnessWPF.Dto;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;


namespace FitnessWPF.Services
{

    public class ReservationService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "http://localhost:5062";

        public ReservationService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(BaseUrl);
        }

        public async Task<List<MemberDetailDto>> SearchMembersAsync(string searchTerm)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/fitness/members?search={searchTerm}");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<MemberDetailDto>>();
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Fout bij het zoeken naar leden: {ex.Message}", ex);
            }
        }

        public async Task<MemberDetailDto> GetMemberByIdAsync(int memberId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/fitness/members/{memberId}");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<MemberDetailDto>();
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Fout bij het ophalen van lid: {ex.Message}", ex);
            }
        }

        public async Task<List<EquipmentDto>> GetAllEquipmentAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/fitness/equipment");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<EquipmentDto>>();
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Fout bij het ophalen van apparatuur: {ex.Message}", ex);
            }
        }

        public async Task<ReservationDto> CreateReservationAsync(CreateReservationDto reservation)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/fitness/reservations", reservation);
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    // Verwijder eventuele dubbele error prefixes
                    errorContent = errorContent.Replace("Fout bij het maken van de reservering:", "").Trim();
                    throw new Exception(errorContent);
                }

                return await response.Content.ReadFromJsonAsync<ReservationDto>();
            }
            catch (Exception ex)
            {
                // Voorkom dubbele error messages
                throw new Exception(ex.Message);
            }

        }

        public async Task<List<ReservationDto>> GetReservationsByDateAndEquipmentAsync(DateTime date, int equipmentId)
        {
            try
            {
                var formattedDate = date.ToString("yyyy-MM-dd");
                var response = await _httpClient.GetAsync($"/api/fitness/reservations?date={formattedDate}&equipmentId={equipmentId}");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<ReservationDto>>();
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Fout bij het ophalen van reserveringen: {ex.Message}", ex);
            }
        }

        public async Task<List<TimeSlotDto>> GetAvailableTimeSlotsAsync(DateTime date, int equipmentId)
        {
            try
            {
                var formattedDate = date.ToString("yyyy-MM-dd");
                var response = await _httpClient.GetAsync($"/api/fitness/timeslots/available?date={formattedDate}&equipmentId={equipmentId}");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<TimeSlotDto>>();
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Fout bij het ophalen van beschikbare tijdsloten: {ex.Message}", ex);
            }
        }
    }
}
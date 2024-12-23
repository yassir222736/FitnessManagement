using FitnessWPF.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace FitnessWPF.Services
{
    public class EquipmentService
    {
        private readonly HttpClient _httpClient;

        public EquipmentService()
        {
            _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5062") };
        }

        public async Task<List<EquipmentDto>> GetAllEquipmentAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<EquipmentDto>>("/api/fitness/equipment");
        }

    }
}

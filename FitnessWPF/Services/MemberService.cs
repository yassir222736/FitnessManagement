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
    public class MemberService
    {
        private readonly HttpClient _httpClient;

        public MemberService()
        {
            _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5062") };
        }

        public async Task<List<MemberDetailDto>> GetAllMembersAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<MemberDetailDto>>("/api/fitness/members");
        }

        public async Task<MemberDetailDto> GetMemberByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<MemberDetailDto>($"/api/fitness/members/{id}");
        }
    }
}

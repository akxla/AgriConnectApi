using System;

namespace AgriConnectApi.DTOs.Farmer
{
    public class FarmerResponseDto
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string District { get; set; } = string.Empty;
        
        public DateTime CreatedAtUtc { get; set; }
    }
}
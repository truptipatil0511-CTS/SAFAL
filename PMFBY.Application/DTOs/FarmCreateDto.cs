using System;

namespace PMFBY.Application.DTOs
{
    public class FarmCreateDto
    {
        public Guid FarmerId { get; set; }
        public string SurveyNumber { get; set; } = null!;
        public string? Address { get; set; }
        public decimal? AreaHectares { get; set; }
        public string? CropType { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace IndigoCanvasWebAPI.Models
{
    public class RegisterProjectDto
    {
        public string? CustomerName { get; set; }
        public string? ProjectName { get; set; }
        public string? ProjectValue { get; set; }
        public string? CustomerContactNo { get; set; }
        public string? CustomerEMailId { get; set; }
        public string? IorEorMS { get; set; }
        public string? FreshPainting { get; set; }
        public string? ImageFileName1 { get; set; }
        public string? ImageFileName2 { get; set; }
        public string? ImageFileName3 { get; set; }
        public string? ImageSelected1 { get; set; }
        public string? DepotAd1 { get; set; }
        public string? DepotAd2 { get; set; }
        public string? DepotAd3 { get; set; }

        // Add additional fields as needed
        public string? FileSize { get; set; }
        public string? Resolution { get; set; }
        public string? InSyComments { get; set; }
    }
}

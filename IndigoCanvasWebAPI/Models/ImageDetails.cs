using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace IndigoCanvasWebAPI.Models
{
    public class ImageDetails
    {
        [Required]
        [StringLength(80)]
        public string? ImageFileName { get; set; }

        public string? Path {  get; set; }
    }
}

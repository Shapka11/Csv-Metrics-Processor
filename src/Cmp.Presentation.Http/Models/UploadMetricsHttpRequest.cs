using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Cmp.Presentation.Http.Models;

public sealed class UploadMetricsHttpRequest
{
    [Required]
    public IFormFile File { get; set; }
}
using Core.Concretes.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Concretes.DTOs
{
    public record RefundRequest
    {
        [Required]
        public string Provider { get; init; } = null!;

        [Required, Range(0.01, double.MaxValue)]
        public decimal? Amount { get; init; }

        [Required]
        public string TransactionId { get; init; } = null!;
        public string? Reason { get; init; }
        public Dictionary<string, object>? MetaData { get; init; }
    }
}

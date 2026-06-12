using System;
using System.Collections.Generic;

namespace Jejak_Kopi.Models
{
    public class StatusPesananRequest
    {
        private static readonly string[] _statusOptions =
        {
            "diproses",
            "dikirim",
            "selesai",
            "dibatalkan"
        };

        private readonly object? _selectedStatus;

        public int IdPesanan { get; }
        public string Status { get; private set; } = string.Empty;

        public StatusPesananRequest(int idPesanan, object? selectedStatus)
        {
            IdPesanan = idPesanan;
            _selectedStatus = selectedStatus;
        }

        public static IReadOnlyList<string> GetStatusOptions() => _statusOptions;

        public string? Validate()
        {
            if (IdPesanan <= 0)
                return "ID pesanan tidak valid.";

            Status = _selectedStatus?.ToString()?.Trim().ToLowerInvariant() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(Status))
                return "Pilih status terlebih dahulu.";

            foreach (string allowedStatus in _statusOptions)
            {
                if (string.Equals(Status, allowedStatus, StringComparison.OrdinalIgnoreCase))
                    return null;
            }

            return "Status pesanan tidak valid.";
        }
    }
}

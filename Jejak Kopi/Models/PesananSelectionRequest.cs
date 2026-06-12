using System;

namespace Jejak_Kopi.Models
{
    public class PesananSelectionRequest
    {
        private readonly object? _idValue;

        public bool AdaBarisTerpilih { get; }
        public int IdPesanan { get; private set; }

        public PesananSelectionRequest(bool adaBarisTerpilih, object? idValue)
        {
            AdaBarisTerpilih = adaBarisTerpilih;
            _idValue = idValue;
        }

        public string? Validate()
        {
            if (!AdaBarisTerpilih)
                return "Pilih pesanan terlebih dahulu.";

            try
            {
                IdPesanan = Convert.ToInt32(_idValue);
            }
            catch
            {
                return "Data pesanan yang dipilih tidak valid.";
            }

            return IdPesanan > 0 ? null : "ID pesanan yang dipilih tidak valid.";
        }
    }
}

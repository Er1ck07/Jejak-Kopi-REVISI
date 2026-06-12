using System;
using System.Collections.Generic;

namespace Jejak_Kopi.Models
{
    public class KeranjangSelectionRequest
    {
        private readonly IEnumerable<object?> _itemValues;
        private readonly List<int> _itemTerpilih = new List<int>();

        public IReadOnlyList<int> ItemTerpilih => _itemTerpilih.AsReadOnly();

        public KeranjangSelectionRequest(IEnumerable<object?> itemValues)
        {
            _itemValues = itemValues ?? Array.Empty<object?>();
        }

        public string? Validate()
        {
            _itemTerpilih.Clear();

            foreach (object? itemValue in _itemValues)
            {
                try
                {
                    _itemTerpilih.Add(Convert.ToInt32(itemValue));
                }
                catch
                {
                    return "Pilihan item keranjang tidak valid.";
                }
            }

            if (_itemTerpilih.Count == 0)
                return "Silakan centang item di keranjang yang ingin Anda checkout terlebih dahulu!";

            if (_itemTerpilih.Exists(id => id <= 0))
                return "Pilihan item keranjang tidak valid.";

            return null;
        }
    }
}

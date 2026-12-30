using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Interfaces
{
    public interface IFavoritesService
    {
        bool AddFavorite(string fromCode, string toCode);
        bool RemoveFavorite(string fromCode, string toCode);
        List<Tuple<string, string>> GetAll();
        bool Contains(string fromCode, string toCode);
        void Clear();
    }
}

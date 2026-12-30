using System;
using System.Collections.Generic;
using CurrencyConverterApp.Interfaces;

namespace CurrencyConverterApp.Services
{
    public class FavoritesService : IFavoritesService
    {
        private readonly List<Tuple<string, string>> _favorites = new List<Tuple<string, string>>();

        public bool AddFavorite(string fromCode, string toCode)
        {
            if (string.IsNullOrWhiteSpace(fromCode) || string.IsNullOrWhiteSpace(toCode))
            {
                throw new ArgumentException("يرجى تحديد العملتين قبل الإضافة إلى المفضلة.");
            }

            string normalizedFrom = fromCode.Trim().ToUpperInvariant();
            string normalizedTo = toCode.Trim().ToUpperInvariant();

            if (Contains(normalizedFrom, normalizedTo))
            {
                return false;
            }

            _favorites.Add(Tuple.Create(normalizedFrom, normalizedTo));
            return true;
        }

        public bool RemoveFavorite(string fromCode, string toCode)
        {
            if (string.IsNullOrWhiteSpace(fromCode) || string.IsNullOrWhiteSpace(toCode))
            {
                return false;
            }

            string normalizedFrom = fromCode.Trim().ToUpperInvariant();
            string normalizedTo = toCode.Trim().ToUpperInvariant();

            for (int i = 0; i < _favorites.Count; i++)
            {
                if (string.Equals(_favorites[i].Item1, normalizedFrom, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(_favorites[i].Item2, normalizedTo, StringComparison.OrdinalIgnoreCase))
                {
                    _favorites.RemoveAt(i);
                    return true;
                }
            }

            return false;
        }

        public bool Contains(string fromCode, string toCode)
        {
            if (string.IsNullOrWhiteSpace(fromCode) || string.IsNullOrWhiteSpace(toCode))
            {
                return false;
            }

            string normalizedFrom = fromCode.Trim().ToUpperInvariant();
            string normalizedTo = toCode.Trim().ToUpperInvariant();

            foreach (Tuple<string, string> pair in _favorites)
            {
                if (string.Equals(pair.Item1, normalizedFrom, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(pair.Item2, normalizedTo, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        public List<Tuple<string, string>> GetAll()
        {
            return new List<Tuple<string, string>>(_favorites);
        }

        public void Clear()
        {
            _favorites.Clear();
        }
    }
}

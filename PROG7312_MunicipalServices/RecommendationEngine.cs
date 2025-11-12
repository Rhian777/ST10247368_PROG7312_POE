using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PROG7312_MunicipalServices.Models;

namespace PROG7312_MunicipalServices
{
    internal class RecommendationEngine
    {
        private readonly List<string> _searchHistory = new List<string>();
        private readonly Dictionary<string, int> _categoryWeights = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        public void RecordSearch(string query, string categorySearched = null)
        {
            if (!string.IsNullOrWhiteSpace(query))
                _searchHistory.Add(query);

            if (!string.IsNullOrWhiteSpace(categorySearched))
            {
                if (!_categoryWeights.ContainsKey(categorySearched)) _categoryWeights[categorySearched] = 0;
                _categoryWeights[categorySearched]++;
            }
        }

        public IEnumerable<EventItem> Recommend(EventManager manager, int max = 5)
        {
            var results = new List<EventItem>();

            // 1) category-based suggestions
            var topCategories = _categoryWeights.OrderByDescending(p => p.Value).Select(p => p.Key).Take(3).ToList();
            foreach (var cat in topCategories)
            {
                results.AddRange(manager.GetAllEvents().Where(e => string.Equals(e.Category, cat, StringComparison.OrdinalIgnoreCase)));
            }

            // 2) keyword-based suggestions from latest search terms
            var lastTerms = _searchHistory.TakeLast(5).Select(s => s.Split(' ', StringSplitOptions.RemoveEmptyEntries)).SelectMany(x => x).Distinct(StringComparer.OrdinalIgnoreCase);
            foreach (var term in lastTerms)
            {
                results.AddRange(manager.GetAllEvents().Where(e => (e.Title + " " + e.Description).IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0));
            }

            // Deduplicate and rank by date then priority
            var unique = results.Distinct().OrderBy(e => e.Date).ThenBy(e => e.Priority).Take(max);
            return unique;
            
        }
    }

}


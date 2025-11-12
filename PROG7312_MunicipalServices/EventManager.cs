using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using PROG7312_MunicipalServices.Models;
using PROG7312_MunicipalServices.Data;

namespace PROG7312_MunicipalServices
{
    internal class EventManager
    {
        private readonly Dictionary<Guid, EventItem> _eventsById = new Dictionary<Guid, EventItem>();
        private readonly SortedDictionary<DateTime, List<EventItem>> _eventsByDate = new SortedDictionary<DateTime, List<EventItem>>();
        private readonly HashSet<string> _categories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public Stack<EventItem> RecentEventStack { get; } = new Stack<EventItem>();
        public Queue<EventItem> ProcessingQueue { get; } = new Queue<EventItem>();
        public PriorityQueue<EventItem> PriorityQueue { get; } = new PriorityQueue<EventItem>();

        private const string PersistenceFile = "events.json";

        public EventManager()
        {
            Load();
            if (_eventsById.Count == 0) SeedSampleEvents();
        }

        public IEnumerable<EventItem> GetAllEvents()
        {
            return _eventsById.Values.OrderBy(e => e.Date);
        }

        public IEnumerable<EventItem> Search(string query, DateTime? onOrAfter = null, string category = null)
        {
            var q = query?.Trim() ?? string.Empty;
            var results = _eventsById.Values.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                results = results.Where(e => e.Title.Contains(q, StringComparison.OrdinalIgnoreCase)
                                            || e.Description.Contains(q, StringComparison.OrdinalIgnoreCase)
                                            || e.Location.Contains(q, StringComparison.OrdinalIgnoreCase));
            }
            if (onOrAfter.HasValue)
            {
                results = results.Where(e => e.Date.Date >= onOrAfter.Value.Date);
            }
            if (!string.IsNullOrWhiteSpace(category))
            {
                results = results.Where(e => string.Equals(e.Category, category, StringComparison.OrdinalIgnoreCase));
            }
            return results.OrderBy(e => e.Date);
        }

        public void AddEvent(EventItem e)
        {
            _eventsById[e.Id] = e;
            if (!_eventsByDate.TryGetValue(e.Date.Date, out var lst))
            {
                lst = new List<EventItem>();
                _eventsByDate[e.Date.Date] = lst;
            }
            lst.Add(e);
            _categories.Add(e.Category ?? "Uncategorized");

            RecentEventStack.Push(e);
            ProcessingQueue.Enqueue(e);
            PriorityQueue.Enqueue(e.Priority, e);

            Save();
        }

        public IEnumerable<string> GetCategories()
        {
            return _categories.OrderBy(c => c);
        }

        public void Save()
        {
            try
            {
                var data = _eventsById.Values.ToList();
                var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(PersistenceFile, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to save events: {ex.Message}");
            }
        }

        public void Load()
        {
            try
            {
                if (!File.Exists(PersistenceFile)) return;
                var json = File.ReadAllText(PersistenceFile);
                var data = JsonSerializer.Deserialize<List<EventItem>>(json);
                if (data == null) return;

                _eventsById.Clear();
                _eventsByDate.Clear();
                _categories.Clear();

                foreach (var e in data)
                {
                    _eventsById[e.Id] = e;
                    if (!_eventsByDate.TryGetValue(e.Date.Date, out var lst))
                    {
                        lst = new List<EventItem>();
                        _eventsByDate[e.Date.Date] = lst;
                    }
                    lst.Add(e);
                    if (!string.IsNullOrWhiteSpace(e.Category)) _categories.Add(e.Category);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to save events: {ex.Message}");
            }
        }

        private void SeedSampleEvents()
        {
            AddEvent(new EventItem
            {
                Title = "Community Clean-Up",
                Category = "Community",
                Description = "Volunteers gather to clear litter from Park Street.",
                Date = DateTime.Today.AddDays(5),
                Location = "Ward 3",
                Priority = 5
            });
            AddEvent(new EventItem
            {
                Title = "Roadworks: Main Ave",
                Category = "Roads",
                Description = "Resurfacing work expected for 3 days.",
                Date = DateTime.Today.AddDays(10),
                Location = "Main Ave, Ward 2",
                Priority = 2
            });
            AddEvent(new EventItem
            {
                Title = "Library Story Hour",
                Category = "Culture",
                Description = "Children's story time at the central library.",
                Date = DateTime.Today.AddDays(3),
                Location = "Central Library",
                Priority = 6
            });
            Save();
            
        }
    }

}


using EventEase.Models;

namespace EventEase.Services
{
    public class EventService
    {
        private readonly List<Event> _events = new()
        {
            new Event { Id = 1, Name = "Corporate Summit", Date = DateTime.Today.AddDays(7), Location = "Chicago, IL", Description = "Annual corporate strategy summit." },
            new Event { Id = 2, Name = "Product Launch", Date = DateTime.Today.AddDays(14), Location = "New York, NY", Description = "Launch of our new product line." },
            new Event { Id = 3, Name = "Holiday Gala", Date = DateTime.Today.AddDays(30), Location = "Los Angeles, CA", Description = "End-of-year celebration event." }
        };

        public List<Event> GetEvents() => _events;

        public Event? GetEventById(int id) => _events.FirstOrDefault(e => e.Id == id);
    }
}

namespace ConferenceManager.Domain.Entities;

/// <summary>
/// Площадка (место проведения конференции).
/// На одной площадке может проводиться несколько конференций.
/// </summary>
public class Venue
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int Capacity { get; set; }

    /// <summary>Свойство навигации: конференции, проводимые на площадке (0..*).</summary>
    public ICollection<Conference> Conferences { get; set; } = new List<Conference>();

    public void Update(string name, string city, string address, int capacity)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new Exceptions.DomainException("Наименование площадки обязательно.");
        if (capacity < 0)
            throw new Exceptions.DomainException("Вместимость не может быть отрицательной.");

        Name = name.Trim();
        City = city?.Trim() ?? string.Empty;
        Address = address?.Trim() ?? string.Empty;
        Capacity = capacity;
    }
}

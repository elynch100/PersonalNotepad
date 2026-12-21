using System.ComponentModel.DataAnnotations;

namespace PersonalNotepad.Data;

public enum Category { Food, Medication, Symptoms, Note }

public sealed class Entry
{
    public long Id { get; set; }
    public Category Category { get; set; }
    [MaxLength(2000)]
    public required string Details { get; set; }
    public DateTimeOffset RecordedAt { get; set; }
}

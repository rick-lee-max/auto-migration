using System.ComponentModel.DataAnnotations.Schema;

namespace AutoMigration.WebTest.Entities;

public class TestEntity
{
    public int Id { get; set; }
    public string Name { get; set; }

    [Column(TypeName = "jsonb")] public Dictionary<Guid, ICollection<Guid>> Dictionary { get; set; }

    [Column(TypeName = "jsonb")] public TestEntityProperty Property { get; set; }

    [Column(TypeName = "jsonb")] public List<TestEntityProperty> Properties { get; set; }

    public string Name11 { get; set; } = string.Empty;

    public string TextA { get; set; }

    public class TestEntityProperty
    {
        public string Text { get; set; }
    }
}
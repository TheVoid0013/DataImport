namespace DataImport.Data.Models
{
    [Index(nameof(SanctionDetailId), nameof(AliasUid), IsUnique = true)]
    [Table("SanctionAliases")]
    public class SanctionAlias
    {
        public int Id { get; set; }
        public Guid SanctionDetailId { get; set; }
        public int AliasUid { get; set; }

        [Required, StringLength(20)]
        public string Type { get; set; } = null!;

        public AliasCategory Category { get; set; }

        [StringLength(350)]
        public string? FirstName { get; set; }

        [StringLength(350)]
        public string? LastName { get; set; }
    }
}
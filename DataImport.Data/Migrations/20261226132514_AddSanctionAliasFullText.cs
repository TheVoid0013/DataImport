using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataImport.Migrations
{
    /// <inheritdoc />
    public partial class AddSanctionAliasFullText : Migration
    {
        /// <summary>
        /// Creates a full-text index on the first and last name columns
        /// of the SanctionAliases table for efficient name searching.
        /// </summary>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Use the primary key as the unique key for the full-text index.
            // Enable automatic change tracking to keep the index updated.
            // Suppress the transaction because full-text index creation
            // cannot be executed inside a user transaction.
            migrationBuilder.Sql(
                "CREATE FULLTEXT INDEX ON SanctionAliases(FirstName, LastName) KEY INDEX PK_SanctionAliases ON FTCatalog WITH CHANGE_TRACKING AUTO;",
                suppressTransaction: true);
        }

        /// <summary>
        /// Removes the full-text index from the SanctionAliases table
        /// when the migration is rolled back.
        /// </summary>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop only the full-text index without affecting the table or catalog.
            migrationBuilder.Sql("DROP FULLTEXT INDEX ON SanctionAliases;", suppressTransaction: true);
        }
    }
}
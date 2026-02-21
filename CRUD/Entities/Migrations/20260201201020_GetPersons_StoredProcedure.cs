using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Entities.Migrations
{
    /// <inheritdoc />
    public partial class GetPersons_StoredProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            string sp_GetAllPersons = @" 

Create Procedure   [dbo].[GetAllPersons]
As begin
    
SELECT PersonID,PersonName,Email,DateOfBirth,Gender,CountryID,Address,ReceiveNewsLetters from [dbo].[Persons]
END



";
            migrationBuilder.Sql(sp_GetAllPersons);

		}

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
			string sp_GetAllPersons = @" 

Drop Procedure   [dbo].[GetAllPersons]




";
			migrationBuilder.Sql(sp_GetAllPersons);

		}
	}
}

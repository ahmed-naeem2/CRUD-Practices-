using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Entities
{
  public class PersonsDbContext : DbContext
  {

		public PersonsDbContext(DbContextOptions<PersonsDbContext> options):base(options) { 
		
		
		
		}
   public DbSet<Country> Countries { get; set; }
        public DbSet<Person>Persons { get; set; }
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Country>().ToTable("Countries");
			modelBuilder.Entity<Person>().ToTable("Persons");

			string file=System.IO.File.ReadAllText("persons.json");
		List<Person> persons=	System.Text.Json.JsonSerializer.Deserialize<List<Person>>(file);
			foreach (Person p in persons)
			
				modelBuilder.Entity<Person>().HasData(p);

			


			string coutry = System.IO.File.ReadAllText("countries.json");
			List<Country> coutryes = System.Text.Json.JsonSerializer.Deserialize<List<Country>>(coutry);
			foreach (Country c in coutryes)
			
				modelBuilder.Entity<Country>().HasData(c);

			//fluent API 

			modelBuilder.Entity<Person>().Property(temp => temp.TIN)

				.HasColumnName("TaxIdentifocationNumber")
				.HasColumnType("varchar(8)")
				.HasDefaultValue("abcde");

			modelBuilder.Entity<Person>().HasIndex(temp => temp.TIN).IsUnique();

			
		}

		public List<Person> sp_GetAllPersons()
		{

			return Persons.FromSqlRaw("EXECUTE [dbo].[GetAllPersons]").ToList();

		}
  }
}

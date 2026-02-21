using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using ServiceContracts;
using ServiceContracts.DTO;

namespace Services
{
  public class CountriesService : ICountriesService
  {
        //private field
        private readonly PersonsDbContext _DbContext;

    //constructor
    public CountriesService(PersonsDbContext personsDb)
    {
      _DbContext = personsDb;
    }

    public async Task <CountryResponse >AddCountry(CountryAddRequest? countryAddRequest)
    {
      
      //Validation: countryAddRequest parameter can't be null
      if (countryAddRequest == null)
      {
        throw new ArgumentNullException(nameof(countryAddRequest));
      }

      //Validation: CountryName can't be null
      if (countryAddRequest.CountryName == null)
      {
        throw new ArgumentException(nameof(countryAddRequest.CountryName));
      }

      //Validation: CountryName can't be duplicate
      if (await _DbContext.Countries.CountAsync(temp => temp.CountryName == countryAddRequest.CountryName)> 0)
      {
        throw new ArgumentException("Given country name already exists");
      }

      //Convert object from CountryAddRequest to Country type
      Country country = countryAddRequest.ToCountry();

      //generate CountryID
      country.CountryID = Guid.NewGuid();

      //Add country object into _countries
    _DbContext.Countries.Add(country);
            await _DbContext.SaveChangesAsync();
      return country.ToCountryResponse();
    }

    public async Task < List<CountryResponse>> GetAllCountries()
    {
			return await _DbContext.Countries.Select(item => item.ToCountryResponse()).ToListAsync();
		}

    public async Task < CountryResponse? >GetCountryByCountryID(Guid? countryID)
    {
      if (countryID == null)
        return null;

      Country? country_response_from_list =await  _DbContext.Countries.FirstOrDefaultAsync(temp => temp.CountryID == countryID);

      if (country_response_from_list == null)
        return null;

      return country_response_from_list.ToCountryResponse();
    }
  }
}


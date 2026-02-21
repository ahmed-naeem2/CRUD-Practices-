using System;
using Entities;
using ServiceContracts.DTO;
using ServiceContracts;
using System.ComponentModel.DataAnnotations;
using Services.Helpers;
using ServiceContracts.Enums;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.VisualBasic;
using Microsoft.Extensions.Logging;
using SerilogTimings;
using Azure;
using Operation = SerilogTimings.Operation;

namespace Services
{
  public class PersonsService : IPersonsService
  {
    //private field
  private readonly PersonsDbContext _context;
    private readonly ICountriesService _countriesService;
        private readonly ILogger<PersonsService> _logger;

        //constructor
        public PersonsService(PersonsDbContext context, ICountriesService countriesService, ILogger<PersonsService>logger)
    {
    _context = context;
            _countriesService = countriesService;
            _logger= logger;

        }




        public async Task < PersonResponse >AddPerson(PersonAddRequest? personAddRequest)
    {
      //check if PersonAddRequest is not null
      if (personAddRequest == null)
      {
        throw new ArgumentNullException(nameof(personAddRequest));
      }

      //Model validation
      ValidationHelper.ModelValidation(personAddRequest);

      //convert personAddRequest into Person type
      Person person = personAddRequest.ToPerson();

      //generate PersonID
      person.PersonID = Guid.NewGuid();

      //add person object to persons list
     _context.Persons.Add(person);
          await   _context.SaveChangesAsync();

            //convert the Person object into PersonResponse type
            return person.ToPersonResponse(); ;
    }


    public async Task < List<PersonResponse> >GetAllPersons()
    {
            _logger.LogInformation("GetAllPersons From Person Service");
            var persons =  await _context.Persons.Include(p => p.Country).ToListAsync();
      return persons.Select(temp => temp.ToPersonResponse()).ToList();
    }


    public async Task < PersonResponse?> GetPersonByPersonID(Guid? personID)
    {
      if (personID == null)
        return null;

      Person? person = await _context.Persons.Include(p=>p.Country).FirstOrDefaultAsync(temp => temp.PersonID == personID);
      if (person == null)
        return null;

      return person.ToPersonResponse();
    }

    public async Task<List<PersonResponse>> GetFilteredPersons(string searchBy, string? searchString)
    {
            _logger.LogInformation("GetFilteredPersons of Person Service ");

      List<PersonResponse> allPersons = await GetAllPersons();
     
      if (string.IsNullOrEmpty(searchBy) || string.IsNullOrEmpty(searchString))
        return allPersons;

            List<PersonResponse> Person;

            using (Operation.Time("Time For Filterd Person "))
            {
                Person = searchBy switch
                {
                    nameof(PersonResponse.PersonName) =>
                       allPersons.Where(temp =>
                       (!string.IsNullOrEmpty(temp.PersonName) ?
                       temp.PersonName.Contains(searchString, StringComparison.OrdinalIgnoreCase) : true)).ToList(),


                    nameof(PersonResponse.Email) =>
                        allPersons.Where(temp =>
                       (!string.IsNullOrEmpty(temp.Email) ?
                       temp.Email.Contains(searchString, StringComparison.OrdinalIgnoreCase) : true)).ToList(),


                    nameof(PersonResponse.DateOfBirth) =>
                      allPersons.Where(temp =>
                       (temp.DateOfBirth != null) ?
                       temp.DateOfBirth.Value.ToString("dd MMMM yyyy").Contains(searchString, StringComparison.OrdinalIgnoreCase) : true).ToList(),

                    nameof(PersonResponse.Gender) =>
                        allPersons.Where(temp =>
                       (!string.IsNullOrEmpty(temp.Gender) ?
                       temp.Gender.Contains(searchString, StringComparison.OrdinalIgnoreCase) : true)).ToList(),


                    nameof(PersonResponse.CountryID) =>
                          allPersons.Where(temp =>
                         (!string.IsNullOrEmpty(temp.Country) ?
                         temp.Country.Contains(searchString, StringComparison.OrdinalIgnoreCase) : true)).ToList(),

                    nameof(PersonResponse.Address) =>
                     allPersons.Where(temp =>
                       (!string.IsNullOrEmpty(temp.Address) ?
                       temp.Address.Contains(searchString, StringComparison.OrdinalIgnoreCase) : true)).ToList(),

                    _ => allPersons
                };
            }
            return Person;
    }



    public async Task < List<PersonResponse>> GetSortedPersons(List<PersonResponse> allPersons, string sortBy, SortOrderOptions sortOrder)
    {
      if (string.IsNullOrEmpty(sortBy))
        return allPersons;

      List<PersonResponse> sortedPersons = (sortBy, sortOrder) switch
      {
        (nameof(PersonResponse.PersonName), SortOrderOptions.ASC) =>  allPersons.OrderBy(temp => temp.PersonName, StringComparer.OrdinalIgnoreCase).ToList(),

        (nameof(PersonResponse.PersonName), SortOrderOptions.DESC) => allPersons.OrderByDescending(temp => temp.PersonName, StringComparer.OrdinalIgnoreCase).ToList(),

        (nameof(PersonResponse.Email), SortOrderOptions.ASC) => allPersons.OrderBy(temp => temp.Email, StringComparer.OrdinalIgnoreCase).ToList(),

        (nameof(PersonResponse.Email), SortOrderOptions.DESC) => allPersons.OrderByDescending(temp => temp.Email, StringComparer.OrdinalIgnoreCase).ToList(),

        (nameof(PersonResponse.DateOfBirth), SortOrderOptions.ASC) => allPersons.OrderBy(temp => temp.DateOfBirth).ToList(),

        (nameof(PersonResponse.DateOfBirth), SortOrderOptions.DESC) => allPersons.OrderByDescending(temp => temp.DateOfBirth).ToList(),

        (nameof(PersonResponse.Age), SortOrderOptions.ASC) => allPersons.OrderBy(temp => temp.Age).ToList(),

        (nameof(PersonResponse.Age), SortOrderOptions.DESC) => allPersons.OrderByDescending(temp => temp.Age).ToList(),

        (nameof(PersonResponse.Gender), SortOrderOptions.ASC) => allPersons.OrderBy(temp => temp.Gender, StringComparer.OrdinalIgnoreCase).ToList(),

        (nameof(PersonResponse.Gender), SortOrderOptions.DESC) => allPersons.OrderByDescending(temp => temp.Gender, StringComparer.OrdinalIgnoreCase).ToList(),

        (nameof(PersonResponse.Country), SortOrderOptions.ASC) => allPersons.OrderBy(temp => temp.Country, StringComparer.OrdinalIgnoreCase).ToList(),

        (nameof(PersonResponse.Country), SortOrderOptions.DESC) => allPersons.OrderByDescending(temp => temp.Country, StringComparer.OrdinalIgnoreCase).ToList(),

        (nameof(PersonResponse.Address), SortOrderOptions.ASC) => allPersons.OrderBy(temp => temp.Address, StringComparer.OrdinalIgnoreCase).ToList(),

        (nameof(PersonResponse.Address), SortOrderOptions.DESC) => allPersons.OrderByDescending(temp => temp.Address, StringComparer.OrdinalIgnoreCase).ToList(),

        (nameof(PersonResponse.ReceiveNewsLetters), SortOrderOptions.ASC) => allPersons.OrderBy(temp => temp.ReceiveNewsLetters).ToList(),

        (nameof(PersonResponse.ReceiveNewsLetters), SortOrderOptions.DESC) => allPersons.OrderByDescending(temp => temp.ReceiveNewsLetters).ToList(),

        _ => allPersons
      };

      return sortedPersons;
    }


    public async Task  <PersonResponse >UpdatePerson(PersonUpdateRequest? personUpdateRequest)
    {
      if (personUpdateRequest == null)
        throw new ArgumentNullException(nameof(Person));

      //validation
      ValidationHelper.ModelValidation(personUpdateRequest);

      //get matching person object to update
      Person? matchingPerson = await _context.Persons.FirstOrDefaultAsync(temp => temp.PersonID == personUpdateRequest.PersonID);
      if (matchingPerson == null)
      {
        throw new ArgumentException("Given person id doesn't exist");
      }

      //update all details
      matchingPerson.PersonName = personUpdateRequest.PersonName;
      matchingPerson.Email = personUpdateRequest.Email;
      matchingPerson.DateOfBirth = personUpdateRequest.DateOfBirth;
      matchingPerson.Gender = personUpdateRequest.Gender.ToString();
      matchingPerson.CountryID = personUpdateRequest.CountryID;
      matchingPerson.Address = personUpdateRequest.Address;
      matchingPerson.ReceiveNewsLetters = personUpdateRequest.ReceiveNewsLetters;
           await _context.SaveChangesAsync();
      return matchingPerson.ToPersonResponse();
    }

    public async Task <bool> DeletePerson(Guid? personID)
    {
      if (personID == null)
      {
        throw new ArgumentNullException(nameof(personID));
      }

      Person? person = await _context.Persons.FirstOrDefaultAsync(temp => temp.PersonID == personID);
      if (person == null)
        return false;

      _context.Persons.RemoveRange(_context.Persons.First(temp => temp.PersonID == personID));
            await _context.SaveChangesAsync();
      return true;
    }
  }
}

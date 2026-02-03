using AutoMapper;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebLoginBLL.DTO;

namespace WebLoginBLL.Services
{
    public class CountryService
    {
        private readonly DishesContext _context;
        private readonly IMapper _mapper;

        public CountryService(DishesContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CountryDTO>> GetAllAsync()
        {
            var countries = await _context.Countries.ToListAsync();
            return _mapper.Map<IEnumerable<CountryDTO>>(countries);
        }

        public async Task<CountryDTO> GetByIdAsync(int id)
        {
            var country = await _context.Countries.FindAsync(id);
            return _mapper.Map<CountryDTO>(country);
        }

        public async Task<string> GetCountryNameByIdAsync(int id)
        {
            var country = await _context.Countries.FindAsync(id);
            return country?.Name;
        }

        public async Task<int> GetDefaultCountryIdAsync()
        {
            var defaultCountry = await _context.Countries.FirstOrDefaultAsync(c => c.Id == 528);
            if (defaultCountry != null) return defaultCountry.Id;

            var anyCountry = await _context.Countries.OrderBy(c => c.Id).FirstOrDefaultAsync();
            return anyCountry?.Id ?? 0;
        }

        public async Task<CountryDTO> GetUserCountryAsync(ClaimsPrincipal userPrincipal)
        {
            try
            {
                if (userPrincipal == null || !userPrincipal.Identity.IsAuthenticated)
                {
                    int defaultCountryId = await GetDefaultCountryIdAsync();
                    return await GetByIdAsync(defaultCountryId);
                }

                string userName = userPrincipal.Identity.Name;
                if (string.IsNullOrEmpty(userName))
                {
                    int defaultCountryId = await GetDefaultCountryIdAsync();
                    return await GetByIdAsync(defaultCountryId);
                }

                var user = await _context.Users.Include(u => u.Country).FirstOrDefaultAsync(u => u.UserName == userName);
                if (user == null || user.CountryId == null)
                {
                    int defaultCountryId = await GetDefaultCountryIdAsync();
                    return await GetByIdAsync(defaultCountryId);
                }

                return _mapper.Map<CountryDTO>(user.Country);
            }
            catch
            {
                int defaultCountryId = await GetDefaultCountryIdAsync();
                return await GetByIdAsync(defaultCountryId);
            }
        }

        public async Task CreateAsync(CountryDTO dto)
        {
            var country = _mapper.Map<Country>(dto);
            _context.Countries.Add(country);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(CountryDTO dto)
        {
            var country = _mapper.Map<Country>(dto);
            _context.Countries.Update(country);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var country = await _context.Countries.FindAsync(id);
            if (country != null)
            {
                _context.Countries.Remove(country);
                await _context.SaveChangesAsync();
            }
        }
    }
}
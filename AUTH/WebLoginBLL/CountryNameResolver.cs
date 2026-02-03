using AutoMapper;
using DAL.Models;
using WebLoginBLL.DTO;

namespace WebLoginBLL
{
    public class CountryNameResolver : IValueResolver<User, UserDTO, string>
    {
        private readonly DishesContext _context;

        public CountryNameResolver(DishesContext context)
        {
            _context = context;
        }

        public string Resolve(User source, UserDTO destination, string destMember, ResolutionContext context)
        {
            // Если Country загружено, используем его напрямую
            if (source.Country != null)
                return source.Country.Name;

            // Если есть CountryId, но Country не загружено, получаем имя из базы
            if (source.CountryId.HasValue)
            {
                // Проверяем кэш
                string cacheKey = $"CountryName_{source.CountryId}";
                if (context.Items.ContainsKey(cacheKey))
                    return context.Items[cacheKey] as string;

                // Получаем из базы
                var country = _context.Countries.Find(source.CountryId.Value);
                if (country != null)
                {
                    // Сохраняем в кэш контекста
                    context.Items[cacheKey] = country.Name;
                    return country.Name;
                }
            }

            return null;
        }
    }
}
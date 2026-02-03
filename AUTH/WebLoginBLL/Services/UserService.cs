using AlexSecurity;
using AutoMapper;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using WebAuthCoreBLL.Helpers;
using WebLoginBLL.DTO;

namespace WebLoginBLL.Services
{
    public class UserService
    {
        private readonly DishesContext _context;
        private readonly IMapper _mapper;
        private readonly CountryService _countryService;
        private readonly IMemoryCache _cache;

        // Cache keys
        private const string COUNTRY_CACHE_KEY = "User_Country_";
        private const string USERNAME_COUNTRY_KEY = "Username_Country_";
        private const string USER_SETTINGS_KEY = "User_Settings_";
        private const string USER_LOCALE_KEY = "User_Locale_";

        private static readonly TimeSpan CACHE_DURATION = TimeSpan.FromMinutes(15);

        private static bool IsKnownRoleId(int roleId) => roleId switch
        {
            AlxRoleIds.Administrator => true,
            AlxRoleIds.Client => true,
            AlxRoleIds.SuperAdmin => true,
            AlxRoleIds.ItemCategoriesAdmin => true,
            AlxRoleIds.UserCook => true,
            AlxRoleIds.Courier => true,
            AlxRoleIds.Registered => true,
            AlxRoleIds.Guest => true,
            _ => false
        };

        private static int ResolveRoleId(UserDTO dto)
        {
            var roleId = dto.RoleId != 0 ? dto.RoleId : AlxRoleMapper.ToId(dto.RoleName);
            return roleId;
        }

        public UserService(
            DishesContext context,
            IMapper mapper,
            CountryService countryService,
            IMemoryCache cache)
        {
            _context = context;
            _mapper = mapper;
            _countryService = countryService;
            _cache = cache;
        }

        public async Task<UserDTO?> ValidateUserAsync(string userName, string password)
        {
            var user = await _context.Users
                .Include(u => u.Country)
                .FirstOrDefaultAsync(u => u.UserName == userName && u.IsActive == true);

            if (user == null)
            {
                Console.WriteLine($"[Auth] User not found or inactive: {userName}");
                return null;
            }

            Console.WriteLine($"[Auth] User found: {userName}, RoleId: {user.RoleId}, PasswordHash length: {user.PasswordHash?.Length ?? 0}");
        
            if (string.IsNullOrEmpty(user.PasswordHash))
            {
                Console.WriteLine($"[Auth] ERROR: PasswordHash is null/empty for user {userName}");
                return null;
            }

            if (!user.PasswordHash.Contains(':'))
            {
                Console.WriteLine($"[Auth] ERROR: PasswordHash has wrong format (missing ':') for user {userName}");
                Console.WriteLine($"[Auth] Current hash: {user.PasswordHash.Substring(0, Math.Min(20, user.PasswordHash.Length))}...");
                return null;
            }

            try
            {
                var isValid = SecurePasswordHasher.Verify(password, user.PasswordHash);
                Console.WriteLine($"[Auth] Password verification result: {isValid}");
            
                if (isValid)
                {
                    var dto = _mapper.Map<UserDTO>(user);
                    Console.WriteLine($"[Auth] Mapped UserDTO - Id: {dto.Id}, RoleId: {dto.RoleId}, RoleName: {dto.RoleName}");
                    return dto;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Auth] Password verification exception: {ex.Message}");
                Console.WriteLine($"[Auth] Stack trace: {ex.StackTrace}");
            }

            return null;
        }

        public async Task<IEnumerable<UserDTO>> GetAllUsersAsync()
        {
            var users = await _context.Users
                .Include(u => u.Country)
                .ToListAsync();

            return _mapper.Map<IEnumerable<UserDTO>>(users);
        }

        public async Task<UserDTO?> GetUserByIdAsync(Guid id)
        {
            var user = await _context.Users
                .Include(u => u.Country)
                .FirstOrDefaultAsync(u => u.Id == id);

            return user == null ? null : _mapper.Map<UserDTO>(user);
        }

        /// <summary>
        /// Creates a new user (client/guest registration scenario).
        /// Returns english messages suitable for UI display.
        /// </summary>
        public async Task<(bool success, string errorMessage)> CreateUserAsync(UserDTO userDto)
        {
            // Uniqueness checks
            if (await _context.Users.AnyAsync(u => u.UserName == userDto.UserName))
                return (false, "Username already exists.");
            if (await _context.Users.AnyAsync(u => u.Email == userDto.Email))
                return (false, "Email already exists.");
            if (!string.IsNullOrWhiteSpace(userDto.Phone) &&
                await _context.Users.AnyAsync(u => u.Phone == userDto.Phone))
                return (false, "Phone number already exists.");

            // Role check (code-based, no DB lookup)
            var roleId = ResolveRoleId(userDto);
            if (!IsKnownRoleId(roleId))
                return (false, "Selected role is not allowed.");

            // Country (default if 0)
            if (userDto.CountryId == 0)
                userDto.CountryId = await _countryService.GetDefaultCountryIdAsync();
            else if (!await _context.Countries.AnyAsync(c => c.Id == userDto.CountryId))
                return (false, "Selected country does not exist.");

            // Gender default safety
            var genderValue = (int)userDto.Gender;
            if (genderValue == 0) genderValue = 1;

            var user = new User
            {
                Id = Guid.NewGuid(),
                UserName = userDto.UserName.Trim(),
                PasswordHash = SecurePasswordHasher.Hash(userDto.Password),
                Email = userDto.Email.Trim(),
                Phone = string.IsNullOrWhiteSpace(userDto.Phone) ? null : userDto.Phone.Trim(),
                FirstName = string.IsNullOrWhiteSpace(userDto.FirstName) ? null : userDto.FirstName?.Trim(),
                LastName = string.IsNullOrWhiteSpace(userDto.LastName) ? null : userDto.LastName?.Trim(),
                IsActive = userDto.IsActive,
                RoleId = roleId,
                CountryId = userDto.CountryId,
                Latitude = userDto.Latitude,
                Longitude = userDto.Longitude,
                IsShared = userDto.IsShared,
                Gender = genderValue,
                CreatedDateTime = DateTime.UtcNow
            };

            try
            {
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return (true, "User created successfully.");
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException?.Message.Contains("duplicate", StringComparison.OrdinalIgnoreCase) == true ||
                    ex.InnerException?.Message.Contains("unique", StringComparison.OrdinalIgnoreCase) == true)
                {
                    return (false, "User data is not unique. Please check your information.");
                }

                return (false, "An unexpected error occurred during user creation. Please try again later.");
            }
        }

        public async Task<(bool success, string errorMessage)> UpdateUserAsync(UserDTO userDto)
        {
            var user = await _context.Users.FindAsync(userDto.Id);
            if (user == null) return (false, "User not found.");

            if (user.UserName != userDto.UserName &&
                _context.Users.Any(u => u.UserName == userDto.UserName && u.Id != userDto.Id))
                return (false, $"Username '{userDto.UserName}' already exists.");
            if (user.Email != userDto.Email &&
                _context.Users.Any(u => u.Email == userDto.Email && u.Id != userDto.Id))
                return (false, $"Email '{userDto.Email}' already exists.");
            if (!string.IsNullOrWhiteSpace(userDto.Phone) &&
                user.Phone != userDto.Phone &&
                _context.Users.Any(u => u.Phone == userDto.Phone && u.Id != userDto.Id))
                return (false, $"Phone number '{userDto.Phone}' already exists.");

            if (userDto.CountryId == 0)
                userDto.CountryId = await _countryService.GetDefaultCountryIdAsync();
            else if (!await _context.Countries.AnyAsync(c => c.Id == userDto.CountryId))
                return (false, "Selected country does not exist.");

            var roleId = ResolveRoleId(userDto);
            if (!IsKnownRoleId(roleId))
                return (false, "Selected role is not allowed.");

            string oldUsername = user.UserName;

            user.UserName = userDto.UserName;
            user.Email = userDto.Email;
            user.Phone = userDto.Phone;
            user.FirstName = userDto.FirstName;
            user.LastName = userDto.LastName;
            user.RoleId = roleId;
            user.IsActive = userDto.IsActive;
            user.CountryId = userDto.CountryId;
            user.Latitude = userDto.Latitude;
            user.Longitude = userDto.Longitude;
            user.PolyLanguageId = userDto.PolyLanguageId;
            user.PreferredLanguageId = userDto.PreferredLanguageId;
            user.IsShared = userDto.IsShared;
            user.Gender = (int)userDto.Gender == 0 ? 1 : (int)userDto.Gender;

            if (!string.IsNullOrEmpty(userDto.Password))
                user.PasswordHash = SecurePasswordHasher.Hash(userDto.Password);

            _context.Users.Update(user);
            ClearUserCaches(userDto.Id, oldUsername, user.UserName);
            await _context.SaveChangesAsync();
            return (true, "User updated successfully.");
        }

        private void ClearUserCaches(Guid userId, string oldUsername, string newUsername)
        {
            _cache.Remove($"{COUNTRY_CACHE_KEY}{userId}");
            _cache.Remove($"{USER_SETTINGS_KEY}{userId}");
            _cache.Remove($"{USER_LOCALE_KEY}{userId}");
            _cache.Remove($"{USERNAME_COUNTRY_KEY}{oldUsername}");
            if (oldUsername != newUsername)
                _cache.Remove($"{USERNAME_COUNTRY_KEY}{newUsername}");
        }

        public async Task<(bool success, string errorMessage)> DeleteUserAsync(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return (false, "User not found.");

            string username = user.UserName;

            await using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                var clientsToDelete = await _context.Clients
                    .Where(c => c.OwnerUserId == id)
                    .ToListAsync();

                if (clientsToDelete.Any())
                {
                    var clientIds = clientsToDelete.Select(c => c.Id).ToList();

                    var transactionsToDelete = await _context.UsersTransactions
                        .Where(t => clientIds.Contains(t.ClientId ?? Guid.Empty))
                        .ToListAsync();

                    if (transactionsToDelete.Any())
                    {
                        _context.UsersTransactions.RemoveRange(transactionsToDelete);
                    }

                    var addressesToDelete = await _context.ClientAddresses
                        .Where(a => clientIds.Contains(a.ClientId))
                        .ToListAsync();
                    if (addressesToDelete.Any())
                    {
                        _context.ClientAddresses.RemoveRange(addressesToDelete);
                    }

                    _context.Clients.RemoveRange(clientsToDelete);
                }

                _context.Users.Remove(user);

                ClearUserCaches(id, username, username);
                await _context.SaveChangesAsync();

                await tx.CommitAsync();

                return (true, "User and all associated client data deleted successfully.");
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return (false, $"An error occurred during user deletion: {ex.Message}");
            }
        }

        public async Task<(bool success, string errorMessage, int rowsDeleted)> DeleteUserTotalCascadeAsync(Guid userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return (false, "User not found.", 0);

            string username = user.UserName;

            try
            {
                var rowsDeletedParam = new Microsoft.Data.SqlClient.SqlParameter
                {
                    ParameterName = "@RowsDeleted",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Output
                };

                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC [dbo].[sp_DeleteUserCascadeTotal] @UserId, @RowsDeleted OUTPUT",
                    new Microsoft.Data.SqlClient.SqlParameter("@UserId", userId),
                    rowsDeletedParam);

                int rowsDeleted = (int)(rowsDeletedParam.Value ?? 0);

                ClearUserCaches(userId, username, username);

                return (true, $"User '{username}' and all related data ({rowsDeleted} records) deleted successfully.", rowsDeleted);
            }
            catch (Exception ex)
            {
                return (false, $"Error during total cascade deletion: {ex.Message}", 0);
            }
        }

        public async Task<(bool success, string errorMessage, int rowsDeleted)> DeleteUserOnlyAsync(Guid userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return (false, "User not found.", 0);

            string username = user.UserName;

            try
            {
                var rowsDeletedParam = new Microsoft.Data.SqlClient.SqlParameter
                {
                    ParameterName = "@RowsDeleted",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Output
                };

                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC [dbo].[sp_DeleteUserOnly] @UserId, @RowsDeleted OUTPUT",
                    new Microsoft.Data.SqlClient.SqlParameter("@UserId", userId),
                    rowsDeletedParam);

                int rowsDeleted = (int)(rowsDeletedParam.Value ?? 0);

                ClearUserCaches(userId, username, username);

                return (true, $"User '{username}' deleted successfully. Client data preserved ({rowsDeleted} records affected).", rowsDeleted);
            }
            catch (Exception ex)
            {
                return (false, $"Error during user deletion: {ex.Message}", 0);
            }
        }

        public async Task<UserRelatedDataInfoDTO> GetUserRelatedDataInfoAsync(Guid userId)
        {
            var info = new UserRelatedDataInfoDTO { UserId = userId };

            info.ClientsCount = await _context.Clients
                .CountAsync(c => c.UserId == userId || c.OwnerUserId == userId);
        
            info.HasMyselfClient = await _context.Clients
                .AnyAsync(c => c.UserId == userId && c.IsMyself);

            info.OwnedClientsCount = await _context.Clients
                .CountAsync(c => c.OwnerUserId == userId && c.UserId != userId);

            info.OrdersCount = await _context.Orders.CountAsync(o => o.UserId == userId);
        
            info.TransactionsCount = await _context.UsersTransactions
                .CountAsync(t => t.UserId == userId || t.FromUserId == userId || t.ToUserId == userId);

            info.MenusCount = await _context.MenuMains.CountAsync(m => m.UserId == userId);

            info.ShoppingListsCount = await _context.ShoppingMains.CountAsync(s => s.UserId == userId);

            // AI Profiles теперь глобальные (без UserId), поэтому 0
            info.AiProfilesCount = 0;

            info.MessagesCount = await _context.Messages
                .CountAsync(m => m.SenderId == userId || m.RecipientId == userId);

            return info;
        }

        public bool UserExists(Guid id)
        {
            return _context.Users.Any(u => u.Id == id);
        }

        public async Task<int> GetUserCountryIdAsync(Guid userId)
        {
            string cacheKey = $"{COUNTRY_CACHE_KEY}{userId}";
            if (_cache.TryGetValue(cacheKey, out int countryId))
                return countryId;

            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user?.CountryId != null)
            {
                _cache.Set(cacheKey, user.CountryId.Value, CACHE_DURATION);
                return user.CountryId.Value;
            }

            var defaultCountryId = await _countryService.GetDefaultCountryIdAsync();
            _cache.Set(cacheKey, defaultCountryId, TimeSpan.FromMinutes(5));
            return defaultCountryId;
        }

        public async Task<bool> UpdateUserCountryAsync(Guid userId, int countryId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return false;

            if (!await _context.Countries.AnyAsync(c => c.Id == countryId))
                return false;

            string username = user.UserName;
            user.CountryId = countryId;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            ClearUserCaches(userId, username, username);

            return true;
        }

        public async Task<(int CountryId, string CountryName)> GetUserCountryInfoAsync(Guid userId)
        {
            int countryId = await GetUserCountryIdAsync(userId);
            var country = await _context.Countries.FindAsync(countryId);
            return (countryId, country?.Name ?? "Unknown");
        }

        public async Task<UserDTO?> GetUserByUsernameAsync(string username)
        {
            var user = await _context.Users
                .Include(u => u.Country)
                .FirstOrDefaultAsync(u => u.UserName == username);

            return user == null ? null : _mapper.Map<UserDTO>(user);
        }

        public async Task<int?> GetCountryIdByUsernameAsync(string username)
        {
            string cacheKey = $"{USERNAME_COUNTRY_KEY}{username}";
            if (_cache.TryGetValue(cacheKey, out int countryId))
                return countryId;

            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserName == username);

            if (user == null)
                return null;

            if (user.CountryId.HasValue)
            {
                _cache.Set(cacheKey, user.CountryId.Value, CACHE_DURATION);
                return user.CountryId.Value;
            }

            var defaultCountryId = await _countryService.GetDefaultCountryIdAsync();
            _cache.Set(cacheKey, defaultCountryId, TimeSpan.FromMinutes(5));
            return defaultCountryId;
        }

        public async Task<IEnumerable<UserDTO>> GetSharedUsersAsync(int? roleId = null, string? roleName = null, bool onlyActive = true)
        {
            var query = _context.Users
                .AsNoTracking()
                .Include(u => u.Country)
                .Where(u => (u.IsShared ?? false));

            if (onlyActive)
                query = query.Where(u => u.IsActive);

            if (roleId.HasValue)
            {
                query = query.Where(u => u.RoleId == roleId.Value);
            }
            else if (!string.IsNullOrWhiteSpace(roleName))
            {
                var resolvedId = AlxRoleMapper.ToId(roleName);
                query = query.Where(u => u.RoleId == resolvedId);
            }

            var users = await query
                .OrderBy(u => u.LastName)
                .ThenBy(u => u.FirstName)
                .ThenBy(u => u.UserName)
                .ToListAsync();

            return _mapper.Map<IEnumerable<UserDTO>>(users);
        }

        public Task<IEnumerable<UserDTO>> GetSharedUsersByRoleIdAsync(int roleId, bool onlyActive = true)
            => GetSharedUsersAsync(roleId, null, onlyActive);

        public Task<IEnumerable<UserDTO>> GetSharedUsersByRoleNameAsync(string roleName, bool onlyActive = true)
            => GetSharedUsersAsync(null, roleName, onlyActive);

        public async Task<IEnumerable<UserDTO>> GetSharedUsersByRolesAsync(IEnumerable<string> roleNames, bool onlyActive = true)
        {
            if (roleNames == null) throw new ArgumentNullException(nameof(roleNames));
            var roleIds = roleNames
                .Where(r => !string.IsNullOrWhiteSpace(r))
                .Select(r => AlxRoleMapper.ToId(r))
                .Where(IsKnownRoleId)
                .Distinct()
                .ToArray();
            if (roleIds.Length == 0) return Enumerable.Empty<UserDTO>();

            var query = _context.Users
                .AsNoTracking()
                .Include(u => u.Country)
                .Where(u => (u.IsShared ?? false) && roleIds.Contains(u.RoleId));

            if (onlyActive)
                query = query.Where(u => u.IsActive);

            var users = await query
                .OrderBy(u => u.LastName)
                .ThenBy(u => u.FirstName)
                .ThenBy(u => u.UserName)
                .ToListAsync();

            return _mapper.Map<IEnumerable<UserDTO>>(users);
        }

        public Task<IEnumerable<UserDTO>> GetSharedChefsAsync(bool onlyActive = true)
            => GetSharedUsersByRoleNameAsync(AlxRoles.UserCook, onlyActive);

        public Task<IEnumerable<UserDTO>> GetSharedClientsAsync(bool onlyActive = true)
            => GetSharedUsersByRolesAsync(new[] { AlxRoles.Client, "user" }, onlyActive);

        /// <summary>
        /// Получает пользователя по email (точное совпадение).
        /// </summary>
        public async Task<UserDTO?> GetUserByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            var norm = email.Trim();
            var user = await _context.Users
                .Include(u => u.Country)
                .FirstOrDefaultAsync(u => u.Email == norm);

            return user == null ? null : _mapper.Map<UserDTO>(user);
        }

        // Временный метод для исправления пароля (удалите после использования)
        public async Task<bool> ResetUserPasswordAsync(string userName, string newPassword)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userName);
            if (user == null) return false;
            
            user.PasswordHash = SecurePasswordHasher.Hash(newPassword);
            await _context.SaveChangesAsync();
            
            Console.WriteLine($"[Auth] Password reset for user {userName}. New hash format: {(user.PasswordHash.Contains(':') ? "VALID" : "INVALID")}");
            return true;
        }

        /// <summary>
        /// Проверяет, является ли пользователь клиентом указанного шеф-повара,
        /// используя таблицу Clients для связи.
        /// </summary>
        public async Task<bool> IsClientOfAsync(Guid userId, Guid chefId)
        {
            if (userId == Guid.Empty || chefId == Guid.Empty)
            {
                return false;
            }

            return await _context.Clients
                .AnyAsync(c => c.UserId == userId && c.OwnerUserId == chefId);
        }
    }
}
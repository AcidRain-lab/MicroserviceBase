using FoodArtistry.Shared.Auth.Models;

namespace WebLoginBLL
{
    public static class DTOAdapters
    {
        // User DTO адаптеры
        public static WebLoginBLL.DTO.UserDTO ToInternalUserDTO(UserDTO sharedDto)
        {
            if (sharedDto == null) return null;

            return new WebLoginBLL.DTO.UserDTO
            {
                Id = sharedDto.Id,
                UserName = sharedDto.UserName,
                Email = sharedDto.Email,
                Phone = sharedDto.Phone,
                FirstName = sharedDto.FirstName,
                LastName = sharedDto.LastName,
                IsActive = sharedDto.IsActive,
                RoleId = sharedDto.RoleId,
                RoleName = sharedDto.RoleName
                // Password не устанавливается при преобразовании из Shared DTO
            };
        }

        public static UserDTO ToSharedUserDTO(WebLoginBLL.DTO.UserDTO internalDto)
        {
            if (internalDto == null) return null;

            return new UserDTO
            {
                Id = internalDto.Id,
                UserName = internalDto.UserName,
                Email = internalDto.Email,
                Phone = internalDto.Phone,
                FirstName = internalDto.FirstName,
                LastName = internalDto.LastName,
                IsActive = internalDto.IsActive,
                RoleId = internalDto.RoleId,
                RoleName = internalDto.RoleName
                // Password не включается в ответ API
            };
        }

        // Role DTO адаптеры
        public static WebLoginBLL.DTO.RoleDTO ToInternalRoleDTO(RoleDTO sharedDto)
        {
            if (sharedDto == null) return null;

            return new WebLoginBLL.DTO.RoleDTO
            {
                Id = sharedDto.Id,
                Name = sharedDto.Name,
                Description = sharedDto.Description
            };
        }

        public static RoleDTO ToSharedRoleDTO(WebLoginBLL.DTO.RoleDTO internalDto)
        {
            if (internalDto == null) return null;

            return new RoleDTO
            {
                Id = internalDto.Id,
                Name = internalDto.Name,
                Description = internalDto.Description
            };
        }

        // Методы для преобразования коллекций
        public static IEnumerable<UserDTO> ToSharedUserDTOs(IEnumerable<WebLoginBLL.DTO.UserDTO> internalDtos)
        {
            return internalDtos?.Select(ToSharedUserDTO);
        }

        public static IEnumerable<RoleDTO> ToSharedRoleDTOs(IEnumerable<WebLoginBLL.DTO.RoleDTO> internalDtos)
        {
            return internalDtos?.Select(ToSharedRoleDTO);
        }
    }
}
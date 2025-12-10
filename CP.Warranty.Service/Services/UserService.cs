using CP.Warranty.Persistence;
using CP.Warranty.Persistence.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Service.Services
{
    public interface IUserService
    {
        long GetUserId(IHttpContextAccessor httpContextAccessor);
        string GetUsername(IHttpContextAccessor httpContextAccessor);
        Task<User> GetUserById(long userId);
        Task<User> GetUserByUsername(string username);
        Task<User> FindByNameOrEmailAsync(string usernameOrEmail);
        long GetUserIdSaleSys(IHttpContextAccessor httpContextAccessor);
    }
    public class UserService : IUserService
    {
        private readonly ILogger<UserService> _logger;
        private readonly SysDbReadContext _contextRead;
        private readonly SysDbWriteContext _contextWrite;

        public UserService(ILogger<UserService> logger, SysDbReadContext sysDbReadContext, SysDbWriteContext contextWrite)
        {
            _logger = logger;
            _contextRead = sysDbReadContext;
            _contextWrite = contextWrite;
        }

        public long GetUserId(IHttpContextAccessor httpContextAccessor)
        {
            try
            {
                var userIdString = httpContextAccessor.HttpContext?.User?
                .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userIdString))
                {
                    var authHeader = httpContextAccessor?.HttpContext?.Request?.Headers["Authorization"].ToString();

                    var token = authHeader.Substring("Bearer ".Length).Trim();
                    var handler = new JwtSecurityTokenHandler();
                    var jsonToken = handler.ReadJwtToken(token);
                    userIdString = jsonToken?.Claims?.FirstOrDefault(x => x.Type == "user_id")?.Value;
                }
                long temp;
                long userId = long.TryParse(userIdString, out temp) ? (long)temp : 0;
                return userId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetUserId");
                throw new UnauthorizedAccessException();
            }
        }

        public string GetUsername(IHttpContextAccessor httpContextAccessor)
        {
            try
            {
                var username = httpContextAccessor.HttpContext?.User?
                .FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value;

                if (string.IsNullOrEmpty(username))
                {
                    var authHeader = httpContextAccessor?.HttpContext?.Request?.Headers["Authorization"].ToString();

                    var token = authHeader.Substring("Bearer ".Length).Trim();
                    var handler = new JwtSecurityTokenHandler();
                    var jsonToken = handler.ReadJwtToken(token);
                    username = jsonToken?.Claims?.FirstOrDefault(x => x.Type == "name")?.Value;
                }

                return username;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetUsername");
                throw new UnauthorizedAccessException();
            }
        }

        public async Task<User> GetUserById(long userId)
        {
            return await _contextRead.Users.FindAsync(userId);
        }

        public async Task<User> GetUserByUsername(string username)
        {
            username = username?.ToLower().Trim();
            return await _contextRead.Users.FirstOrDefaultAsync(x => x.UserName == username);
        }

        public async Task<User> FindByNameOrEmailAsync(string usernameOrEmail)
        {
            usernameOrEmail = usernameOrEmail?.ToLower().Trim();
            return await _contextWrite.Users.FirstOrDefaultAsync(x => x.UserName.ToLower() == usernameOrEmail || x.EmailAddress.ToLower() == usernameOrEmail);
        }

        public long GetUserIdSaleSys(IHttpContextAccessor httpContextAccessor)
        {
            try
            {
                var userIdString = httpContextAccessor?.HttpContext?.Request?.Headers["olduserid"].ToString();
                return long.Parse(userIdString);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetUserIdSaleSys");
                throw new UnauthorizedAccessException();
            }
            
        }
    }
}

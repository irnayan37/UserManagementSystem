
using UserManagementSystem.Data;
using UserManagementSystem.Entity;

namespace UserManagementSystem.Repository
{
    public class UserInfoRepo : IUserInfoRepo
    {
        private readonly AppDBContext _Context;
        public UserInfoRepo(AppDBContext context)
        {
            _Context = context;
        }
        public async Task<UserInfoEntity> CreateAsync(UserInfoEntity userInfo)
        {
            try
            {
                await _context.UserInfos.AddAsync(userInfo);
                await _context.SaveChangesAsync();
                return userInfo;

            }
            catch
            {
                throw;
            }
        }

    }

}

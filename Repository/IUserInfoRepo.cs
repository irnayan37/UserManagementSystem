using UserManagementSystem.Entity;

namespace UserManagementSystem.Repository
{
    public interface IUserInfoRepo
    {
        Task<UserInfoEntity> CreateAsync(UserInfoEntity userInfo);
    }
}

using Api_MVC_Task_Form.DTO;
using Api_MVC_Task_Form.Model;

namespace Api_MVC_Task_Form.Repo
{
    public interface App_Interface
    {
        Task<List<User>> PostAllUser(PostDTO pst);

        Task<List<User>> GetAllUser();

        Task<User> GetUserById(string id);

        Task<List<User>> Update(string id, PostDTO up);

        Task<List<User>> Delete(string id);
    }
}

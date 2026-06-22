using Api_MVC_Task_Form.DTO;
using Api_MVC_Task_Form.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api_MVC_Task_Form.Repo
{
    public class App_Class : App_Interface
    {
        private readonly AppDbContext _ctx;

        public App_Class(AppDbContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<List<User>> PostAllUser(PostDTO pst)
        {
            var data = new User();

            var lastUser = await _ctx.Applicants
                .OrderByDescending(x => x.Applicant_Id)
                .FirstOrDefaultAsync();

            int newId = 1;

            if (lastUser != null)
            {
                string lastId = lastUser.Applicant_Id!
                    .Replace("APP", "");

                newId = int.Parse(lastId) + 1;
            }

            data.Applicant_Id = "APP" + newId.ToString("D3");

            data.Applicant_FullName = string.Join(" ",
                pst.FirstName, 
                pst.MiddleName,
                pst.LastName);


            data.Applicant_Phone_Number =
                pst.Countrycode + " " + 
                pst.Applicant_Phone_Number;


            data.Applicant_Address =
                pst.Applicant_Address + " " +
                pst.City + " " +
                pst.State + " " +
                pst.Country + " " +
                pst.Pincode;

            data.Applicant_Qualification =
                pst.Applicant_Qualification + " " +
                pst.Domain;

            data.Applicant_Date_Of_Birth =
                pst.Applicant_Date_Of_Birth;

            data.Applicant_Age =
                pst.Applicant_Age;

            data.Applicant_Gender =
                pst.Applicant_Gender;

            data.Applicant_Skills =
                pst.Applicant_Skills;

            data.Applicant_favourite_color =
                pst.Applicant_favourite_color;

            data.Applicant_Email =
                pst.Applicant_Email;

            data.Applicant_PhotoPath =
                pst.Applicant_PhotoPath;

            data.Applicant_ResumePath =
                pst.Applicant_ResumePath;

            data.Applicant_VideoPath =
                pst.Applicant_VideoPath;

            data.Applicant_AudioPath =
                pst.Applicant_AudioPath;

            await _ctx.Applicants.AddAsync(data);

            await _ctx.SaveChangesAsync();

            return await _ctx.Applicants.ToListAsync();
        }


        public async Task<List<User>> GetAllUser()
        {
            var data = await _ctx.Applicants.ToListAsync();
            return data;
        }

        public async Task<User> GetUserById(string id)
        {
            var data = await _ctx.Applicants.FindAsync(id);
            return data;
        }

        public async Task<List<User>> Update(string id, PostDTO up)
        {
            var data = await _ctx.Applicants.FindAsync(id);

            if (data == null)
            {
                return null;
            }

            data.Applicant_FullName = string.Join(" ",
                up.FirstName,
                up.MiddleName,
                up.LastName);

            data.Applicant_Address =
                up.Applicant_Address + " " +
                up.City + " " +
                up.State + " " +
                up.Country + " " +
                up.Pincode;

            data.Applicant_Qualification =
                up.Applicant_Qualification + " " +
                up.Domain;

            data.Applicant_Date_Of_Birth =
                up.Applicant_Date_Of_Birth;

            data.Applicant_Age =
                up.Applicant_Age;

            data.Applicant_Email =
                up.Applicant_Email;

            data.Applicant_Gender =
                up.Applicant_Gender;

            data.Applicant_Skills =
                up.Applicant_Skills;

            data.Applicant_Phone_Number =
                up.Applicant_Phone_Number;

            await _ctx.SaveChangesAsync();

            return await _ctx.Applicants.ToListAsync();
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<List<User>> Delete(string id)
        {
            var data = await _ctx.Applicants.FindAsync(id);

            if(data != null)
            {
                _ctx.Applicants.Remove(data);
                await _ctx.SaveChangesAsync();
            }
            return await _ctx.Applicants.ToListAsync();
        }
    }
}

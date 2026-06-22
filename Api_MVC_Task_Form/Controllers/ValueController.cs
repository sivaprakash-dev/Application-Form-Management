using Api_MVC_Task_Form.DTO;
using Api_MVC_Task_Form.Model;
using Api_MVC_Task_Form.Repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api_MVC_Task_Form.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValueController : ControllerBase
    {
        private readonly App_Interface _rdx;

        public ValueController(App_Interface rdx)
        { 
            _rdx = rdx;
        }

        [HttpPost]
        public async Task<IActionResult> PostAllUser(PostDTO pst)
        {
            var data = await _rdx.PostAllUser(pst);
            return Ok(data);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllUser()
        {
            var data = await _rdx.GetAllUser();
            return Ok(data);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetUserById(string id)
        {
            var data = await _rdx.GetUserById(id);
            if (data == null)
            {
                return NotFound();
            }
            return Ok(data);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update(string id, PostDTO up)
        {
            var data = await _rdx.Update(id, up);
            return Ok(data);
        }

        [HttpDelete]
        [Route("{id}")]

        public async Task<IActionResult> Delete(string id)
        {
            var data = await _rdx.Delete(id);
            return Ok(data);
        }
    }
}

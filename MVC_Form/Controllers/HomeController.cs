using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MVC_Form.Models;
using System.Linq;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MVC_Form.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient _httpClient;

        public HomeController(IHttpClientFactory clientFactory)
        {
            _httpClient = clientFactory.CreateClient();

            _httpClient.BaseAddress = new Uri("http://localhost:5204/api/");
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(App sp)
        {
            if (ModelState.IsValid)
            {

                string uploadFolder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/Download");

                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }


                // PHOTO
                if (sp.Applicant_Photo != null)
                {
                    string photoName =
                        Guid.NewGuid().ToString() +
                        Path.GetExtension(sp.Applicant_Photo.FileName);

                    string photoPath =
                        Path.Combine(uploadFolder, photoName);

                    using (var stream = new FileStream(photoPath, FileMode.Create))
                    {
                        await sp.Applicant_Photo.CopyToAsync(stream);
                    }

                    sp.Applicant_PhotoPath = "/Download/" + photoName;
                }

                // RESUME

                if (sp.Applicant_Resume != null)
                {
                    string resumeName =
                        Guid.NewGuid().ToString() +
                        Path.GetExtension(sp.Applicant_Resume.FileName);

                    string resumePath =
                        Path.Combine(uploadFolder, resumeName);

                    using (var stream = new FileStream(resumePath, FileMode.Create))
                    {
                        await sp.Applicant_Resume.CopyToAsync(stream);
                    }

                    sp.Applicant_ResumePath = "/Download/" + resumeName;
                }

                // VIDEO

                if (sp.Applicant_Sample_Video != null)
                {
                    string videoName =
                        Guid.NewGuid().ToString() +
                        Path.GetExtension(sp.Applicant_Sample_Video.FileName);

                    string videoPath =
                        Path.Combine(uploadFolder, videoName);

                    using (var stream = new FileStream(videoPath, FileMode.Create))
                    {
                        await sp.Applicant_Sample_Video.CopyToAsync(stream);
                    }

                    sp.Applicant_VideoPath = "/Download/" + videoName;
                }

                // AUDIO

                if (sp.Applicant_Sample_Audio != null)
                {
                    string audioName =
                        Guid.NewGuid().ToString() +
                        Path.GetExtension(sp.Applicant_Sample_Audio.FileName);

                    string audioPath =
                        Path.Combine(uploadFolder, audioName);

                    using (var stream = new FileStream(audioPath, FileMode.Create))
                    {
                        await sp.Applicant_Sample_Audio.CopyToAsync(stream);
                    }

                    sp.Applicant_AudioPath = "/Download/" + audioName;
                }


                var response = await _httpClient.PostAsJsonAsync("Value", sp);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Read");
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();

                    return Content(error);
                }
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Read(string search, int page = 1)
        {
            var response = await _httpClient.GetAsync("Value");

            int pageSize = 5;

            if (response.IsSuccessStatusCode)
            {
                // GET ALL DATA

                var data = await response.Content.ReadFromJsonAsync<List<App>>();

                if (data == null)
                {
                    return View(new List<App>());
                }

                // SEARCH FROM ALL DATA

                if (!string.IsNullOrEmpty(search))
                {
                    data = data.Where(x =>

                        x.Applicant_Id.ToString().Contains(search) ||

                        x.Applicant_FullName.ToLower().Contains(search.ToLower()) ||

                        x.Applicant_Age.ToString().Contains(search) ||

                        x.Applicant_Phone_Number.Contains(search)

                    ).ToList();
                }

                // TOTAL RECORDS AFTER SEARCH

                int totalRecords = data.Count();

                // TOTAL PAGES

                int totalPages =
                    (int)Math.Ceiling((double)totalRecords / pageSize);

                ViewBag.TotalPages = totalPages;

                ViewBag.CurrentPage = page;

                ViewBag.Search = search;

                // PAGINATION AFTER SEARCH

                var pagedData = data
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return View(pagedData);
            }

            return View(new List<App>());
        }



        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            var response = await _httpClient.GetFromJsonAsync<App>($"Value/{id}");

            return View(response);
        }

        [HttpGet]
        public async Task<IActionResult> Update(string id)
        {
            var response = await _httpClient.GetFromJsonAsync<App>($"Value/{id}");
            if (response != null)
            {
                // FULL NAME SPLIT

                if (!string.IsNullOrEmpty(response.Applicant_FullName))
                {
                    var names = response.Applicant_FullName.Split(' ');

                    response.FirstName = names.Length > 0 ? names[0] : "";
                    response.MiddleName = names.Length > 1 ? names[1] : "";
                    response.LastName = names.Length > 2 ? names[2] : "";
                }

                // Qualification split

                if (!string.IsNullOrEmpty(response.Applicant_Qualification))
                {
                    var Qualification = response.Applicant_Qualification.Split(' ');

                    response.Applicant_Qualification = Qualification.Length > 0 ? Qualification[0] : " ";
                    response.Domain = Qualification.Length > 1 ? Qualification[1] : " ";
                }


                // ADDRESS SPLIT

                if (!string.IsNullOrEmpty(response.Applicant_Address))
                {
                    var address = response.Applicant_Address.Split(' ');

                    response.Applicant_Address = address.Length > 0 ? address[0].Trim() : " ";
                    response.City = address.Length > 0 ? address[1].Trim() : " ";
                    response.State = address.Length > 1 ? address[2].Trim() : " ";
                    response.Country = address.Length > 2 ? address[3].Trim() : " ";
                    response.Pincode = address.Length > 3 ? address[4].Trim() : " ";
                }
            }
                return View(response);
        }


        [HttpPost]
        public async Task<IActionResult> Update(string id, App update)
        {
            var response = await _httpClient.PutAsJsonAsync($"Value/{id}", update);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Read");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Delete(string id)
        {
            var response = await _httpClient.DeleteAsync($"Value/{id}");

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Read");
            }
            return View();
        }


    }
}

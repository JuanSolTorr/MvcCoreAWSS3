using Microsoft.AspNetCore.Mvc;
using MvcCoreAWSS3.Services;

namespace MvcCoreAWSS3.Controllers
{
    public class AwsFilesController : Controller
    {
        private ServiceStorageS3 service;

        public AwsFilesController(ServiceStorageS3 service)
        {
            this.service = service;
        }

        public async Task<IActionResult> Index()
        {
            List<string> ficheros = await this.service.GetFilesAsync();
            ViewData["MENSAJE"] = TempData["MENSAJE"];
            return View(ficheros);
        }

        public IActionResult UploadFile()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            int codigo = 0;
            using (Stream stream = file.OpenReadStream())
            {
                await this.service.UploadFileAsync(file.FileName, stream);
            }
            TempData["MENSAJE"] = "Http Status Code: " + codigo;
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteFile(string filename)
        {
            await this.service.DeleteFileAsync(filename);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> PrivateFile(string filename)
        {
            Stream stream = await this.service.GetPrivateFileAsync(filename);
            return File(stream, "image/png");
        }
    }
}

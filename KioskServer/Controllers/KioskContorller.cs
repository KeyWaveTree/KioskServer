using KioskServer.Service;
using KioskServer.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace KioskServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")] //url 주소를 api/kiosk가 되게끔 한다.
    public class KioskContorller:ControllerBase
    {
        private readonly IMenuService? menuDataService;

        public KioskContorller(IMenuService menuDataService)
        {
            this.menuDataService = menuDataService;
        }

        //모든 카테고리 목록 반환
        [HttpGet("categories")] // GET api/kiosk/categories
        public async Task<IActionResult> GetCategories()
        {
            var categories = await menuDataService.GetCategoriesASync();
            //MenuData있는 데이터 반환
            return Ok(categories);
        }

        //특정 카테고리 Id에 해당하는 상품 목록 반환
        [HttpGet("products")]
        public async Task<IActionResult> GetProducts([FromQuery] string categoryId)
        {

            var products = await menuDataService.GetProductsByCategoryIdASync(categoryId);
            if (products != null && products.Any()) return Ok(products);

            return Ok(new List<object>());
        }
    }
}

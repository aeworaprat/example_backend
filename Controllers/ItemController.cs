using ItemService.BusinessLogics;
using ItemService.BusinessModels;
using Microsoft.AspNetCore.Mvc;

namespace ItemService.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ItemController : ControllerBase
    {
        readonly ItemOverview itemOverview;
		readonly ItemManage itemManage;

        public ItemController(
			  ItemOverview itemOverview
			, ItemManage itemManage
			)
        {
			this.itemOverview = itemOverview;
			this.itemManage = itemManage;
		}

        [HttpPost]
        public async Task<IActionResult> Index([FromBody] ItemIndexRequest query)
        {
            var result = await itemOverview.Index(query);
            return Ok(result);
        }

		[HttpPost]
		public async Task<IActionResult> Create([FromBody] ItemCreateRequest request)
		{
			var result = await itemManage.Create(request);
			return Ok(result);
		}

		[HttpPost]
		public async Task<IActionResult> Delete([FromBody] ItemRequest request)
		{
			var result = await itemManage.Delete(request);
			return Ok(result);
		}

		[HttpGet]
		public async Task<IActionResult> CheckDuplicateName([FromQuery] CheckDuplicateName request)
		{
			var result = await itemManage.CheckDuplicateName(request);
			return Ok(result);
		}
	}
}

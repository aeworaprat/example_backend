using ItemService.BusinessModels;
using ItemService.Context;
using Microsoft.EntityFrameworkCore;

namespace ItemService.BusinessLogics
{
	public class ItemOverview
	{
		readonly ThaiBevDbContext context;

		public ItemOverview(ThaiBevDbContext context)
		{
			this.context = context;
		}

		public async Task<Result<List<ItemIndexResponse>>> Index(ItemIndexRequest query)
		{
			try
			{
				var iQueryable = (from a in context.items
								  where a.is_enable
								  && (string.IsNullOrEmpty(query.queryText)
								  || a.name.ToLower().Contains(query.queryText.ToLower()))
								  select new ItemIndexResponse
								  {
									  item_id = a.item_id,
									  name = a.name,
								  });
				var data = await iQueryable.ToListAsync();

				return new Result<List<ItemIndexResponse>>
				{
					status = BusinessCode.Success,
					data = data,
				};
			}
			catch
			{
				return new Result<List<ItemIndexResponse>> { status = BusinessCode.Fail, data = null };
			}
		}
	}
}

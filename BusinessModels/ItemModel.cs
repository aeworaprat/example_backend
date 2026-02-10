namespace ItemService.BusinessModels
{
	public class ItemRequest
	{
		public int item_id { get; set; }
	}

	public class ItemCreateRequest
	{
		public string name { get; set; } = null!;
	}

	public class CheckDuplicateName
	{
		public string name { get; set; } = null!;
	}

	public class ItemIndexRequest
	{
		public string? queryText { get; set; }
	}

	public class ItemIndexResponse
	{
		public int item_id { get; set; }
		public string name { get; set; } = null!;
	}
}

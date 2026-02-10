namespace ItemService.BusinessModels
{
	public enum BusinessCode
	{
		Success = 200,
		InvalidArgument = 400,
		Unauthenticated = 401,
		Forbidden = 403,
		NotFound = 404,
		Fail = 500,
		Duplicated = 900,
	}

	public class Result
	{
		public BusinessCode status { get; set; }
	}

	public class Result<T>
	{
		public BusinessCode status { get; set; }
		public T data { get; set; }
	}
}

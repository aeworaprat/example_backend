using ItemService.BusinessModels;
using ItemService.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileSystemGlobbing.Internal;
using System.Text.RegularExpressions;

namespace ItemService.BusinessLogics
{
	public class ItemManage
	{
		readonly ThaiBevDbContext context;

		public ItemManage(ThaiBevDbContext context)
		{
			this.context = context;
		}

		public async Task<Result> Create(ItemCreateRequest request)
		{
			try
			{
				if (!Regex.IsMatch(request.name, @"^[A-Z0-9]{5}(-[A-Z0-9]{5}){5}$"))
					return new Result { status = BusinessCode.InvalidArgument };

				var validateResult = await CheckDuplicateName(new CheckDuplicateName { name = request.name });
				if (validateResult.status != BusinessCode.Success)
					return new Result { status = validateResult.status };

				using (var transaction = context.Database.BeginTransaction())
				{
					try
					{
						await context.items.AddAsync(new Models.item
						{
							name = request.name,
							date_create = DateTime.UtcNow,
							is_enable = true,
						});

						await context.SaveChangesAsync();
						await transaction.CommitAsync();
					}
					catch
					{
						transaction.Rollback();
						throw;
					}
				}

				return new Result { status = BusinessCode.Success };
			}
			catch
			{
				return new Result { status = BusinessCode.Fail };
			}
		}

		public async Task<Result> Delete(ItemRequest request)
		{
			try
			{
				using (var transaction = context.Database.BeginTransaction())
				{
					try
					{
						var item = context.items.SingleOrDefault(x => x.item_id == request.item_id)
									?? throw new InvalidOperationException("Item not found");

						item.is_enable = false;
						item.date_update = DateTime.UtcNow;

						await context.SaveChangesAsync();
						await transaction.CommitAsync();
					}
					catch
					{
						transaction.Rollback();
						throw;
					}
				}
				return new Result { status = BusinessCode.Success };
			}
			catch
			{
				return new Result { status = BusinessCode.Fail };
			}
		}

		public async Task<Result> CheckDuplicateName(CheckDuplicateName request)
		{
			try
			{
				var isDuplidate = await (from a in context.items
										 where a.is_enable
										 && a.name == request.name
										 select 1).AnyAsync();

				if (isDuplidate)
					return new Result { status = BusinessCode.Duplicated };

				return new Result { status = BusinessCode.Success };
			}
			catch
			{
				return new Result { status = BusinessCode.Fail };
			}
		}
	}
}

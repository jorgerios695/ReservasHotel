using System.Collections.Generic;

namespace PruebaTecnica.Core.Results;

public class PaginatedResult<T>
{
	public List<T> Items { get; set; } = new();
	public int TotalCount { get; set; }
	public int PageNumber { get; set; }
	public int PageSize { get; set; }
	public int TotalPages => (TotalCount + PageSize - 1) / PageSize;
	public bool HasPreviousPage => PageNumber > 1;
	public bool HasNextPage => PageNumber < TotalPages;

	public static PaginatedResult<T> Create(List<T> items, int totalCount, int pageNumber, int pageSize)
		=> new()
		{
			Items = items,
			TotalCount = totalCount,
			PageNumber = pageNumber,
			PageSize = pageSize
		};

	public static PaginatedResult<T> Empty()
		=> new()
		{
			Items = new(),
			TotalCount = 0,
			PageNumber = 1,
			PageSize = 10
		};
}

public class Result<T>
{
	public T? Data { get; set; }
	public bool Success { get; set; }
	public string? Message { get; set; }

	public static Result<T> Ok(T data, string message = "Operación exitosa")
		=> new() { Success = true, Data = data, Message = message };

	public static Result<T> Error(string message)
		=> new() { Success = false, Message = message };
}

public class Result
{
	public bool Success { get; set; }
	public string? Message { get; set; }

	public static Result Ok(string message = "Operación exitosa")
		=> new() { Success = true, Message = message };

	public static Result Error(string message)
		=> new() { Success = false, Message = message };
}

using System;

namespace PruebaTecnica.Core.Entities;

public abstract class EntityBase : IEntity
{
	public int Id { get; set; }
	public DateTime CreatedAt { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public bool IsActive { get; set; } = true;
}

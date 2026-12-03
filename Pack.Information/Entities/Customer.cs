namespace Pack.Information.Entities
{
	public class Customer
	{
		public Guid Id { get; set; }
		public required string Name { get; set; }
		public required string PhoneNumber { get; set; }
		public int Status { get; set; }
	}
}

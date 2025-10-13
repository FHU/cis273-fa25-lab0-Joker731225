
namespace Prayer
{
	public class Tag
	{
		public string Name { get; set; }
		public string Color { get; set; } = "";
		public string IconURL { get; set; } = "";

		public Tag(string name)
		{
			Name = name;
		}
	}
}
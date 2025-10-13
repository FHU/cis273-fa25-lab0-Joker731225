using System;
namespace Prayer
{
	public class Prayer
	{
		public string Title { get; set; } = "";
		public string Subtitle { get; set; } = "";
        public string Body { get; set; } = "";

        public Scripture Scripture { get; set; } = new Scripture();

        public Author Author { get; set; } = new Author();

        public DateTime CreatedAt { get; set; } = DateTime.Now;
		public DateTime UpdatedAt { get; set; } = DateTime.Now;

		public string ImageURL { get; set; } = "";

		public List<Tag> Tags { get; set; } = new List<Tag>();


		public Prayer()
		{

		}
	}
}
using System.ComponentModel.DataAnnotations;

namespace NewsWebsite.ViewModels
{
    public class NewsViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        [Display(Name = "News Title")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Content is required")]
        [Display(Name = "News Content")]
        public string Content { get; set; }

        [Required(ErrorMessage = "Summary is required")]
        [StringLength(500, ErrorMessage = "Summary cannot exceed 500 characters")]
        [Display(Name = "Short Summary")]
        public string Summary { get; set; }

        [Display(Name = "Featured Image URL")]
        [Url(ErrorMessage = "Please enter a valid URL")]
        public string ImageUrl { get; set; }

        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Display(Name = "Feature this news")]
        public bool IsFeatured { get; set; }

        [Display(Name = "Publication Date")]
        [DataType(DataType.DateTime)]
        public DateTime PublicationDate { get; set; } = DateTime.Now;

    }
}

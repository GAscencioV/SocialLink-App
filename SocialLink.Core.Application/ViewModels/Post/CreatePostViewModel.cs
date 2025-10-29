using Microsoft.AspNetCore.Http;
using SocialLink.Core.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.ViewModels.Post
{
    public class CreatePostViewModel
    {
        public string? Id { get; set; }
        [Required(ErrorMessage = "Must to provide a text to the post.")]
        [DataType(DataType.MultilineText)]
        public required string Content { get; set; }
        [Required(ErrorMessage = "Must to select a Post type.")]
        public PostType? PostType { get; set; } = null;
        [Required(ErrorMessage = "Must to enter a youtube video Url.")]
        [DataType(DataType.Text)]
        public string YoutubeUrl { get; set; }
        [Required(ErrorMessage = "Must to upload an Image.")]
        [DataType(DataType.Upload)]
        public IFormFile? PostImage { get; set; }
        public string? MediaContentUrl { get; set; }
        public string? UserId { get; set; }
    }
}

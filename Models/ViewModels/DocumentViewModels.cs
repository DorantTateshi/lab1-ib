using System;

namespace LoginSystem.Models.ViewModels
{
    public class SampleDocument
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsConfidential { get; set; }
    }
}


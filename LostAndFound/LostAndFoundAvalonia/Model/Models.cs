using System;
using System.Collections.Generic;

namespace LostAndFound.Avalonia.Model
{
    public class Item
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime FoundDate { get; set; } = DateTime.Now;
        public string Category { get; set; } = string.Empty;
        public string Status { get; set; } = "Unclaimed";
        public List<Claim> Claims { get; set; } = new();
        public List<TagDto> Tags { get; set; } = new();
    }

    public class ItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime FoundDate { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Status { get; set; } = "Unclaimed";
        public List<TagDto> Tags { get; set; } = new();
    }

    public class CreateItemDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime FoundDate { get; set; } = DateTime.Now;
        public string Category { get; set; } = string.Empty;
        public string Status { get; set; } = "Unclaimed";
    }

    public class Claim
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public string ClaimantName { get; set; } = string.Empty;
        public string ClaimantContact { get; set; } = string.Empty;
        public DateTime ClaimDate { get; set; } = DateTime.Now;
        public string Description { get; set; } = string.Empty;
        public bool IsApproved { get; set; } = false;
    }

    public class ClaimDto
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public string ClaimantName { get; set; } = string.Empty;
        public string ClaimantContact { get; set; } = string.Empty;
        public DateTime ClaimDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsApproved { get; set; }
    }

    public class CreateClaimDto
    {
        public int ItemId { get; set; }
        public string ClaimantName { get; set; } = string.Empty;
        public string ClaimantContact { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsApproved { get; set; } = false;
    }

    public class TagDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class CreateTagDto
    {
        public string Name { get; set; } = string.Empty;
    }
}

using System;
using System.Collections.Generic;

namespace LibraryDatabaseFirst.Models;

public partial class Book
{
    public int BookId { get; set; }

    public string? Title { get; set; }

    public int? AuthorId { get; set; }

    public virtual Author? Author { get; set; }

    public virtual ICollection<Genre> Genres { get; set; } = new List<Genre>();
}

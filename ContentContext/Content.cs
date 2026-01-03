using Balta.SharedContext;
using System;

namespace Balta.ContentContext;

public abstract class Content : BaseEntity
{
    public Content(string title, string url)
    {
        Title = title;
        Url = url;
    }

    public string Title { get; set; }
    public string Url { get; set; }
}

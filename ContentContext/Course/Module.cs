using Balta.SharedContext;
using System;

namespace Balta.ContentContext;

public class Module : BaseEntity
{
    public Module()
    {
        Lectures = new List<Lecture>();
    }

    public int Order { get; set; }
    public string Title { get; set; }
    public IList<Lecture> Lectures { get; set; }
}

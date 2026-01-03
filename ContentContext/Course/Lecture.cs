using Balta.ContentContext.Enums;
using Balta.SharedContext;

namespace Balta.ContentContext;

public class Lecture : BaseEntity
{
    public int Order { get; set; }
    public string Title { get; set; }
    public int DurationInMin { get; set; }
    public EContentLevel Level { get; set; }
}

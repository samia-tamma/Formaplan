using System;
using System.Collections.Generic;
using System.Text;

namespace FormaPlan.Domain
{
    public class Course(string title)
    {
        public int Id { get; private set; }
        public string Title { get; private set; } = title;

    }
}
